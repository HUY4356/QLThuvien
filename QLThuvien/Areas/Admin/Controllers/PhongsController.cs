using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLThuvien.Data;
using QLThuvien.Models;
using QLThuvien.Models.Dto;
using QLThuvien.ViewModels;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace QLThuvien.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PhongsController : Controller  
    {
        private readonly ThuVienDbContext _db;

        public PhongsController(ThuVienDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> Index(RoomStatus? trangThai, DateTime? tuNgay, DateTime? denNgay)
        {
            var roomsQuery = _db.Phongs.AsNoTracking();
            if (trangThai.HasValue)
                roomsQuery = roomsQuery.Where(p => p.TrangThai == trangThai.Value);

            var danhSachPhong = await roomsQuery.ToListAsync();

            DateTime? fromUtc = tuNgay.HasValue ? (tuNgay.Value.Kind switch
            {
                DateTimeKind.Utc => tuNgay.Value,
                DateTimeKind.Local => tuNgay.Value.ToUniversalTime(),
                _ => DateTime.SpecifyKind(tuNgay.Value, DateTimeKind.Local).ToUniversalTime()
            }) : (DateTime?)null;

            DateTime? toUtc = denNgay.HasValue ? (denNgay.Value.Kind switch
            {
                DateTimeKind.Utc => denNgay.Value,
                DateTimeKind.Local => denNgay.Value.ToUniversalTime(),
                _ => DateTime.SpecifyKind(denNgay.Value, DateTimeKind.Local).ToUniversalTime()
            }) : (DateTime?)null;

            var lichDatPhong = await _db.DatPhongs
                .AsNoTracking()
                .Where(dp => dp.GioKetThuc > DateTime.UtcNow
                             && (!fromUtc.HasValue || dp.GioBatDau >= fromUtc.Value)
                             && (!toUtc.HasValue || dp.GioKetThuc <= toUtc.Value))
                .OrderBy(dp => dp.GioBatDau)
                .ToListAsync();

            var lichTheoPhong = lichDatPhong
                .GroupBy(dp => dp.PhongId)
                .ToDictionary(g => g.Key, g => g.Select(dp => new DatPhongDto(dp)).ToList());

            var vm = new PhongViewModel
            {
                DanhSachPhong = danhSachPhong,
                LichDatPhong = lichTheoPhong,
                CurrentUserId = null
            };

            return View(vm);
        }

        [HttpGet]
        public IActionResult Create()
        {
            // giá trị mặc định
            return View(new Phong { TrangThai = RoomStatus.Trong, LoaiPhong = RoomType.Nhom });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TenPhong,LoaiPhong,SucChua,DienTich,TrangThai")] Phong phong)
        {
            if (!ModelState.IsValid) return View(phong);
            phong.CreatedAt = DateTime.UtcNow;
            _db.Phongs.Add(phong);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ====== SỬA ======
        // GET: /Admin/Phongs/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var phong = await _db.Phongs.FindAsync(id);
            if (phong == null) return NotFound();
            return View(phong);
        }

        // POST: /Admin/Phongs/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TenPhong,LoaiPhong,SucChua,DienTich,TrangThai")] Phong phong)
        {
            if (id != phong.Id) return BadRequest();
            if (!ModelState.IsValid) return View(phong);

            try
            {
                // giữ nguyên CreatedAt nếu có
                _db.Entry(phong).Property(p => p.CreatedAt).IsModified = false;
                _db.Update(phong);
                await _db.SaveChangesAsync();
                TempData["Message"] = "Đã cập nhật phòng.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _db.Phongs.AnyAsync(p => p.Id == id)) return NotFound();
                throw;
            }
        }

        // ====== XÓA ======
        // POST: /Admin/Phongs/Delete/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var phong = await _db.Phongs.FindAsync(id);
            if (phong == null) return NotFound();

            _db.Phongs.Remove(phong);
            await _db.SaveChangesAsync();
            TempData["Message"] = "Đã xóa phòng.";
            return RedirectToAction(nameof(Index));
        }

    }
}
