using QuanLyKhoHangAkg.ViewModels;
namespace QuanLyKhoHangAkg.Services
{
    public interface IBaoCaoService
    {
        List<BaoCaoNhapKhoVM> LayDuLieuNhapKho(DateTime? tuNgay, DateTime? denNgay);
       // List<BaoCaoXuatKhoVM> LayDuLieuXuatKho(DateTime? tuNgay, DateTime? denNgay);
        List<BaoCaoTonKhoVM> LayDuLieuTonKho();
    }
}
