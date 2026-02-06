using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QuanLyKhoHangAkg.Models;

[Table("SanPham")]
public partial class SanPham
{
    [Key]
    public int MaSanPham { get; set; }

    [StringLength(255)]
    public string TenSanPham { get; set; } = null!;

    [StringLength(500)]
    public string? MoTa { get; set; }

    [StringLength(50)]
    public string DonVi { get; set; } = null!;

    public int MaDanhMuc { get; set; }

    public int MaNhaCungCap { get; set; }

    public int? SoLuongTon { get; set; }

    [StringLength(255)]
    public string? Hinh { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? GiaNhap { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? GiaBan { get; set; }

    [InverseProperty("MaSanPhamNavigation")]
    public virtual ICollection<ChiTietNhapKho> ChiTietNhapKhos { get; set; } = new List<ChiTietNhapKho>();

    [InverseProperty("MaSanPhamNavigation")]
    public virtual ICollection<ChiTietXuatKho> ChiTietXuatKhos { get; set; } = new List<ChiTietXuatKho>();

    [ForeignKey("MaDanhMuc")]
    [InverseProperty("SanPhams")]
    public virtual DanhMuc MaDanhMucNavigation { get; set; } = null!;

    [ForeignKey("MaNhaCungCap")]
    [InverseProperty("SanPhams")]
    public virtual NhaCungCap MaNhaCungCapNavigation { get; set; } = null!;
}
