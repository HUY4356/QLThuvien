using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLThuvien.Models;
using QLThuvien.ViewModels;
using System.Linq;
using System.Threading.Tasks;

namespace QLThuvien.Controllers
{
    [AllowAnonymous]
    public class SachController : Controller
    {
        private readonly ThuVienDbContext _db;
        public SachController(ThuVienDbContext db) => _db = db;

        // GET /Sach/Detail/5
        [HttpGet("/Sach/Detail/{id:int}")]
        public async Task<IActionResult> Detail(int id)
        {
            // Chi tiết sách + nhóm + số bản thể còn available
            var vm = await _db.DanhMucSaches
                .Where(x => x.Id == id)
                .Select(x => new SachDetailVm
                {
                    Id = x.Id,
                    MaSach = x.MaSach,
                    TenSach = x.TenSach,
                    TacGia = x.TacGia,
                    DonGia = x.DonGia,
                    Slton = x.Slton,
                    ViTriKe = x.ViTriKe,
                    Mota = x.Mota,
                    AnhBiaUrl = x.AnhBiaUrl,
                    Nhom = x.NhomSach != null ? x.NhomSach.TenNhom : null,
                    SoBanSaoCon = _db.BanTheSaches
                        .Count(b => b.DanhMucSachId == x.Id && b.TinhTrang == "available")
                })
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (vm == null) return NotFound();

            // Lấy nhóm để gợi ý sách liên quan (không cần thay đổi ViewModel)
            var nhomId = await _db.DanhMucSaches
                .Where(s => s.Id == id)
                .Select(s => s.NhomSachId)
                .FirstOrDefaultAsync();

            ViewBag.Related = await _db.DanhMucSaches
                .Where(s => s.NhomSachId == nhomId && s.Id != id)
                .OrderByDescending(s => s.Id)
                .Take(10)
                .AsNoTracking()
                .ToListAsync();

            ViewBag.AvailableCount = await _db.BanTheSaches
                .Where(b => b.DanhMucSachId == id && b.TinhTrang == "available")
                .CountAsync();
            // Id bản thể sẵn sàng để Post mượn
            ViewBag.AvailableCopyId = await _db.BanTheSaches
                .Where(b => b.DanhMucSachId == id && b.TinhTrang == "available")
                .Select(b => b.Id)
                .FirstOrDefaultAsync();

            return View(vm); // Views/Sach/Detail.cshtml
        }
    }
}
