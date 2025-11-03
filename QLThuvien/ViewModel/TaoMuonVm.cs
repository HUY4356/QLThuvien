using System;

namespace QLThuvien.ViewModels
{
    public class TaoMuonVm
    {
        public int SachId { get; set; }
        public string TenSach { get; set; } = "";
        public string? TacGia { get; set; }
        public string? AnhBiaUrl { get; set; }
        public string? Nhom { get; set; }

        public DateTime NgayMuon { get; set; }
        public DateTime DueDate { get; set; }
    }
}
