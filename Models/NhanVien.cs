using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QuanLyKhoHangAkg.Models;

[Table("NhanVien")]
public partial class NhanVien
{
    [Key]
    public int MaNhanVien { get; set; }

    [StringLength(255)]
    public string? Tentaikhoan { get; set; }

    [StringLength(255)]
    public string TenNhanVien { get; set; } = null!;

    [StringLength(100)]
    public string? ChucVu { get; set; }

    [StringLength(20)]
    public string? SoDienThoai { get; set; }

    [StringLength(100)]
    public string? Email { get; set; }

    [StringLength(255)]
    public string MatKhau { get; set; } = null!;

    [StringLength(255)]
    public string? MatKhauMaHoa { get; set; }

    public bool HieuLuc { get; set; }

    [StringLength(255)]
    public string? Hinh { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? NgayTao { get; set; }

    [StringLength(255)]
    public string? DiaChi { get; set; }

    [InverseProperty("MaNhanVienNavigation")]
    public virtual ICollection<HoatDongNhanVien> HoatDongNhanViens { get; set; } = new List<HoatDongNhanVien>();

    [InverseProperty("MaNhanVienNavigation")]
    public virtual ICollection<NhapKho> NhapKhos { get; set; } = new List<NhapKho>();

    [InverseProperty("MaNhanVienNavigation")]
    public virtual ICollection<XuatKho> XuatKhos { get; set; } = new List<XuatKho>();
}
