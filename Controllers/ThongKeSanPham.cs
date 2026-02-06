using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyKhoHangAkg.Data;
using QuanLyKhoHangAkg.ViewModels;

namespace QuanLyKhoHangAkg.Controllers
{
    [Authorize]
    public class ThongKeSanPhamController : Controller
    {
        private readonly QuanLyKhoHangDbContext db;
        public ThongKeSanPhamController(QuanLyKhoHangDbContext context)
        {
            db = context ?? throw new ArgumentNullException(nameof(context));
        }
        public ActionResult ThongKeSanPham()
        {
            var tongSanPham = db.SanPhams.Count();

            var tongSoLuongTon = db.SanPhams.Sum(s => (int?)s.SoLuongTon) ?? 0;

            var tongGiaTriTonKho = db.SanPhams.Sum(s => (decimal?)(s.SoLuongTon * s.GiaNhap)) ?? 0;

            var sanPhamSapHet = db.SanPhams.Count(s => s.SoLuongTon <= 5);

            var viewModel = new ThongKeSanPhamViewModel
            {
                TongSanPham = tongSanPham,
                TongSoLuongTon = tongSoLuongTon,
                TongGiaTriTonKho = tongGiaTriTonKho,
                SanPhamSapHet = sanPhamSapHet
            };

            return View(viewModel);
        }

        public JsonResult ThongKeSoLuongTonTheoDanhMuc()
        {
            var data = db.SanPhams
                .GroupBy(s => s.MaDanhMucNavigation.TenDanhMuc)
                .Select(g => new
                {
                    DanhMuc = g.Key,
                    TongSoLuongTon = g.Sum(x => x.SoLuongTon)
                })
                .ToList();

            return Json(data);
        }

        // API 2: Giá trị tồn kho theo nhà cung cấp
        public JsonResult ThongKeGiaTriTonTheoNhaCungCap()
        {
            var data = db.SanPhams
                .GroupBy(s => s.MaNhaCungCapNavigation.TenNhaCungCap)
                .Select(g => new
                {
                    NhaCungCap = g.Key,
                    TongGiaTriTon = g.Sum(x => x.SoLuongTon * (x.GiaNhap ?? 0)) // tránh null
                })
                .ToList();

            return Json(data);
        }
    }
}
