using Microsoft.EntityFrameworkCore;
using QuanLyKhoHangAkg.Data;
using QuanLyKhoHangAkg.Services;
using QuanLyKhoHangAkg.ViewModels;

public class BaoCaoService : IBaoCaoService
{
    private readonly QuanLyKhoHangDbContext _context;

    public BaoCaoService(QuanLyKhoHangDbContext context)
    {
        _context = context;
    }

    public List<BaoCaoNhapKhoVM> LayDuLieuNhapKho(DateTime? tuNgay, DateTime? denNgay)
    {
        var query = _context.NhapKhos.AsQueryable();

        if (tuNgay.HasValue)
            query = query.Where(x => x.NgayNhap >= tuNgay.Value);

        if (denNgay.HasValue)
            query = query.Where(x => x.NgayNhap <= denNgay.Value);

        var result = query
            .SelectMany(p => p.ChiTietNhapKhos, (p, ctnk) => new BaoCaoNhapKhoVM
            {
                NgayNhap = p.NgayNhap.Value,
                TenSanPham = ctnk.MaSanPhamNavigation.TenSanPham,  // Lấy thông tin sản phẩm từ ChiTietNhapKho
                SoLuong = ctnk.SoLuong,
                GiaNhap = ctnk.GiaNhap,
                TenNhaCungCap = p.MaNhaCungCapNavigation.TenNhaCungCap,
                TenNhanVien = p.MaNhanVienNavigation.TenNhanVien,            
            }).ToList();

        return result;
    }

    
    
    public List<BaoCaoTonKhoVM> LayDuLieuTonKho()
    {
        var data = (from sp in _context.SanPhams
                    join dm in _context.DanhMucs on sp.MaDanhMuc equals dm.MaDanhMuc
                    select new BaoCaoTonKhoVM
                    {
                        MaSanPham = sp.MaSanPham,
                        TenSanPham = sp.TenSanPham,
                        TenDanhMuc = sp.MaDanhMucNavigation.TenDanhMuc,
                        DonVi = sp.DonVi,
                        SoLuongTon = sp.SoLuongTon ??0
                    }).ToList();

        return data;
    }

}
