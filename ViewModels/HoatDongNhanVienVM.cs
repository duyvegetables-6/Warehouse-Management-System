using QuanLyKhoHangAkg.Models;

namespace QuanLyKhoHangAkg.ViewModels
{
    public class HoatDongNhanVienVM
    {
        public int Id { get; set; }
        public string TenNhanVien { get; set; }
        public string HanhDong { get; set; }  
        public string MoTa { get; set; }      
        public DateTime ThoiGian { get; set; }

       
        public NhanVien NhanVien { get; set; }
    }

}
