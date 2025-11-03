using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLThuvien.Models;
using QLThuvien.ViewModels;

namespace QLThuvien.Controllers
{
    public class DatPhongController : Controller
    {
        private readonly ThuVienDbContext _context;

        public DatPhongController(ThuVienDbContext context)
        {
            _context = context;
        }

        // GET: /DatPhong
        public async Task<IActionResult> Index()
        {
            var vm = new DatPhongIndexViewModel
            {
                Bookings = await _context.DatPhongs
                                         .Include(d => d.User)
                                         .Include(d => d.Phong)
                                         .OrderByDescending(d => d.NgayDat)
                                         .ToListAsync(),
                NewBooking = new DatPhong()
            };

            return View(vm);
        }

        // POST: /DatPhong/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int phongId, DateTime ngay, TimeSpan gioBatDau, TimeSpan gioKetThuc)
        {
            // Logic kiểm tra thời gian
            if (gioBatDau < new TimeSpan(7, 0, 0) || gioKetThuc > new TimeSpan(21, 0, 0))
            {
                TempData["Error"] = "Chỉ được đặt từ 07:00 đến 21:00";
                return RedirectToAction("Index"); // Chú ý: File gốc của bạn redirect về "Index", "Phong"
            }

            var startDateTime = ngay.Date + gioBatDau;
            var endDateTime = ngay.Date + gioKetThuc;

            // Logic kiểm tra trùng lặp
            bool overlap = await _context.DatPhongs.AnyAsync(dp =>
                dp.PhongId == phongId &&
                dp.NgayDat == ngay.Date &&
                dp.GioBatDau < endDateTime &&
                startDateTime < dp.GioKetThuc);

            if (overlap)
            {
                TempData["Error"] = "Thời gian bị trùng với lịch khác!";
                return RedirectToAction("Index", "Phong"); // Chỗ này nên là RedirectToAction("Index")
            }

            var datPhong = new DatPhong
            {
                PhongId = phongId,
                UserId = 1, // TODO: thay bằng UserId từ Identity
                NgayDat = ngay.Date,
                GioBatDau = startDateTime,
                GioKetThuc = endDateTime,
                TrangThai = "Đang chờ"
            };

            _context.DatPhongs.Add(datPhong);

            // === SỬA LỖI: Thêm khối try-catch để bắt lỗi Database ===
            try
            {
                await _context.SaveChangesAsync();
                TempData["Success"] = "Đặt phòng thành công!";
            }
            catch (DbUpdateException ex) // Bắt lỗi cụ thể từ database
            {
                // Ghi lại lỗi (quan trọng để debug)
                Console.WriteLine(ex.InnerException?.Message);

                // Kiểm tra xem có phải lỗi Khóa ngoại (Foreign Key) không
                if (ex.InnerException != null && ex.InnerException.Message.Contains("FOREIGN KEY constraint"))
                {
                    TempData["Error"] = "Lỗi! Không tìm thấy User ID. (Bạn đã có User ID = 1 trong database chưa?)";
                }
                else
                {
                    TempData["Error"] = "Đã xảy ra lỗi khi lưu vào database.";
                }
            }
            catch (Exception ex)
            {
                // Bắt các lỗi chung khác
                TempData["Error"] = "Đã có lỗi xảy ra: " + ex.Message;
            }
            // =======================================================

            // Sửa: Redirect về trang Index của DatPhongController
            return RedirectToAction("Index");
        }
    }
}

