using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLThuvien.Models;
// using QLThuvien.Models.Dto; // <-- ĐÃ XÓA BỎ DTO
using QLThuvien.ViewModels;
// Thêm 2 using sau để dùng [Authorize] và UserManager
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace QLThuvien.Controllers
{
    [Authorize] // <-- THÊM: Bắt buộc đăng nhập để xem trang này
    public class PhongController : Controller
    {
        private readonly ThuVienDbContext _context;
        // Thêm 2 mục sau để lấy user đang đăng nhập
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ILogger<PhongController> _logger;

        public PhongController(ThuVienDbContext context, UserManager<IdentityUser> userManager, ILogger<PhongController> logger)
        {
            _context = context;
            _userManager = userManager; // <-- SỬA
            _logger = logger; // <-- SỬA
        }

        // GET: /Phong
        public async Task<IActionResult> Index()
        {
            var vm = new PhongDatPhongViewModel
            {
                DanhSachPhong = await _context.Phongs.AsNoTracking().ToListAsync()
            };

            var now = DateTime.Now.Date;
            foreach (var phong in vm.DanhSachPhong)
            {
                var lich = await _context.DatPhongs
                    .Where(dp => dp.PhongId == phong.Id && dp.NgayDat >= now)
                    .OrderBy(dp => dp.GioBatDau)
                    // SỬA: Bỏ .Select(dp => new DatPhongDto(dp))
                    // Lấy model DatPhong đầy đủ
                    .ToListAsync();

                vm.LichDatPhong[phong.Id] = lich;
            }

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DatPhong(int phongId, DateTime ngay, TimeSpan gioBatDau, TimeSpan gioKetThuc)
        {
            // === Lấy User ID động ===
            var identityUser = await _userManager.GetUserAsync(User);
            if (identityUser == null)
            {
                TempData["Error"] = "Không tìm thấy phiên đăng nhập.";
                return RedirectToAction("Index");
            }

            var appUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == identityUser.Email);
            if (appUser == null)
            {
                _logger.LogError($"Không thể đồng bộ: Identity user '{identityUser.Email}' không tồn tại trong bảng User tùy chỉnh.");
                TempData["Error"] = "Lỗi tài khoản, không thể đặt phòng. Vui lòng liên hệ Admin.";
                return RedirectToAction("Index");
            }
            // =========================

            if (gioBatDau < new TimeSpan(7, 0, 0) || gioKetThuc > new TimeSpan(21, 0, 0) || gioKetThuc <= gioBatDau)
            {
                TempData["Error"] = "Giờ đặt không hợp lệ. Phải từ 07:00-21:00 và giờ kết thúc phải sau giờ bắt đầu.";
                return RedirectToAction("Index");
            }

            var startDateTime = ngay.Date + gioBatDau;
            var endDateTime = ngay.Date + gioKetThuc;

            // Kiểm tra ngày đặt phải là hôm nay hoặc tương lai
            if (startDateTime < DateTime.Now)
            {
                TempData["Error"] = "Không thể đặt phòng cho thời gian trong quá khứ.";
                return RedirectToAction("Index");
            }

            bool overlap = await _context.DatPhongs.AnyAsync(dp =>
                dp.PhongId == phongId &&
                // SỬA: Dùng logic giao nhau (overlap) chính xác
                dp.GioBatDau < endDateTime &&
                startDateTime < dp.GioKetThuc);

            if (overlap)
            {
                TempData["Error"] = "Thời gian bị trùng với lịch khác!";
                return RedirectToAction("Index");
            }

            try
            {
                var datPhong = new DatPhong
                {
                    PhongId = phongId,
                    UserId = appUser.Id, // SỬA: Dùng UserId động
                    NgayDat = ngay.Date,
                    GioBatDau = startDateTime,
                    GioKetThuc = endDateTime,
                    TrangThai = "Đang chờ" // Sửa thành "Đã duyệt" hoặc "Đang chờ" tùy logic
                };

                _context.DatPhongs.Add(datPhong);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đặt phòng '{_context.Phongs.Find(phongId)?.TenPhong}' thành công!";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lưu DatPhong.");
                TempData["Error"] = "Lỗi hệ thống, không thể lưu lượt đặt phòng.";
            }

            return RedirectToAction("Index");
        }
    }
}

