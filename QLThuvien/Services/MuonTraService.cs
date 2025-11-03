using Microsoft.EntityFrameworkCore;
using QLThuvien.Models;

namespace QLThuvien.Services
{
    public class MuonTraService
    {
        private readonly ThuVienDbContext _db;
        public MuonTraService(ThuVienDbContext db) => _db = db;

        public async Task<(bool ok, string msg, MuonTra? loan)> BorrowAsync(int theId, int banTheSachId)
        {
            using var tx = await _db.Database.BeginTransactionAsync();

            // 1) Thẻ & người dùng
            var the = await _db.Thes
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Id == theId);

            if (the == null) return (false, "Không tìm thấy thẻ.", null);
            if (!string.Equals(the.TrangThai, "active", StringComparison.OrdinalIgnoreCase))
                return (false, "Thẻ không hoạt động.", null);
            // HanThe là DateTime (không nullable) và luôn có giá trị hợp lệ
            if (the.HanThe.Date < DateTime.Today)
                return (false, "Thẻ đã hết hạn.", null);


            // 2) Hạn mức theo vai trò
            var roleId = the.User?.RoleId ?? 0;
            var hm = await _db.HanMucs.AsNoTracking().FirstOrDefaultAsync(x => x.RoleId == roleId);
            int maxBooks = hm?.MaxBooks ?? 10;
            int maxDays = hm?.MaxDays ?? 14;
            decimal maxFines = hm?.MaxFines ?? 0;

            // 3) Kiểm tra số sách đang mượn & tiền phạt
            var openCount = await _db.MuonTras.CountAsync(m => m.TheId == the.Id && m.NgayTra == null);
            if (openCount >= maxBooks)
                return (false, $"Bạn đã đạt tối đa {maxBooks} cuốn.", null);

            var unpaidFine = await _db.MuonTras
                .Where(m => m.TheId == the.Id && m.NgayTra == null && m.TienPhat != null)
                .SumAsync(m => (decimal?)m.TienPhat) ?? 0m;
            if (unpaidFine > maxFines)
                return (false, "Vượt quá hạn mức tiền phạt.", null);

            // 4) Lấy bản thể & khoá
            var copy = await _db.BanTheSaches
                .FirstOrDefaultAsync(b => b.Id == banTheSachId && b.TinhTrang == "available");
            if (copy == null) return (false, "Bản thể không sẵn sàng.", null);

            // 5) Ghi mượn
            copy.TinhTrang = "borrowed";
            var loan = new MuonTra
            {
                TheId = the.Id,
                BanTheSachId = copy.Id,
                NgayMuon = DateTime.Now,
                DueDate = DateTime.Now.AddDays(maxDays),
                NgayTra = null,
                SoLanGiaHan = 0,
                TienPhat = 0,
                TrangThai = "open"
            };

            _db.MuonTras.Add(loan);
            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            return (true, "Đăng ký mượn thành công.", loan);
        }

        public async Task<(bool ok, string msg, MuonTra? loan)> BorrowByCatalogAsync(int theId, int danhMucSachId)
        {
            // Chọn 1 bản thể sẵn có theo đầu sách
            var copy = await _db.BanTheSaches
                .Where(b => b.DanhMucSachId == danhMucSachId && b.TinhTrang == "available")
                .OrderBy(b => b.Id)
                .FirstOrDefaultAsync();

            if (copy == null) return (false, "Hiện chưa còn bản thể sẵn sàng.", null);

            return await BorrowAsync(theId, copy.Id);
        }

        // (Tuỳ chọn) Các hàm Renew/Return/Fine của bạn có thể giữ nguyên
        public async Task<(bool ok, string msg, MuonTra? loan)> RenewAsync(int muonTraId)
        {
            var loan = await _db.MuonTras.FindAsync(muonTraId);
            if (loan == null || loan.NgayTra != null) return (false, "Không tìm thấy lượt mượn.", null);

            loan.DueDate = loan.DueDate.AddDays(7);
            loan.SoLanGiaHan += 1;
            await _db.SaveChangesAsync();
            return (true, "Gia hạn thành công.", loan);
        }

        public async Task<(bool ok, string msg, MuonTra? loan)> ReturnAsync(int muonTraId)
        {
            var loan = await _db.MuonTras
                .Include(m => m.BanTheSach)
                .FirstOrDefaultAsync(m => m.Id == muonTraId);
            if (loan == null || loan.NgayTra != null) return (false, "Không tìm thấy lượt mượn.", null);

            loan.NgayTra = DateTime.Now;
            loan.TrangThai = "returned";
            loan.BanTheSach.TinhTrang = "available";
            await _db.SaveChangesAsync();
            return (true, "Trả sách thành công.", loan);
        }

        public async Task<decimal> PreviewFineAsync(int muonTraId)
        {
            var loan = await _db.MuonTras.FindAsync(muonTraId);
            if (loan == null) return 0m;
            var daysLate = (DateTime.Now.Date - loan.DueDate.Date).Days;
            return daysLate > 0 ? daysLate * 1000m : 0m; // ví dụ 1.000đ/ngày
        }
    }
}
