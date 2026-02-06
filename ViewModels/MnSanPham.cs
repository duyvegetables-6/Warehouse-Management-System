using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace QuanLyKhoHangAkg.ViewModels
{
    public class MnSanPham
    {
        public int MaSanPham { get; set; }

        public string TenSanPham { get; set; } = null!;

      
        public string? MoTa { get; set; }

       
        public decimal Gia { get; set; }

        public string DonVi { get; set; } = null!;

        public int MaDanhMuc { get; set; }
        public int MaNhaCungCap { get; set; }      
        public int? SoLuongTon { get; set; }      
        public string? Hinh { get; set; }


    }
}
