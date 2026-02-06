namespace QuanLyKhoHangAkg.Services
{
    public interface IThongKeService
    {
        Task<int> GetTongSoLuongTonKhoAsync();
        Task<List<ThongKeDTO>> GetSoLuongTonTheoDanhMucAsync();
        Task<List<ThongKeDTO>> GetSoLuongTonTheoNhaCungCapAsync();
    }
}
