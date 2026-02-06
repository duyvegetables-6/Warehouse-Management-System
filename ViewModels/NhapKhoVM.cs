using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuanLyKhoHangAkg.Models;

namespace QuanLyKhoHangAkg.ViewModels
{
    public class NhapKhoVM
    {
        public int MaNhapKho { get; set; }

        [Required]
        public int MaNhaCungCap { get; set; }

        [Required]
        public int MaNhanVien { get; set; }

        public DateTime NgayNhap { get; set; } = DateTime.Now;

        public string? TenNhaCungCap { get; set; } // Thêm thuộc tính này
       
        public string? TenNhanVien { get; set; }
        // Danh sách chi tiết nhập kho
        public List<ChiTietNhapKhoVM> ChiTietNhapKho { get; set; } = new List<ChiTietNhapKhoVM>();
        public decimal TongTienNhap => ChiTietNhapKho.Sum(x => x.SoLuong * x.GiaNhap);
    }

    public class ChiTietNhapKhoVM
    {
      
            public int MaNhapKho { get; set; }

            [Required]
            public int MaSanPham { get; set; }
            public string? TenSanPham { get; set; }

            [Required]
            [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
            public int SoLuong { get; set; }

            [Required]
            [Range(0.01, double.MaxValue, ErrorMessage = "Giá nhập phải lớn hơn 0")]
            public decimal GiaNhap { get; set; }

            public string? GhiChu { get; set; }
            public int MaNhanVien { get; set; }
            public List<SelectListItem> SanPhams { get; set; } = new();
  

    }
    public class ThongKeNhapKhoVM
    {
        public int TongPhieuNhap { get; set; }
        public int TongSoLuongSanPham { get; set; }
        public decimal TongTienNhap { get; set; }
        public string NhanVienNhapNhieuNhat { get; set; } = "";


    }
    public class LocBaoCaoNhapKhoVM
    {
        [DataType(DataType.Date)]
        public DateTime? TuNgay { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DenNgay { get; set; }

        public List<NhapKhoVM> KetQua { get; set; }
    }

}
