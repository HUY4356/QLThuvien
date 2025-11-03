using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLThuvien.Models;
using QLThuvien.Services;

namespace QLThuvien.Controllers;

[Authorize]
public class LoansController : Controller
{
    private readonly MuonTraService _svc;
    private readonly ThuVienDbContext _db;

    public LoansController(MuonTraService svc, ThuVienDbContext db)
    {
        _svc = svc;
        _db = db;
    }

    // POST: /Loans/Borrow   (mượn theo bản thể)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Borrow(int banTheSachId)
    {
        var userEmail = User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name;
        if (string.IsNullOrEmpty(userEmail)) return Challenge();

        var appUser = await _db.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
        if (appUser == null) return Forbid();

        var the = await _db.Thes.FirstOrDefaultAsync(t => t.UserId == appUser.Id && t.TrangThai == "active");
        if (the == null)
        {
            TempData["Err"] = "Không tìm thấy thẻ hợp lệ.";
            return RedirectToAction("Index", "Account");
        }

        var (ok, msg, loan) = await _svc.BorrowAsync(the.Id, banTheSachId);
        TempData[ok ? "Ok" : "Err"] = msg;

        // Điều hướng về trang chi tiết đầu sách
        var dmId = loan?.BanTheSach?.DanhMucSachId
                   ?? await _db.BanTheSaches.Where(b => b.Id == banTheSachId).Select(b => (int?)b.DanhMucSachId).FirstOrDefaultAsync()
                   ?? 0;
        return RedirectToAction("Detail", "Sach", new { id = dmId });
    }

    // POST: /Loans/BorrowByCatalog   (mượn tự chọn bản thể theo đầu sách)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> BorrowByCatalog(int danhMucSachId)
    {
        var userEmail = User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name;
        if (string.IsNullOrEmpty(userEmail)) return Challenge();

        var appUser = await _db.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
        if (appUser == null) return Forbid();

        var the = await _db.Thes.FirstOrDefaultAsync(t => t.UserId == appUser.Id && t.TrangThai == "active");
        if (the == null)
        {
            TempData["Err"] = "Không tìm thấy thẻ hợp lệ.";
            return RedirectToAction("Detail", "Sach", new { id = danhMucSachId });
        }

        var (ok, msg, _loan) = await _svc.BorrowByCatalogAsync(the.Id, danhMucSachId);
        TempData[ok ? "Ok" : "Err"] = msg;
        return RedirectToAction("Detail", "Sach", new { id = danhMucSachId });
    }

    // POST: /Loans/Renew
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Renew(int muonTraId)
    {
        var (ok, msg, loan) = await _svc.RenewAsync(muonTraId);
        TempData[ok ? "Ok" : "Err"] = msg;
        return RedirectToAction("Index", "Account");
    }

    // POST: /Loans/Return
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Return(int muonTraId)
    {
        var (ok, msg, loan) = await _svc.ReturnAsync(muonTraId);
        TempData[ok ? "Ok" : "Err"] = msg;
        return RedirectToAction("Index", "Account");
    }

    // GET: /Loans/PreviewFine?muonTraId=...
    [HttpGet]
    public async Task<IActionResult> PreviewFine(int muonTraId)
    {
        var fine = await _svc.PreviewFineAsync(muonTraId);
        return Json(new { ok = true, fine });
    }
}
