using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QLThuvien.Models;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace QLThuvien.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DanhMucSachesController : Controller
    {
        private readonly ThuVienDbContext _db;
        private readonly IWebHostEnvironment _env;

        public DanhMucSachesController(ThuVienDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var list = await _db.DanhMucSaches.AsNoTracking().ToListAsync();
            return View(list);
        }

        // ================= CREATE =================
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.NhomSachId = new SelectList(_db.NhomSaches.AsNoTracking(), "Id", "TenNhom");
            return View(new DanhMucSachCreateVm());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DanhMucSachCreateVm vm)
        {
            void Refill() =>
                ViewBag.NhomSachId = new SelectList(_db.NhomSaches.AsNoTracking(), "Id", "TenNhom", vm.NhomSachId);

            if (await _db.DanhMucSaches.AnyAsync(x => x.MaSach == vm.MaSach))
                ModelState.AddModelError(nameof(vm.MaSach), "Mã sách đã tồn tại.");

            if (vm.AnhBiaFile is { Length: > 0 })
            {
                var allow = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var ext = Path.GetExtension(vm.AnhBiaFile.FileName).ToLowerInvariant();
                if (!allow.Contains(ext))
                    ModelState.AddModelError(nameof(vm.AnhBiaFile), "Chỉ chấp nhận JPG/PNG/WEBP.");
            }

            if (!ModelState.IsValid)
            {
                Refill();
                return View(vm);
            }

            string? savedUrl = null;
            if (vm.AnhBiaFile is { Length: > 0 })
            {
                var folder = Path.Combine(_env.WebRootPath, "img", "books");
                Directory.CreateDirectory(folder);
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(vm.AnhBiaFile.FileName).ToLowerInvariant()}";
                using var fs = System.IO.File.Create(Path.Combine(folder, fileName));
                await vm.AnhBiaFile.CopyToAsync(fs);
                savedUrl = $"/img/books/{fileName}";
            }

            var entity = new DanhMucSach
            {
                NhomSachId = vm.NhomSachId,
                MaSach = vm.MaSach,
                TenSach = vm.TenSach,
                TacGia = vm.TacGia,
                DonGia = vm.DonGia,
                Slton = vm.Slton,
                ViTriKe = vm.ViTriKe,
                Mota = vm.Mota,
                AnhBiaUrl = savedUrl
            };

            _db.DanhMucSaches.Add(entity);
            await _db.SaveChangesAsync();          // cần Id để sinh bản thể

            await EnsureCopiesMatchStock(entity);  // <<< TỰ SINH BẢN THỂ DỰA TRÊN Slton

            TempData["OK"] = "Đã thêm đầu sách mới.";
            return RedirectToAction(nameof(Index));
        }

        // ================= EDIT =================
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _db.DanhMucSaches.FindAsync(id);
            if (item == null) return NotFound();

            ViewBag.NhomSachId = new SelectList(_db.NhomSaches.AsNoTracking(), "Id", "TenNhom", item.NhomSachId);
            return View(item);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("Id,NhomSachId,MaSach,TenSach,TacGia,DonGia,Slton,ViTriKe,AnhBiaUrl,Mota")]
            DanhMucSach m,
            IFormFile? AnhBiaFile)
        {
            if (id != m.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                ViewBag.NhomSachId = new SelectList(_db.NhomSaches.AsNoTracking(), "Id", "TenNhom", m.NhomSachId);
                return View(m);
            }

            if (AnhBiaFile is { Length: > 0 })
            {
                var allow = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var ext = Path.GetExtension(AnhBiaFile.FileName).ToLowerInvariant();
                if (!allow.Contains(ext))
                {
                    ModelState.AddModelError("AnhBiaFile", "Chỉ chấp nhận JPG/PNG/WEBP.");
                    ViewBag.NhomSachId = new SelectList(_db.NhomSaches.AsNoTracking(), "Id", "TenNhom", m.NhomSachId);
                    return View(m);
                }

                var folder = Path.Combine(_env.WebRootPath, "img", "books");
                Directory.CreateDirectory(folder);
                var fileName = $"{Guid.NewGuid()}{ext}";
                using var fs = System.IO.File.Create(Path.Combine(folder, fileName));
                await AnhBiaFile.CopyToAsync(fs);

                m.AnhBiaUrl = $"/img/books/{fileName}";
            }

            _db.Update(m);
            await _db.SaveChangesAsync();

            await EnsureCopiesMatchStock(m);   // <<< CẬP NHẬT BẢN THỂ KHI SỬA Slton

            TempData["OK"] = "Đã cập nhật đầu sách.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.DanhMucSaches.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _db.DanhMucSaches.FindAsync(id);
            if (item != null)
            {
                _db.DanhMucSaches.Remove(item);
                await _db.SaveChangesAsync();
                // Tùy chính sách: cũng có thể xóa/retire các bản thể ở đây
            }
            return RedirectToAction(nameof(Index));
        }

        // ===========================================================
        // Helper: Đồng bộ số bản thể (BanTheSach) theo Slton
        // - Nếu thiếu: tự thêm BanTheSach với mã vạch tăng dần MaSach-001, -002, ...
        // - Nếu dư: chuyển trạng thái 'retired' cho phần dư (ưu tiên các bản thể đang 'available')
        // ===========================================================
        [HttpPost]
        public async Task<IActionResult> SyncAllCopies()
        {
            var all = await _db.DanhMucSaches.ToListAsync();
            foreach (var s in all)
                await EnsureCopiesMatchStock(s);
            TempData["OK"] = "Đã đồng bộ bản thể với tồn kho.";
            return RedirectToAction(nameof(Index));
        }

        private async Task EnsureCopiesMatchStock(DanhMucSach sach)
        {
            // Tải toàn bộ bản thể của cuốn này
            var copies = await _db.BanTheSaches
                .Where(b => b.DanhMucSachId == sach.Id)
                .OrderBy(b => b.Id)
                .ToListAsync();

            var target = Math.Max(0, sach.Slton);
            var current = copies.Count;

            // ====== THÊM NẾU THIẾU ======
            if (current < target)
            {
                // Xác định số thứ tự tiếp theo dựa theo MaVach hiện có
                int nextSeq = 1;
                var tailNum = new Regex(@"\d+$");
                foreach (var mv in copies.Select(c => c.MaVach ?? string.Empty))
                {
                    var m = tailNum.Match(mv);
                    if (m.Success && int.TryParse(m.Value, out var n) && n >= nextSeq)
                        nextSeq = n + 1;
                }

                int need = target - current;
                for (int i = 0; i < need; i++)
                {
                    string maVach = $"{sach.MaSach}-{(nextSeq + i):D3}";
                    _db.BanTheSaches.Add(new BanTheSach
                    {
                        DanhMucSachId = sach.Id,
                        MaVach = maVach,
                        TinhTrang = "available"
                    });
                }
                await _db.SaveChangesAsync();
            }
            // ====== DƯ THÌ "RETIRED" PHẦN DƯ (không xóa, không đụng bản thể đang mượn) ======
            else if (current > target)
            {
                int over = current - target;

                // Chỉ chọn bản thể đang available để “retire”
                var toRetire = copies
                    .Where(b => string.Equals(b.TinhTrang, "available", StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(b => b.Id)     // bỏ bản thể mới thêm trước
                    .Take(over)
                    .ToList();

                foreach (var c in toRetire)
                    c.TinhTrang = "retired";

                if (toRetire.Count > 0)
                    await _db.SaveChangesAsync();
            }
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> AutoCopies(int id, int count = 1)
        {
            var book = await _db.DanhMucSaches.FindAsync(id);
            if (book == null) return NotFound();

            var existed = await _db.BanTheSaches.CountAsync(c => c.DanhMucSachId == id);
            for (int i = 0; i < count; i++)
            {
                _db.BanTheSaches.Add(new BanTheSach
                {
                    DanhMucSachId = id,
                    MaVach = $"{book.MaSach}-{existed + i + 1:000}",
                    TinhTrang = "available"
                });
            }
            await _db.SaveChangesAsync();
            TempData["OK"] = $"Đã tạo {count} bản thể.";
            return RedirectToAction("Edit", new { id });
        }

    }
}
