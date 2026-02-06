using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QuanLyKhoHangAkg.Models;

[Table("KhachHang")]
public partial class KhachHang
{
    [Key]
    public int MaKhachHang { get; set; }

    [StringLength(255)]
    public string TenKhachHang { get; set; } = null!;

    [StringLength(500)]
    public string? DiaChi { get; set; }

    [StringLength(20)]
    public string? SoDienThoai { get; set; }

    [StringLength(100)]
    public string? Email { get; set; }

    [StringLength(50)]
    public string LoaiKhachHang { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? NgayTao { get; set; }

    [StringLength(255)]
    public string? GhiChu { get; set; }

    [InverseProperty("MaKhachHangNavigation")]
    public virtual ICollection<XuatKho> XuatKhos { get; set; } = new List<XuatKho>();
}
