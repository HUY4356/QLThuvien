namespace QLThuvien.ViewModels
{
    public class SachDetailVm
    {
        public int Id { get; set; }
        public string MaSach { get; set; } = default!;
        public string TenSach { get; set; } = default!;
        public string TacGia { get; set; } = default!;
        public decimal DonGia { get; set; }
        public int Slton { get; set; }
        public string ViTriKe { get; set; } = default!;
        public string? Mota { get; set; }
        public string? AnhBiaUrl { get; set; }
        public string? Nhom { get; set; }

        // Thông tin bổ sung (tuỳ chọn)
        public int SoBanSaoCon { get; set; }   // bản thể còn available
    }
}
