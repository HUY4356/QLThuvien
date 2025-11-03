using System;

namespace QLThuvien.Models.ViewModels;

public class LoanViewModel
{
    public int Id { get; set; }
    public string MaVach { get; set; } = "";
    public string TenSach { get; set; } = "";
    public DateTime NgayMuon { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? NgayTra { get; set; }
    public int SoLanGiaHan { get; set; }
    public decimal TienPhat { get; set; }
    public string TrangThai { get; set; } = "";
}