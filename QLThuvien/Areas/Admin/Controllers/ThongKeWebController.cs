// Controllers/ThongKeWebController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLThuvien.Data;     // ThuVienDbContext
using QLThuvien.Models;
using System.Linq;
using System.Threading.Tasks;

namespace QLThuvien.Controllers
{
    public class ThongKeWebController : Controller
    {
        private readonly ThuVienDbContext _db;

        public ThongKeWebController(ThuVienDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var topSach = await _db.MuonTras
                .Include(mt => mt.BanTheSach)
                    .ThenInclude(bts => bts.DanhMucSach)
                .GroupBy(mt => mt.BanTheSach.DanhMucSachId)
                .Select(g => new
                {
                    TenSach = g.Select(x => x.BanTheSach.DanhMucSach.TenSach).FirstOrDefault(),
                    SoLanMuon = g.Count()
                })
                .OrderByDescending(x => x.SoLanMuon)
                .Take(10)
                .ToListAsync();

            var topPhong = await _db.DatPhongs
                .Include(dp => dp.Phong)
                .GroupBy(dp => dp.PhongId)
                .Select(g => new
                {
                    TenPhong = g.Select(x => x.Phong.TenPhong).FirstOrDefault(),
                    SoLanDat = g.Count()
                })
                .OrderByDescending(x => x.SoLanDat)
                .Take(10)
                .ToListAsync();

            ViewBag.TopSach = topSach;
            ViewBag.TopPhong = topPhong;
            return View();
        }
    }
}
