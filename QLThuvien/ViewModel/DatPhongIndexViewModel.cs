using QLThuvien.Models;
using System.Collections.Generic;

namespace QLThuvien.ViewModels
{
    public class DatPhongIndexViewModel
    {
        // Form đặt phòng mới
        public DatPhong NewBooking { get; set; } = new DatPhong();

        // Danh sách các lịch đặt phòng
        public List<DatPhong> Bookings { get; set; } = new List<DatPhong>();
    }
}
