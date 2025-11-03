using System;
using System.Collections.Generic;

namespace QLThuvien.Models
{
    public partial class Phong
    {
        public int Id { get; set; }
        public string TenPhong { get; set; } = null!;
        public decimal DienTich { get; set; }
        public int SucChua { get; set; }

        // ===== THÊM MỚI: khớp với chỗ code đang dùng =====
        public RoomType LoaiPhong { get; set; } = RoomType.Nhom;
        public RoomStatus TrangThai { get; set; } = RoomStatus.Trong;
        public DateTime? CreatedAt { get; set; }
        // ==================================================

        public virtual ICollection<DatPhong> DatPhongs { get; set; } = new List<DatPhong>();
    }
}
