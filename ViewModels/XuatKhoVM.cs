using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuanLyKhoHangAkg.Models;

namespace QuanLyKhoHangAkg.ViewModels
{
    public class XuatKhoVM
    {
        public int MaXuatKho { get; set; }

        public DateTime NgayXuat { get; set; } = DateTime.Now;

        
        public int MaKhachHang { get; set; }
      
        public string? TenKhachHang { get; set; }

       
        public int MaNhanVien { get; set; }

        public string? TenNhanVien { get; set; }


        public List<ChiTietXuatKhoVM> ChiTietXuatKho { get; set; } = new List<ChiTietXuatKhoVM>();

        public decimal TongTienXuat => ChiTietXuatKho.Sum(x => x.SoLuong * x.GiaBan);
    }

    public class ChiTietXuatKhoVM
    {
        public int MaXuatKho { get; set; }

        public int MaNhanVien { get; set; }
        public int MaSanPham { get; set; }
        public string? TenSanPham { get; set; }

        public int SoLuong { get; set; }

        public decimal GiaBan { get; set; }

        public string? GhiChu { get; set; }

        // Dùng cho hiển thị, không cần Required
        public List<SelectListItem> SanPhams { get; set; } = new List<SelectListItem>();
    }

    public class ThongKeXuatKhoVM
    {
        public int TongPhieuXuat { get; set; }
        public int TongSoLuongSanPham { get; set; }
        public decimal TongTienXuat { get; set; }
        public string NhanVienXuatNhieuNhat { get; set; } = "";
    }

    public class LocBaoCaoXuatKhoVM
    {
        [DataType(DataType.Date)]
        public DateTime? TuNgay { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DenNgay { get; set; }

        public List<XuatKhoVM> KetQua { get; set; }
    }
}
