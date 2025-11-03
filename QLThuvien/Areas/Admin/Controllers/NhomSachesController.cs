using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLThuvien.Models;

namespace QLTL.Controllers
{
    public class NhomSachesController : Controller
    {
        private readonly ThuVienDbContext _db;
        public NhomSachesController(ThuVienDbContext db) => _db = db;

        // GET: NhomSaches
        public async Task<IActionResult> Index()
        {
            var data = await _db.NhomSaches.AsNoTracking().ToListAsync();
            return View(data);
        }

        // GET: NhomSaches/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var item = await _db.NhomSaches.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        // GET: NhomSaches/Create
        public IActionResult Create() => View();

        // POST: NhomSaches/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaNhom,TenNhom")] NhomSach model)
        {
            if (!ModelState.IsValid) return View(model);

            _db.NhomSaches.Add(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: NhomSaches/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _db.NhomSaches.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: NhomSaches/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,MaNhom,TenNhom")] NhomSach model)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            try
            {
                _db.Update(model);
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                var exists = await _db.NhomSaches.AnyAsync(e => e.Id == id);
                if (!exists) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: NhomSaches/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.NhomSaches.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: NhomSaches/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _db.NhomSaches.FindAsync(id);
            if (item != null)
            {
                _db.NhomSaches.Remove(item);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
