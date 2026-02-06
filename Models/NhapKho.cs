using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QuanLyKhoHangAkg.Models;

[Table("NhapKho")]
public partial class NhapKho
{
    [Key]
    public int MaNhapKho { get; set; }

    public DateTime? NgayNhap { get; set; }

    public int MaNhaCungCap { get; set; }

    public int MaNhanVien { get; set; }

    [InverseProperty("MaNhapKhoNavigation")]
    public virtual ICollection<ChiTietNhapKho> ChiTietNhapKhos { get; set; } = new List<ChiTietNhapKho>();

    [ForeignKey("MaNhaCungCap")]
    [InverseProperty("NhapKhos")]
    public virtual NhaCungCap MaNhaCungCapNavigation { get; set; } = null!;

    [ForeignKey("MaNhanVien")]
    [InverseProperty("NhapKhos")]
    public virtual NhanVien MaNhanVienNavigation { get; set; } = null!;
}
