using QLThuvien.Models;
using System;
using System.Collections.Generic;

namespace QLThuvien.ViewModels
{
    public class AccountLoanItemVm
    {
        public int MuonTraId { get; set; }
        public string TenSach { get; set; } = "";
        public string? MaVach { get; set; }
        public DateTime? DueDate { get; set; }
        public string TrangThai { get; set; } = "";
    }

    public class ReservationItemVm
    {
        public int DatTruocSachId { get; set; }
        public string TenSach { get; set; } = "";
        public DateTime NgayDat { get; set; }
        public string TrangThai { get; set; } = "";
    }

    public class RoomReservationItemVm
    {
        public int DatPhongId { get; set; }
        public string TenPhong { get; set; } = "";
        public DateTime NgayDat { get; set; }
        public DateTime GioBatDau { get; set; }
        //public string? Buoi { get; set; }           // ví dụ: "sang" / "trua" / "chieu"
        public string TrangThai { get; set; } = ""; // ví dụ: "pending" / "confirmed" / ...
    }

    public class AccountPageVm
    {
        // Thông tin hiển thị ở thẻ hội viên
        public string Fullname { get; set; } = "";
        public string Email { get; set; } = "";
        public string? TheCode { get; set; }
        //public string? HanThe { get; set; }
        public string? CapDo { get; set; }            // tuỳ bạn map theo bảng hạng thẻ
        public DateTime? ExpireAt { get; set; }       // nếu bạn chưa có cột hết hạn, có thể để null

        // Mượn sách
        public int BorrowedCount { get; set; }
        public int BorrowLimit { get; set; } = 8;    // nếu hệ thống có bảng HạnMục thì map dynamic
        public List<AccountLoanItemVm> Loans { get; set; } = new();
        public bool HasCard { get; set; }

        public List<RoomReservationItemVm> RoomReservations { get; set; } = new();

        //Đăt trước
        public List<ReservationItemVm> Reservations { get; set; } = new();
        public int ReservationCount { get; set; }
    }
}
