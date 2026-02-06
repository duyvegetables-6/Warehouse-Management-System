using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace QuanLyKhoHangAkg.ViewModels
{
    public class DangKyVM
    {
        public int MaNhanVien { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập tài khoản.")]
        public string? TenTaiKhoan { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
        public string? TenNhanVien { get; set; }

        public string? ChucVu { get; set; } = "Nhân Viên";

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
        [RegularExpression(@"^(0[2-9]{1}[0-9]{8,9})$", ErrorMessage = "Số điện thoại không hợp lệ.")]
        public string? SoDienThoai { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập email.")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu.", AllowEmptyStrings = true)]
        public string? MatKhau { get; set; }

        [Compare("MatKhau", ErrorMessage = "Mật khẩu nhập lại không khớp.")]
        public string? MatKhauNhapLai { get; set; }

        public bool HieuLuc { get; set; }

        public string? HinhAnh { get; set; }
       
        public IFormFile? HinhAnhFile { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ.")]
        public string? DiaChi { get; set; }


        [DataType(DataType.DateTime)]
        public DateTime NgayTao { get; set; } = DateTime.Now;
    }

    public class ThongKeNhanVienVM
    {
        public int TongNhanVien { get; set; }
        public int NhanVienHoatDong { get; set; }
        public int NhanVienThemTrongThang { get; set; }

        // Dữ liệu biểu đồ pie (tỷ lệ theo chức vụ)
        public string NhanVienTheoChucVu { get; set; } = "";

        // Dữ liệu biểu đồ bar (số lượng nhân viên theo tháng)
        public string NhanVienTheoThang { get; set; } = "";
    }

}
