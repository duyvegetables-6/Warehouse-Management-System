namespace QuanLyKhoHangAkg.Services;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using QuanLyKhoHangAkg.Data;

public class ThongKeService : IThongKeService
{
    private readonly QuanLyKhoHangDbContext _context;

    public ThongKeService(QuanLyKhoHangDbContext context)
    {
        _context = context;
    }
    public async Task<int> GetTongSoLuongTonKhoAsync()
    {
        return await _context.SanPhams.SumAsync(sp => sp.SoLuongTon ?? 0);
    }
    public async Task<List<ThongKeDTO>> GetSoLuongTonTheoDanhMucAsync()
    {
        var result = await _context.SanPhams.GroupBy(sp => sp.MaDanhMuc)
            .Select(g => new ThongKeDTO
            {
                TenDanhMuc = _context.DanhMucs.Where(dm => dm.MaDanhMuc == g.Key).Select(dm => dm.TenDanhMuc).FirstOrDefault(),
                TongSoLuong = g.Sum(sp => sp.SoLuongTon ??0)
            })
            .ToListAsync();

        return result;
    }
    public async Task<List<ThongKeDTO>> GetSoLuongTonTheoNhaCungCapAsync()
    {
        var result = await _context.SanPhams
            .GroupBy(sp => sp.MaNhaCungCap)
            .Select(g => new ThongKeDTO
            {
                TenNhaCungCap = _context.NhaCungCaps.Where(ncc => ncc.MaNhaCungCap == g.Key).Select(ncc => ncc.TenNhaCungCap).FirstOrDefault(),
                TongSoLuong = g.Sum(sp => sp.SoLuongTon ?? 0)
            })
            .ToListAsync();

        return result;
    }

}

public class ThongKeDTO
{
    public string TenDanhMuc { get; set; }
    public int TongSoLuong { get; set; }
    public string TenNhaCungCap { get; set; }
}
