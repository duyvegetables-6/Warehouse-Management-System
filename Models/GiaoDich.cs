using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QuanLyKhoHangAkg.Models;

[Table("GiaoDich")]
public partial class GiaoDich
{
    [Key]
    public int MaGiaoDich { get; set; }

    public int? MaSanPham { get; set; }

    [StringLength(10)]
    public string LoaiGiaoDich { get; set; } = null!;

    public int SoLuong { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? NgayGiaoDich { get; set; }

    [ForeignKey("MaSanPham")]
    [InverseProperty("GiaoDiches")]
    public virtual SanPham? MaSanPhamNavigation { get; set; }
}
