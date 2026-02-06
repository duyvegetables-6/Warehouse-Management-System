using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QuanLyKhoHangAkg.Models;

[PrimaryKey("MaNhapKho", "MaSanPham")]
[Table("ChiTietNhapKho")]
public partial class ChiTietNhapKho
{
    [Key]
    public int MaNhapKho { get; set; }

    [Key]
    public int MaSanPham { get; set; }

    public int SoLuong { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal GiaNhap { get; set; }

    [StringLength(255)]
    public string? GhiChu { get; set; }

    [ForeignKey("MaNhapKho")]
    [InverseProperty("ChiTietNhapKhos")]
    public virtual NhapKho MaNhapKhoNavigation { get; set; } = null!;

    [ForeignKey("MaSanPham")]
    [InverseProperty("ChiTietNhapKhos")]
    public virtual SanPham MaSanPhamNavigation { get; set; } = null!;
}
