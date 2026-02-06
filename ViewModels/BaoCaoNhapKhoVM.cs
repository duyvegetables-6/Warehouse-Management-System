namespace QuanLyKhoHangAkg.ViewModels
{
    public class BaoCaoNhapKhoVM
    {
        public DateTime NgayNhap { get; set; }
        public string TenSanPham { get; set; }
        public int SoLuong { get; set; }
        public decimal GiaNhap { get; set; }
        public decimal TongTienNhap => SoLuong * GiaNhap;
        public string TenNhaCungCap { get; set; }
        public string TenNhanVien { get; set; }
        public string GhiChu { get; set; }
    }
}
