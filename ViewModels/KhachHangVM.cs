using System;
using System.ComponentModel.DataAnnotations;

namespace QuanLyKhoHangAkg.ViewModels
{
    public class KhachHangVM
    {
        public int MaKhachHang { get; set; }

        [Required(ErrorMessage = "Tên khách hàng không được để trống")]
        [StringLength(255, ErrorMessage = "Tên khách hàng không được quá 255 ký tự")]
        public string TenKhachHang { get; set; } = null!;

        [StringLength(500, ErrorMessage = "Địa chỉ không được quá 500 ký tự")]
        public string? DiaChi { get; set; }

        [StringLength(20, ErrorMessage = "Số điện thoại không được quá 20 ký tự")]
        [RegularExpression(@"^\d+$", ErrorMessage = "Số điện thoại chỉ được chứa chữ số")]
        public string? SoDienThoai { get; set; }

        [StringLength(100, ErrorMessage = "Email không được quá 100 ký tự")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Loại khách hàng không được để trống")]
        [StringLength(50, ErrorMessage = "Loại khách hàng không được quá 50 ký tự")]
        public string LoaiKhachHang { get; set; } = "Cá nhân";

        [DataType(DataType.Date)]
        public DateTime? NgayTao { get; set; } = DateTime.Now;

        [StringLength(255, ErrorMessage = "Ghi chú không được quá 255 ký tự")]
        public string? GhiChu { get; set; }
    }
}
