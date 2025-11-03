using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QLThuvien.Models;
using QLThuvien.Services;
using System.Linq;
using System.Threading.Tasks;

namespace QLThuvien.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,ThuThu")] // Chỉ Admin hoặc Thủ thư
    public class ViPhamController : Controller
    {
        private readonly ThuVienDbContext _context;
        private readonly IDichVuViPham _dichVuViPham;

        public ViPhamController(ThuVienDbContext context, IDichVuViPham dichVuViPham)
        {
            _context = context;
            _dichVuViPham = dichVuViPham;
        }

        // GET: /Admin/ViPham
        public async Task<IActionResult> Index(string searchTerm)
        {
            ViewData["CurrentFilter"] = searchTerm;

            var query = _context.ViPhamUsers
                .Include(vp => vp.User) // Đảm bảo tải thông tin User
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                string lower = searchTerm.ToLower();
                query = query.Where(vp =>
                    (vp.User.Fullname != null && vp.User.Fullname.ToLower().Contains(lower)) ||
                    (vp.User.Email != null && vp.User.Email.ToLower().Contains(lower)));
            }

            var model = await query
                .Where(vp => (vp.CountNoShow ?? 0) > 0 || (vp.CountTreHan ?? 0) > 0)
                .OrderByDescending(vp => (vp.CountNoShow ?? 0) + (vp.CountTreHan ?? 0))
                .ThenByDescending(vp => vp.LastUpdated)
                .ToListAsync();

            // 🔑 Chỉ định đường dẫn tuyệt đối tới view Index
            return View("~/Areas/Admin/Views/ViPham/Index.cshtml", model);
        }

        // GET: /Admin/ViPham/Create
        public async Task<IActionResult> Create()
        {
            var userDaViPhamIds = await _context.ViPhamUsers.Select(vp => vp.UserId).ToListAsync();
            var users = await _context.Users
                .Where(u => !userDaViPhamIds.Contains(u.Id))
                .OrderBy(u => u.Fullname)
                .Select(u => new { u.Id, Display = $"{u.Fullname} ({u.Email})" })
                .ToListAsync();

            ViewBag.UserList = new SelectList(users, "Id", "Display");
            return View();
        }

        // POST: /Admin/ViPham/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("UserId,CountNoShow,CountTreHan")] ViPhamUser viPhamUser)
        {
            bool daTonTai = await _context.ViPhamUsers.AnyAsync(vp => vp.UserId == viPhamUser.UserId);
            if (daTonTai)
            {
                ModelState.AddModelError("UserId", "Người dùng này đã có bản ghi vi phạm. Vui lòng vào trang 'Sửa'.");
            }

            ModelState.Remove("User");

            if (ModelState.IsValid)
            {
                viPhamUser.LastUpdated = DateTime.Now;
                _context.Add(viPhamUser);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Thêm bản ghi vi phạm thành công.";
                return RedirectToAction(nameof(Index));
            }

            var users = await _context.Users
                .Select(u => new { u.Id, Display = $"{u.Fullname} ({u.Email})" })
                .ToListAsync();
            ViewBag.UserList = new SelectList(users, "Id", "Display", viPhamUser.UserId);

            return View(viPhamUser);
        }

        // GET: /Admin/ViPham/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var viPhamUser = await _context.ViPhamUsers
                .Include(vp => vp.User)
                .FirstOrDefaultAsync(vp => vp.Id == id);

            if (viPhamUser == null)
            {
                return NotFound();
            }
            return View(viPhamUser);
        }

        // POST: /Admin/ViPham/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,UserId,CountNoShow,CountTreHan")] ViPhamUser viPhamUser)
        {
            if (id != viPhamUser.Id)
            {
                return NotFound();
            }

            ModelState.Remove("User");

            if (ModelState.IsValid)
            {
                try
                {
                    var banGhiGoc = await _context.ViPhamUsers.FindAsync(id);
                    if (banGhiGoc == null)
                    {
                        return NotFound();
                    }

                    banGhiGoc.CountNoShow = viPhamUser.CountNoShow;
                    banGhiGoc.CountTreHan = viPhamUser.CountTreHan;
                    banGhiGoc.LastUpdated = DateTime.Now;

                    _context.Update(banGhiGoc);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.ViPhamUsers.Any(e => e.Id == viPhamUser.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["Success"] = "Cập nhật vi phạm thành công.";
                return RedirectToAction(nameof(Index));
            }

            var user = await _context.Users.FindAsync(viPhamUser.UserId);
            if (user != null)
            {
                viPhamUser.User = user;
            }

            return View(viPhamUser);
        }
    }
}