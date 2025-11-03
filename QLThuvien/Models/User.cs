using System;
using System.Collections.Generic;

namespace QLThuvien.Models;

public partial class User
{
    public int Id { get; set; }

    public string Fullname { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Phone { get; set; }

    public string Password { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public int RoleId { get; set; }

    public virtual ICollection<DatPhong> DatPhongs { get; set; } = new HashSet<DatPhong>();

    public virtual ICollection<DatTruocSach> DatTruocSaches { get; set; } = new HashSet<DatTruocSach>();

    public virtual Role Role { get; set; } = null!;

    public virtual ICollection<The> Thes { get; set; } = new HashSet<The>();

    public virtual ICollection<ViPhamUser> ViPhamUsers { get; set; } = new HashSet<ViPhamUser>();
}
