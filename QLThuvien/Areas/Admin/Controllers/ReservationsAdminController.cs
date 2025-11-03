using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLThuvien.Models;
using QLThuvien.Services;

namespace QLThuvien.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,ThuThu")]
    public class ReservationsAdminController : Controller
    {
        private readonly ThuVienDbContext _db;
        private readonly MuonTraService _loans;

        public ReservationsAdminController(ThuVienDbContext db, MuonTraService loans)
        {
            _db = db;
            _loans = loans;
        }

        // GET: Admin/ReservationsAdmin?status=pending|open|fulfilled|cancelled|all
        public async Task<IActionResult> Index(string status = "pending")
        {
            IQueryable<DatTruocSach> q = _db.DatTruocSaches
                .Include(d => d.DanhMucSach)
                .Include(d => d.User)
                .AsNoTracking();

            if (status == "pending")
                q = q.Where(d => d.TrangThai == "pending" || d.TrangThai == "open");
            else if (!string.IsNullOrEmpty(status) && status != "all")
                q = q.Where(d => d.TrangThai == status);

            var list = await q.OrderBy(d => d.NgayDat).ToListAsync();
            ViewBag.Status = status;
            return View(list);
        }

        // POST: Admin/ReservationsAdmin/Approve
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var res = await _db.DatTruocSaches
                .Include(d => d.DanhMucSach)
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (res == null)
            {
                TempData["Err"] = "Không tìm thấy yêu cầu đặt trước.";
                return RedirectToAction(nameof(Index));
            }

            if (res.TrangThai is "fulfilled" or "cancelled")
            {
                TempData["Err"] = "Yêu cầu đã được xử lý.";
                return RedirectToAction(nameof(Index));
            }

            // Tìm thẻ đang active của người đặt
            var the = await _db.Thes.FirstOrDefaultAsync(t => t.UserId == res.UserId && t.TrangThai == "active");
            if (the == null)
            {
                TempData["Err"] = "Người dùng chưa có thẻ hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            // Chọn 1 bản thể available của đầu sách
            var copy = await _db.BanTheSaches
                .Where(b => b.DanhMucSachId == res.DanhMucSachId && b.TinhTrang == "available")
                .OrderBy(b => b.Id)
                .FirstOrDefaultAsync();

            if (copy == null)
            {
                TempData["Err"] = "Không còn bản thể sẵn sàng để cho mượn.";
                return RedirectToAction(nameof(Index));
            }

            // Tạo phiếu mượn qua service (service tự set trạng thái bản thể)
            var (ok, msg, loan) = await _loans.BorrowAsync(the.Id, copy.Id);
            if (!ok)
            {
                TempData["Err"] = msg;
                return RedirectToAction(nameof(Index));
            }

            // Đổi trạng thái đặt trước -> fulfilled
            res.TrangThai = "fulfilled";
            await _db.SaveChangesAsync();

            TempData["Ok"] = $"Đã duyệt và tạo phiếu mượn #{loan!.Id} cho {(res.User?.Fullname ?? res.User?.Email)}.";
            return RedirectToAction(nameof(Index));
        }

        // (Tuỳ chọn) Hủy đặt trước
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            var res = await _db.DatTruocSaches.FirstOrDefaultAsync(d => d.Id == id);
            if (res == null)
            {
                TempData["Err"] = "Không tìm thấy yêu cầu đặt trước.";
            }
            else
            {
                res.TrangThai = "cancelled";
                await _db.SaveChangesAsync();
                TempData["Ok"] = "Đã hủy yêu cầu đặt trước.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
