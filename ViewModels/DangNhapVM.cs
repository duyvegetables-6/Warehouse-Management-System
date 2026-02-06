using System.ComponentModel.DataAnnotations;
namespace QuanLyKhoHangAkg.ViewModels
{
    public class DangNhapVM
    {
        [Required(ErrorMessage = "Vui lòng nhập tài khoản")]
        public string TenTaiKhoan { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        public string Matkhau { get; set; }
    }
}
