using QLThuvien.Models;
// using QLThuvien.Models.Dto; // <-- ĐÃ XÓA BỎ DTO
using System.Collections.Generic;

namespace QLThuvien.ViewModels
{
    public class PhongDatPhongViewModel
    {
        public List<Phong> DanhSachPhong { get; set; } = new();

        // SỬA: Dùng model 'DatPhong' đầy đủ để có thông tin DateTime chính xác
        public Dictionary<int, List<DatPhong>> LichDatPhong { get; set; } = new();
    }
}

