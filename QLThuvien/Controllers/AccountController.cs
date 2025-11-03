using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLThuvien.Models;
using QLThuvien.ViewModels;

namespace QLThuvien.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly ThuVienDbContext _db;
        public AccountController(ThuVienDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var email = User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name;
            if (string.IsNullOrEmpty(email)) return Challenge();

            var appUser = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email);
            if (appUser == null) return Forbid();

            var the = await _db.Thes.AsNoTracking()
                .FirstOrDefaultAsync(t => t.UserId == appUser.Id && t.TrangThai == "active");

            var vm = new AccountPageVm
            {
                Fullname = appUser.Fullname ?? email,
                Email = email,
                TheCode = the?.TheCode,
                ExpireAt = the?.HanThe,
                HasCard = the != null,
                BorrowLimit = 8
            };

            // ===== SÁCH ĐANG MƯỢN (giữ nguyên phần bạn đã có) =====
            if (the != null)
            {
                var loans = await _db.MuonTras
                    .Include(m => m.BanTheSach).ThenInclude(b => b.DanhMucSach)
                    .Where(m => m.TheId == the.Id && m.NgayTra == null)
                    .OrderBy(m => m.DueDate)
                    .Select(m => new AccountLoanItemVm
                    {
                        MuonTraId = m.Id,
                        TenSach = m.BanTheSach.DanhMucSach.TenSach,
                        MaVach = m.BanTheSach.MaVach,
                        DueDate = m.DueDate,
                        TrangThai = m.TrangThai
                    })
                    .ToListAsync();

                vm.Loans = loans;
                vm.BorrowedCount = loans.Count;
            }

            // ===== ➕ DANH SÁCH ĐẶT TRƯỚC =====
            // AccountController.Index()
            vm.Reservations = await _db.DatTruocSaches
                .Include(d => d.DanhMucSach)
                .Where(d => d.UserId == appUser.Id
                         && (d.TrangThai == "pending" || d.TrangThai == "open"))
                .OrderByDescending(d => d.NgayDat)
                .Select(d => new ReservationItemVm
                {
                    DatTruocSachId = d.Id,
                    TenSach = d.DanhMucSach.TenSach,
                    NgayDat = d.NgayDat,
                    TrangThai = d.TrangThai
                })
                .ToListAsync(); 

            vm.ReservationCount = vm.Reservations.Count;


            // ===== PHÒNG ĐANG ĐẶT =====
            vm.RoomReservations = await _db.DatPhongs              // DbSet<DatPhong>
                .Include(p => p.Phong)                             // để lấy tên phòng
                .Where(p => p.UserId == appUser.Id                // user hiện tại
                         && p.TrangThai != "cancelled")           // tuỳ quy ước của bạn
                .OrderByDescending(p => p.NgayDat)
                .Select(p => new RoomReservationItemVm
                {
                    DatPhongId = p.Id,
                    TenPhong = p.Phong.TenPhong,                 // nếu cột tên khác => đổi lại
                    NgayDat = p.NgayDat,                        // cột ngày đặt của bạn
                    GioBatDau = p.GioBatDau,                           // cột buổi (nếu có)
                    TrangThai = p.TrangThai
                })
                .ToListAsync();

            return View(vm);
        }
    }
}
