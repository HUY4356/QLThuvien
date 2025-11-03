using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLThuvien.Models;

namespace QLThuvien.Controllers
{
    [Authorize]
    public class DattruocController : Controller
    {
        private readonly ThuVienDbContext _db;
        public DattruocController(ThuVienDbContext db) => _db = db;

        // POST: /Reservations/Reserve
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Reserve(int danhMucSachId)
        {
            // Lấy user đang đăng nhập (bảng User của app)
            var email = User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name;
            if (string.IsNullOrEmpty(email)) return Challenge();

            var appUser = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (appUser == null) return Forbid();

            // Kiểm tra đầu sách hợp lệ
            var exists = await _db.DanhMucSaches.AnyAsync(s => s.Id == danhMucSachId);
            if (!exists) return NotFound();

            // Không cho đặt trùng khi còn trạng thái mở
            var duplicated = await _db.DatTruocSaches.AnyAsync(d =>
                d.DanhMucSachId == danhMucSachId &&
                d.UserId == appUser.Id &&
                (d.TrangThai == "pending" || d.TrangThai == "open"));

            if (duplicated)
            {
                TempData["Err"] = "Bạn đã có yêu cầu đặt trước đầu sách này.";
                return RedirectToAction("Detail", "Sach", new { id = danhMucSachId });
            }

            var item = new DatTruocSach
            {
                DanhMucSachId = danhMucSachId,
                UserId = appUser.Id,
                NgayDat = DateTime.Now,
                TrangThai = "pending" // hoặc "open" tùy quy ước DB của bạn
            };

            _db.DatTruocSaches.Add(item);
            await _db.SaveChangesAsync();

            TempData["Ok"] = "Đã tạo yêu cầu đặt trước. Chúng tôi sẽ thông báo khi có sách.";
            return RedirectToAction("Detail", "Sach", new { id = danhMucSachId });
        }

        // (Tuỳ chọn) Hủy đặt trước
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var email = User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name;
            if (string.IsNullOrEmpty(email)) return Challenge();

            var appUser = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email);
            if (appUser == null) return Forbid();

            var item = await _db.DatTruocSaches.FirstOrDefaultAsync(d => d.Id == id && d.UserId == appUser.Id);
            if (item == null)
            {
                TempData["Err"] = "Không tìm thấy yêu cầu đặt trước.";
            }
            else
            {
                _db.DatTruocSaches.Remove(item);
                await _db.SaveChangesAsync();
                TempData["Ok"] = "Đã hủy yêu cầu đặt trước.";
            }

            return RedirectToAction("Index", "Account");
        }
    }
}
