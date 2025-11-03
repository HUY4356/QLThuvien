using System;
using System.Collections.Generic;

namespace QLThuvien.ViewModels
{
    // ViewModel để hiển thị danh sách vi phạm cho Admin/Thủ thư
    public class ViPhamViewModel
    {
        public List<ViPhamDetail> DanhSachViPham { get; set; } = new List<ViPhamDetail>();
        public string? SearchTerm { get; set; } // Để tìm kiếm theo tên hoặc email

        // SỬA: Bỏ PhaSach, chỉ giữ lại 2 loại phạt được hỗ trợ
        public decimal PhaNoShow { get; set; } = 5000;
        public decimal PhaTreHanMotNgay { get; set; } = 2000;
    }

    // Lớp phụ để chứa thông tin chi tiết cho mỗi vi phạm
    public class ViPhamDetail
    {
        public int ViPhamId { get; set; }
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public string? UserEmail { get; set; }
        public string? UserRole { get; set; }
        public int SoLanNoShow { get; set; }
        public int SoLanTreHan { get; set; }
        public DateTime? CapNhatCuoi { get; set; }

        // Tính toán tổng tiền phạt (chỉ logic hiển thị)
        public decimal TinhTongPhat(ViPhamViewModel vm)
        {
            decimal tongPhat = 0;
            // Phạt NoShow
            tongPhat += SoLanNoShow * vm.PhaNoShow;

            // Lưu ý: SoLanTreHan (số lần vi phạm) khác với SỐ NGÀY trễ.
            // Bảng MuonTra có cột TienPhat, nhưng logic tính toán phức tạp.
            // Tạm thời, chúng ta chỉ tính phạt No Show một cách chính xác.
            // Nếu muốn tính phạt trễ hạn, chúng ta cần dùng SoLanTreHan * (số ngày trễ trung bình) * 2000
            //
            // Ví dụ, tạm tính mỗi lần trễ là 1 ngày:
            // tongPhat += SoLanTreHan * vm.PhaTreHanMotNgay;

            return tongPhat;
        }
    }
}

