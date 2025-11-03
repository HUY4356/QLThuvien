using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLThuvien.Models;
using System.Threading.Tasks;

namespace QLThuvien.Areas.Admin.Controllers
{
    [Area("Admin")]
    // [Authorize(Roles = "Admin,ThuThu")] // nếu cần
    public class BoSungTaiLieuController : Controller   // <— bỏ chữ x
    {
        private readonly ThuVienDbContext _db;
        public BoSungTaiLieuController(ThuVienDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var list = await _db.BoSungTaiLieus.AsNoTracking().ToListAsync();
            return View(list);
        }

        public async Task<IActionResult> Details(int id)
        {
            var item = await _db.BoSungTaiLieus.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BoSungTaiLieu model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.BoSungTaiLieus.Add(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var item = await _db.BoSungTaiLieus.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BoSungTaiLieu model)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            _db.Update(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.BoSungTaiLieus.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _db.BoSungTaiLieus.FindAsync(id);
            if (item != null)
            {
                _db.BoSungTaiLieus.Remove(item);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
