using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QuanLyKhoHangAkg.Models;

[Table("HoatDongNhanVien")]
public partial class HoatDongNhanVien
{
    [Key]
    public int Id { get; set; }

    public int MaNhanVien { get; set; }

    [StringLength(100)]
    public string? HanhDong { get; set; }

    [StringLength(500)]
    public string? MoTa { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime ThoiGian { get; set; }

    [ForeignKey("MaNhanVien")]
    [InverseProperty("HoatDongNhanViens")]
    public virtual NhanVien MaNhanVienNavigation { get; set; } = null!;
}
