using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyKhoHangAkg.Data;
using QuanLyKhoHangAkg.ViewModels;

namespace QuanLyKhoHangAkg.Controllers
{
    public class ThongKeXuatKhoController : Controller
    {
        private readonly QuanLyKhoHangDbContext _context;

        public ThongKeXuatKhoController(QuanLyKhoHangDbContext context)
        {
            _context = context;
        }
        public IActionResult ThongKeXuatKho(int? thang, int? nam)
        {
            int selectedThang = thang ?? DateTime.Now.Month;
            int selectedNam = nam ?? DateTime.Now.Year;

            ViewBag.Thang = selectedThang;
            ViewBag.Nam = selectedNam;

            var model = new ThongKeXuatKhoVM();

            // Lấy danh sách phiếu xuất trong tháng/năm được chọn
            var xuatKhos = _context.XuatKhos
                .Where(xk => xk.NgayXuat.HasValue &&
                             xk.NgayXuat.Value.Month == selectedThang &&
                             xk.NgayXuat.Value.Year == selectedNam)
                .ToList();

            var maPhieuXuat = xuatKhos.Select(xk => xk.MaXuatKho).ToList();

            // Lấy chi tiết xuất kho thuộc các phiếu trên
            var chiTietXuat = _context.ChiTietXuatKhos
                .Where(ct => maPhieuXuat.Contains(ct.MaXuatKho))
                .ToList();

            // Tổng số phiếu xuất
            model.TongPhieuXuat = xuatKhos.Count;

            // Tổng số lượng sản phẩm xuất
            model.TongSoLuongSanPham = chiTietXuat.Sum(ct => ct.SoLuong);

            // Tổng tiền xuất kho
            model.TongTienXuat = chiTietXuat.Sum(ct => ct.SoLuong * ct.GiaBan);

            // Nhân viên xuất nhiều nhất trong tháng
            var topNhanVien = xuatKhos
                .GroupBy(xk => xk.MaNhanVien)
                .Select(g => new
                {
                    MaNhanVien = g.Key,
                    SoLanXuat = g.Count()
                })
                .OrderByDescending(x => x.SoLanXuat)
                .FirstOrDefault();

            if (topNhanVien != null)
            {
                var tenNhanVien = _context.NhanViens
                    .Where(nv => nv.MaNhanVien == topNhanVien.MaNhanVien)
                    .Select(nv => nv.TenNhanVien)
                    .FirstOrDefault();

                model.NhanVienXuatNhieuNhat = $"{tenNhanVien} ({topNhanVien.SoLanXuat} phiếu)";
            }
            else
            {
                model.NhanVienXuatNhieuNhat = "Chưa có dữ liệu";
            }

            // Dữ liệu biểu đồ theo tháng
            var labels = new List<string>();
            var data = new List<int>();

            for (int i = 1; i <= 12; i++)
            {
                labels.Add($"Tháng {i}");
                var soLuong = _context.XuatKhos
                    .Where(x => x.NgayXuat.Value.Month == i)
                    .SelectMany(x => x.ChiTietXuatKhos)
                    .Sum(ct => (int?)ct.SoLuong) ?? 0;

                data.Add(soLuong);
            }

            ViewBag.ThangLabels = labels;
            ViewBag.SoLuongXuatTheoThang = data;

            // Dữ liệu biểu đồ theo khách hàng
            var khachHangLabels = _context.KhachHangs.Select(kh => kh.TenKhachHang).ToList();
            var soluongXuatTheoKhachHang = _context.XuatKhos
                .GroupBy(xk => xk.MaKhachHang)
                .Select(g => g.Sum(xk => xk.ChiTietXuatKhos.Sum(ct => (int?)ct.SoLuong) ?? 0))
                .ToList();

            ViewBag.KhachHangLabels = khachHangLabels;
            ViewBag.SoluongXuatTheoKhachHang = soluongXuatTheoKhachHang;

            return View(model);
        }

    }
}
