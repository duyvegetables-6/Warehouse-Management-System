using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QuanLyKhoHangAkg.Models;

[Table("XuatKho")]
public partial class XuatKho
{
    [Key]
    public int MaXuatKho { get; set; }

    public DateTime? NgayXuat { get; set; }

    public int MaKhachHang { get; set; }

    public int MaNhanVien { get; set; }

    [InverseProperty("MaXuatKhoNavigation")]
    public virtual ICollection<ChiTietXuatKho> ChiTietXuatKhos { get; set; } = new List<ChiTietXuatKho>();

    [ForeignKey("MaKhachHang")]
    [InverseProperty("XuatKhos")]
    public virtual KhachHang MaKhachHangNavigation { get; set; } = null!;

    [ForeignKey("MaNhanVien")]
    [InverseProperty("XuatKhos")]
    public virtual NhanVien MaNhanVienNavigation { get; set; } = null!;
}
