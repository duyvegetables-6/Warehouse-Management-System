using Microsoft.AspNetCore.Mvc;
using QuanLyKhoHangAkg.Data;
using QuanLyKhoHangAkg.ViewModels;

namespace QuanLyKhoHangAkg.Controllers
{
    public class ThongKeNhapKhoController : Controller
    {
        private readonly QuanLyKhoHangDbContext _context;

        public ThongKeNhapKhoController(QuanLyKhoHangDbContext context)
        {
            _context = context;
        }

        public IActionResult ThongKeNhapKho(int? thang, int? nam)
        {
            int selectedThang = thang ?? DateTime.Now.Month;
            int selectedNam = nam ?? DateTime.Now.Year;

            ViewBag.Thang = selectedThang;
            ViewBag.Nam = selectedNam;

            var model = new ThongKeNhapKhoVM();

            // Lấy danh sách phiếu nhập trong tháng/năm được chọn
            var nhapKhos = _context.NhapKhos
            .Where(nk => nk.NgayNhap.HasValue &&
                 nk.NgayNhap.Value.Month == selectedThang &&
                 nk.NgayNhap.Value.Year == selectedNam)
             .ToList();
            ;

            var maPhieuNhap = nhapKhos.Select(nk => nk.MaNhapKho).ToList();

            // Lấy chi tiết nhập kho thuộc các phiếu trên
            var chiTietNhap = _context.ChiTietNhapKhos
                .Where(ct => maPhieuNhap.Contains(ct.MaNhapKho))
                .ToList();

            // Tổng số phiếu nhập
            model.TongPhieuNhap = nhapKhos.Count;

            // Tổng số lượng sản phẩm nhập
            model.TongSoLuongSanPham = chiTietNhap.Sum(ct => ct.SoLuong);

            // Tổng tiền nhập kho
            model.TongTienNhap = chiTietNhap.Sum(ct => ct.SoLuong * ct.GiaNhap);

            // Nhân viên nhập nhiều nhất trong tháng
            var topNhanVien = nhapKhos
                .GroupBy(nk => nk.MaNhanVien)
                .Select(g => new
                {
                    MaNhanVien = g.Key,
                    SoLanNhap = g.Count()
                })
                .OrderByDescending(x => x.SoLanNhap)
                .FirstOrDefault();

            if (topNhanVien != null)
            {
                var tenNhanVien = _context.NhanViens
                    .Where(nv => nv.MaNhanVien == topNhanVien.MaNhanVien)
                    .Select(nv => nv.TenNhanVien)
                    .FirstOrDefault();

                model.NhanVienNhapNhieuNhat = $"{tenNhanVien} ({topNhanVien.SoLanNhap} phiếu)";
            }
            else
            {
                model.NhanVienNhapNhieuNhat = "Chưa có dữ liệu";
            }
            var labels = new List<string>();
            var data = new List<int>();

            for (int i = 1; i <= 12; i++)
            {
                labels.Add($"Tháng {i}");
                var soLuong = _context.NhapKhos
                    .Where(x => x.NgayNhap.Value.Month == i)
                    .SelectMany(x => x.ChiTietNhapKhos)
                    .Sum(ct => (int?)ct.SoLuong) ?? 0;

                data.Add(soLuong);
            }

            ViewBag.ThangLabels = labels;
            ViewBag.SoLuongNhapTheoThang = data;
            //Biểu đồ
            var nhaCungCapLabels = _context.NhaCungCaps.Select(ncc => ncc.TenNhaCungCap).ToList();
            var soluongNhapTheoNhaCungCap = _context.NhapKhos
                .GroupBy(nk => nk.MaNhaCungCap)
                .Select(g => g.Sum(nk => nk.ChiTietNhapKhos.Sum(ct => (int?)ct.SoLuong) ?? 0))
                .ToList();

            ViewBag.NhaCungCapLabels = nhaCungCapLabels;
            ViewBag.SoluongNhapTheoNhaCungCap = soluongNhapTheoNhaCungCap;

            return View(model);
        }
    }

}
