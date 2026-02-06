using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using QuanLyKhoHangAkg.Data;
using QuanLyKhoHangAkg.ViewModels;
using System.Text.Json;


public class ThongKeNhanVienController : Controller
{
    private readonly QuanLyKhoHangDbContext _context;

    public ThongKeNhanVienController(QuanLyKhoHangDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> ThongKeNhanVien()
    {
        var tongNhanVien = await _context.NhanViens.CountAsync();

        var nhanVienHoatDong = await _context.NhanViens.CountAsync(nv => nv.HieuLuc);

        var nhanVienThemTrongThang = await _context.NhanViens
            .CountAsync(nv => nv.NgayTao.HasValue &&
                              nv.NgayTao.Value.Month == DateTime.Now.Month &&
                              nv.NgayTao.Value.Year == DateTime.Now.Year);

        // Tỷ lệ nhân viên theo chức vụ (pie chart)
        var nhanVienTheoChucVu = await _context.NhanViens
            .GroupBy(nv => nv.ChucVu ?? "Không rõ")
            .Select(g => new
            {
                ChucVu = g.Key,
                SoLuong = g.Count()
            })
            .ToListAsync();

        var jsonChucVu = JsonSerializer.Serialize(nhanVienTheoChucVu);

        // Số lượng nhân viên được thêm theo từng tháng trong năm hiện tại (bar chart)
        var nhanVienTheoThang = await _context.NhanViens
            .Where(nv => nv.NgayTao.HasValue && nv.NgayTao.Value.Year == DateTime.Now.Year)
            .GroupBy(nv => nv.NgayTao.Value.Month)
            .Select(g => new
            {
                Thang = g.Key,
                SoLuong = g.Count()
            })
            .ToListAsync();

        var jsonTheoThang = JsonSerializer.Serialize(nhanVienTheoThang);

        var viewModel = new ThongKeNhanVienVM
        {
            TongNhanVien = tongNhanVien,
            NhanVienHoatDong = nhanVienHoatDong,
            NhanVienThemTrongThang = nhanVienThemTrongThang,
            NhanVienTheoChucVu = jsonChucVu, // Pie chart
            NhanVienTheoThang = jsonTheoThang // Bar chart (Bạn thêm property này vào ViewModel)
        };

        return View(viewModel);
    }

}
