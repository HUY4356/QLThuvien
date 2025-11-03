using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QLThuvien.Services;

namespace QLThuvien.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,ThuThu")]
    public class LoansController : Controller
    {
        private readonly MuonTraService _svc;
        public LoansController(MuonTraService svc) => _svc = svc;

        // POST: /Admin/Loans/Borrow
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Borrow(int theId, int banTheSachId)
        {
            var (ok, msg, _) = await _svc.BorrowAsync(theId, banTheSachId);
            TempData[ok ? "Ok" : "Err"] = msg;
            return RedirectToAction("Index", "Cards");
        }

        // POST: /Admin/Loans/Renew
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Renew(int muonTraId)
        {
            var (ok, msg, loan) = await _svc.RenewAsync(muonTraId);
            TempData[ok ? "Ok" : "Err"] = msg;
            return RedirectToAction("Index", "Cards");
        }

        // POST: /Admin/Loans/Return
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(int muonTraId)
        {
            var (ok, msg, loan) = await _svc.ReturnAsync(muonTraId);
            TempData[ok ? "Ok" : "Err"] = msg;
            return RedirectToAction("Index", "Cards");
        }

        // GET: /Admin/Loans/PreviewFine?muonTraId=...
        [HttpGet]
        public async Task<IActionResult> PreviewFine(int muonTraId)
        {
            var fine = await _svc.PreviewFineAsync(muonTraId);
            return Json(new { ok = true, fine });
        }
    }
}
