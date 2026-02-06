namespace QuanLyKhoHangAkg.DTO
{
    public class NhapKhoDTO
    {
        public int TongSoLanNhapKho { get; set; }
        public int TongSoLuongNhap { get; set; }
    }
    public class GiaTriNhapKhoNCCDTO
    {
        public string TenNhaCungCap { get; set; } = string.Empty; 
        public decimal TongGiaTriNhap { get; set; } 
    }
}
