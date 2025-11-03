using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;          // <— thêm
using Microsoft.Extensions.Logging;
using QLThuvien.Models;
using System.Diagnostics;
using System.Linq;                            // <— thêm
using System.Threading.Tasks;                 // <— thêm

namespace QLThuvien.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ThuVienDbContext _db; // <— thêm

        public HomeController(ILogger<HomeController> logger, ThuVienDbContext db) // <— sửa
        {
            _logger = logger;
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            // Lấy 12 đầu sách mới nhất (có ảnh nếu có)
            var books = await _db.DanhMucSaches
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Take(12)
                .ToListAsync();

            return View(books); // View nhận IEnumerable<DanhMucSach>
        }

        public IActionResult rent() => View();
        public IActionResult premium() => View();
        public IActionResult product() => View();
        public IActionResult payment() => View();
        public IActionResult account() => View();
        public async Task<IActionResult> Category(int? nhomId, string? q, int page = 1, int pageSize = 15)
        {
            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 60) pageSize = 15;

            // Dropdown nhóm (dùng asp-items => KHÔNG có C# trong attribute <option>)
            var nhoms = await _db.NhomSaches.AsNoTracking()
                                .OrderBy(x => x.TenNhom)
                                .ToListAsync();
            ViewBag.NhomSelect = new SelectList(nhoms, "Id", "TenNhom", nhomId);

            // Lọc
            var query = _db.DanhMucSaches.AsNoTracking().AsQueryable();
            if (nhomId.HasValue && nhomId.Value > 0)
                query = query.Where(x => x.NhomSachId == nhomId.Value);

            if (!string.IsNullOrWhiteSpace(q))
            {
                var k = q.Trim();
                query = query.Where(x => x.TenSach.Contains(k) || x.TacGia.Contains(k) || x.MaSach.Contains(k));
            }

            var total = await query.CountAsync();
            var items = await query.OrderByDescending(x => x.Id)
                                   .Skip((page - 1) * pageSize)
                                   .Take(pageSize)
                                   .ToListAsync();

            var vm = new CategoryListVm
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                Total = total,
                NhomId = nhomId,
                Q = q
            };

            return View(vm); // Views/Category/Index.cshtml
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
