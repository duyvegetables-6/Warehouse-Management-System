namespace QuanLyKhoHangAkg.ViewModels
{
    public class SanPhamVM
    {
        public int MaSanPham { get; set; }

        public string TenSanPham { get; set; }

        public string DanhMuc { get; set; }

        public int? SoLuongTon { get; set; }

        public string DonViTinh { get; set; }

        public string NhaCungCap { get; set; }
    }
    public class ThongKeSanPhamViewModel
    {
        public int TongSanPham { get; set; }
        public int TongSoLuongTon { get; set; }
        public decimal TongGiaTriTonKho { get; set; }
        public int SanPhamSapHet { get; set; }
    }
}
