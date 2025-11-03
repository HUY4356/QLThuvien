using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QLThuvien.Models;

public partial class DanhMucSach
{
    public int Id { get; set; }
    [Display(Name = "Nhóm sách")]
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn nhóm.")]
    public int NhomSachId { get; set; }
    public NhomSach? NhomSach { get; set; }
    public string MaSach { get; set; } = null!;
    public string TenSach { get; set; } = null!;

    public string TacGia { get; set; } = null!;

    public decimal DonGia { get; set; }

    public int Slton { get; set; }

    public string ViTriKe { get; set; } = null!;
    public string? AnhBiaUrl { get; set; }
    public string? Mota { get; set; }

    public virtual ICollection<BanTheSach> BanTheSaches { get; set; } = new List<BanTheSach>();

    public virtual ICollection<BaoCaoVongQuaySach> BaoCaoVongQuaySaches { get; set; } = new List<BaoCaoVongQuaySach>();

    public virtual ICollection<BoSungTaiLieu> BoSungTaiLieus { get; set; } = new List<BoSungTaiLieu>();

    public virtual ICollection<DatTruocSach> DatTruocSaches { get; set; } = new List<DatTruocSach>();

    //public virtual NhomSach NhomSach { get; set; } = null!;
}
