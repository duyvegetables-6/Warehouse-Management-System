using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QuanLyKhoHangAkg.Models;

[Table("NhaCungCap")]
public partial class NhaCungCap
{
    [Key]
    public int MaNhaCungCap { get; set; }

    [StringLength(255)]
    public string TenNhaCungCap { get; set; } = null!;

    [StringLength(255)]
    public string DiaChi { get; set; } = null!;

    [StringLength(20)]
    public string SoDienThoai { get; set; } = null!;

    [StringLength(100)]
    public string Email { get; set; } = null!;

    [InverseProperty("MaNhaCungCapNavigation")]
    public virtual ICollection<NhapKho> NhapKhos { get; set; } = new List<NhapKho>();

    [InverseProperty("MaNhaCungCapNavigation")]
    public virtual ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();
}
