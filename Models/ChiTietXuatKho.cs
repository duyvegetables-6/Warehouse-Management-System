using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QuanLyKhoHangAkg.Models;

[PrimaryKey("MaXuatKho", "MaSanPham")]
[Table("ChiTietXuatKho")]
public partial class ChiTietXuatKho
{
    [Key]
    public int MaXuatKho { get; set; }

    [Key]
    public int MaSanPham { get; set; }

    public int SoLuong { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal GiaBan { get; set; }

    [StringLength(255)]
    public string? GhiChu { get; set; }

    [ForeignKey("MaSanPham")]
    [InverseProperty("ChiTietXuatKhos")]
    public virtual SanPham MaSanPhamNavigation { get; set; } = null!;

    [ForeignKey("MaXuatKho")]
    [InverseProperty("ChiTietXuatKhos")]
    public virtual XuatKho MaXuatKhoNavigation { get; set; } = null!;
}
