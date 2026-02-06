using System.Diagnostics;
using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyKhoHangAkg.Data;
using QuanLyKhoHangAkg.Models;
using QuanLyKhoHangAkg.ViewModels;

namespace QuanLyKhoHangAkg.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly QuanLyKhoHangDbContext db;

        public HomeController(ILogger<HomeController> logger, QuanLyKhoHangDbContext _db)
        {
            _logger = logger;
            db = _db;
        }

        public IActionResult Index()
        {
            var culture = new CultureInfo("vi-VN");
            var tongSoLuongTonKho = db.SanPhams.Sum(sp => (int?)sp.SoLuongTon) ?? 0;

            // Tổng doanh thu xuất kho (tạm tính)
            var tongDoanhThu = db.ChiTietXuatKhos
                .Sum(x => (decimal?)(x.SoLuong * x.GiaBan)) ?? 0;

            // Số phiếu nhập
            var soPhieuNhap = db.NhapKhos.Count();

            // Số phiếu xuất
            var soPhieuXuat = db.XuatKhos.Count();

            // Số sản phẩm sắp hết hàng (SoLuongTon < 10)
            var sanPhamSapHet = db.SanPhams.Count(sp => sp.SoLuongTon < 10);

            // Tạo view model hoặc ViewBag để truyền dữ liệu
            ViewBag.TongSoLuongTonKho = tongSoLuongTonKho;
            ViewBag.TongDoanhThu = tongDoanhThu.ToString("c0", culture);
            ViewBag.SoPhieuNhap = soPhieuNhap;
            ViewBag.SoPhieuXuat = soPhieuXuat;
            ViewBag.SanPhamSapHet = sanPhamSapHet;

            return View();
        }

        [HttpGet]
        public JsonResult GetMonthlyRevenue()
        {
            var result = db.XuatKhos
                .Include(x => x.ChiTietXuatKhos)
                .AsEnumerable()
                .Where(x => x.NgayXuat != null)
                .GroupBy(x => x.NgayXuat.Value.ToString("MM/yyyy"))
                .Select(g => new
                {
                    MonthYear = g.Key,
                    Revenue = g.Sum(x => x.ChiTietXuatKhos.Sum(ct => ct.GiaBan * ct.SoLuong))
                })
                .OrderBy(x => x.MonthYear)
                .ToList();

            return Json(result);
        }

        [HttpGet]
        public JsonResult GetStockByCategory()
        {
            var result = db.SanPhams
                .Include(sp => sp.MaDanhMucNavigation)
                .GroupBy(sp => sp.MaDanhMucNavigation != null ? sp.MaDanhMucNavigation.TenDanhMuc : "Chưa phân loại")
                .Select(g => new
                {
                    Category = g.Key,
                    Stock = g.Sum(sp => sp.SoLuongTon)
                })
                .ToList();

            return Json(result);
        }



        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        [Route("AccessDenied")]
        public IActionResult AccessDenied()
        {
            return View("AccessDenied");
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetLowStockNotifications()
        {
            var lowStockProducts = db.SanPhams
                .Where(sp => sp.SoLuongTon <= 5)
                .Select(sp => new
                {
                    sp.TenSanPham,
                    SoLuong = sp.SoLuongTon,
                    Ngay = DateTime.Now.ToString("dd/MM/yyyy")
                }).ToList();

            return Json(lowStockProducts);
        }
    }

}
