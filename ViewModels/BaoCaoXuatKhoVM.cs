

namespace QuanLyKhoHangAkg.ViewModels
{
    public class BaoCaoXuatKhoVM
    {
        public DateTime NgayXuat { get; set; }
        public string TenSanPham { get; set; }
        public int SoLuong { get; set; }
        public decimal GiaBan { get; set; }
        public decimal TongTien => SoLuong * GiaBan;
        public string TenKhachHang { get; set; }
        public string TenNhanVien { get; set; }
        public string GhiChu { get; set; }
    }
}
