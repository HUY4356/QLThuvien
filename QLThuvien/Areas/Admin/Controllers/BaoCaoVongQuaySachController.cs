using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLThuvien.Models;

// Cập nhật namespace để phù hợp với cấu trúc Area
namespace QLThuvien.Areas.Admin.Controllers
{
    // Thêm attribute [Area("Admin")] để ASP.NET Core biết controller này thuộc Area Admin
    [Area("Admin")]
    [Authorize(Roles = "Admin,ThuThu")]
    public class BaoCaoVongQuaySachController : Controller
    {
        private readonly ThuVienDbContext _db;

        public BaoCaoVongQuaySachController(ThuVienDbContext db)
        {
            _db = db;
        }

        // GET: Admin/BaoCaoVongQuaySach
        public async Task<IActionResult> Index()
        {
            var list = await _db.BaoCaoVongQuaySach
                .Include(x => x.DanhMucSach)
                .AsNoTracking()
                .ToListAsync();
            return View(list);
        }

        // GET: Admin/BaoCaoVongQuaySach/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var item = await _db.BaoCaoVongQuaySach
                .Include(x => x.DanhMucSach)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (item == null) return NotFound();
            return View(item);
        }

        // GET: Admin/BaoCaoVongQuaySach/Create
        public IActionResult Create() => View();

        // POST: Admin/BaoCaoVongQuaySach/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BaoCaoVongQuaySach model)
        {
            if (!ModelState.IsValid) return View(model);

            _db.BaoCaoVongQuaySach.Add(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/BaoCaoVongQuaySach/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _db.BaoCaoVongQuaySach.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: Admin/BaoCaoVongQuaySach/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BaoCaoVongQuaySach model)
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
                var exists = await _db.BaoCaoVongQuaySach.AnyAsync(x => x.Id == id);
                if (!exists) return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/BaoCaoVongQuaySach/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.BaoCaoVongQuaySach
                .Include(x => x.DanhMucSach)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (item == null) return NotFound();
            return View(item);
        }

        // POST: Admin/BaoCaoVongQuaySach/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _db.BaoCaoVongQuaySach.FindAsync(id);
            if (item != null)
            {
                _db.BaoCaoVongQuaySach.Remove(item);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}