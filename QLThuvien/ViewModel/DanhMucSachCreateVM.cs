// Models/DanhMucSachCreateVm.cs
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace QLThuvien.Models
{
    public class DanhMucSachCreateVm
    {
        [Required] public int NhomSachId { get; set; }
        [Required, StringLength(20)] public string MaSach { get; set; } = "";
        [Required, StringLength(255)] public string TenSach { get; set; } = "";
        [Required, StringLength(255)] public string TacGia { get; set; } = "";
        [Range(0, double.MaxValue)] public decimal DonGia { get; set; }
        [Range(0, int.MaxValue)] public int Slton { get; set; }
        [Required, StringLength(50)] public string ViTriKe { get; set; } = "";

        // File upload từ form
        public IFormFile? AnhBiaFile { get; set; }

        // URL sẽ được set sau khi lưu file thành công (tuỳ chọn hiển thị lại)
        public string? AnhBiaUrl { get; set; }
        public string Mota { get; set; } = string.Empty;
    }
}
