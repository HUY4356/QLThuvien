//using Microsoft.EntityFrameworkCore;
//using QLThuvien.Models;
//using QLThuvien.Models.Dto;
//using System;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.Extensions.Logging; // Thêm using cho Logging

//namespace QLThuvien.Services
//{
//    public class DichVuDatPhong : IDichVuDatPhong
//    {
//        private readonly ThuVienDbContext _context;
//        private readonly ILogger<DichVuDatPhong> _logger; // Logger

//        public DichVuDatPhong(ThuVienDbContext context, ILogger<DichVuDatPhong> logger)
//        {
//            _context = context;
//            _logger = logger;
//        }

//        public async Task<(bool ThanhCong, string ThongBao, DatPhong? DatPhongMoi)> TaoDatPhongAsync(YeuCauDatPhongDto yeuCau, int userId)
//        {
//            _logger.LogInformation("Bắt đầu xử lý đặt phòng | User={UserId} Phòng={PhongId}", userId, yeuCau.PhongId);
//            _logger.LogInformation("Input (client): Bắt đầu={Start} Kết thúc={End}", yeuCau.GioBatDau, yeuCau.GioKetThuc);

//            // --- CHUẨN HÓA THỜI GIAN VỀ UTC (KHÔNG double-convert) ---
//            DateTime gioBatDauUtc, gioKetThucUtc;
//            try
//            {
//                gioBatDauUtc = NormalizeToUtc(yeuCau.GioBatDau);
//                gioKetThucUtc = NormalizeToUtc(yeuCau.GioKetThuc);
//            }
//            catch (ArgumentOutOfRangeException ex)
//            {
//                _logger.LogError(ex, "DateTime không hợp lệ nhận từ client.");
//                return (false, "Định dạng thời gian không hợp lệ.", null);
//            }

//            if (gioKetThucUtc <= gioBatDauUtc)
//                return (false, "Giờ kết thúc phải sau giờ bắt đầu.", null);

//            // Cho phép lệch nhỏ 1 phút để tránh drift giữa client/server
//            if (gioBatDauUtc < DateTime.UtcNow.AddMinutes(-1))
//                return (false, "Không thể đặt phòng ở thời điểm đã qua.", null);

//            _logger.LogInformation("Input (UTC): Bắt đầu={StartUtc} Kết thúc={EndUtc}", gioBatDauUtc, gioKetThucUtc);
//            // -----------------------------------------------------------

//            // 1) Kiểm tra User
//            var user = await _context.Users.FindAsync(userId);
//            if (user == null)
//            {
//                _logger.LogWarning("Không tìm thấy User ID: {UserId}", userId);
//                return (false, "Người dùng không tồn tại.", null);
//            }

//            // 2) Kiểm tra Phòng
//            var phong = await _context.Phongs.FindAsync(yeuCau.PhongId);
//            if (phong == null)
//            {
//                _logger.LogWarning("Không tìm thấy Phòng ID: {PhongId}", yeuCau.PhongId);
//                return (false, "Phòng không tồn tại.", null);
//            }

//            // 3) Kiểm tra Bảo trì
//            if (phong.TrangThai == RoomStatus.BaoTri)
//            {
//                _logger.LogWarning("Phòng ID {PhongId} đang bảo trì.", yeuCau.PhongId);
//                return (false, "Phòng đang được bảo trì, không thể đặt.", null);
//            }

//            // 4) Kiểm tra trùng lịch (UTC). Dùng < và > để cho phép chạm biên (End == Start không tính trùng)
//            _logger.LogInformation("Kiểm tra trùng lịch UTC...");
//            var overlappingBooking = await _context.DatPhongs
//                .AsNoTracking()
//                .FirstOrDefaultAsync(dp =>
//                    dp.PhongId == yeuCau.PhongId
//                    && (dp.TrangThai == null || dp.TrangThai != "Huy") // bỏ các lịch đã huỷ nếu có
//                    && dp.GioBatDau < gioKetThucUtc
//                    && dp.GioKetThuc > gioBatDauUtc
//                );

//            if (overlappingBooking != null)
//            {
//                _logger.LogWarning("Trùng lịch với ID={Id} [{Start} - {End}] (UTC)",
//                    overlappingBooking.Id, overlappingBooking.GioBatDau, overlappingBooking.GioKetThuc);

//                var startLocal = overlappingBooking.GioBatDau.ToLocalTime();
//                var endLocal = overlappingBooking.GioKetThuc.ToLocalTime();
//                return (false, $"Khung giờ bạn chọn trùng với lượt đặt khác ({startLocal:HH:mm} - {endLocal:HH:mm}).", null);
//            }

//            // 5) Tạo bản ghi mới (lưu UTC)
//            var newBooking = new DatPhong
//            {
//                UserId = userId,
//                PhongId = yeuCau.PhongId,
//                GioBatDau = gioBatDauUtc,
//                GioKetThuc = gioKetThucUtc,
//                NgayDat = DateTime.UtcNow,
//                TrangThai = "DaXacNhan"
//            };

//            try
//            {
//                _context.DatPhongs.Add(newBooking);
//                await _context.SaveChangesAsync();
//                _logger.LogInformation("Đặt phòng thành công. ID mới: {Id}", newBooking.Id);
//                return (true, "Đặt phòng thành công!", newBooking);
//            }
//            catch (DbUpdateException dbEx)
//            {
//                _logger.LogError(dbEx, "Lỗi khi lưu đặt phòng.");
//                var msg = dbEx.InnerException?.Message ?? dbEx.Message;
//                return (false, $"Không lưu được vào CSDL: {msg}", null);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Lỗi không xác định khi lưu đặt phòng.");
//                return (false, "Đã xảy ra lỗi phía máy chủ khi lưu đặt phòng.", null);
//            }
//        }

//        // === Helper: Chuẩn hoá mọi DateTime về UTC, tránh double-convert ===
//        private static DateTime NormalizeToUtc(DateTime dt)
//        {
//            return dt.Kind switch
//            {
//                DateTimeKind.Utc => dt,
//                DateTimeKind.Local => dt.ToUniversalTime(),
//                _ => DateTime.SpecifyKind(dt, DateTimeKind.Local).ToUniversalTime()
//            };
//        }
//    }
//}
