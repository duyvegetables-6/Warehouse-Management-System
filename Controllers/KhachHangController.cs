using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyKhoHangAkg.Data;
using QuanLyKhoHangAkg.Models;
using QuanLyKhoHangAkg.ViewModels;

namespace QuanLyKhoHangAkg.Controllers
{
    [Authorize]
    public class KhachHangController : Controller
    {
        private readonly QuanLyKhoHangDbContext db;
        public KhachHangController(QuanLyKhoHangDbContext context)
        {
            db = context ?? throw new ArgumentNullException(nameof(context));
        }
        public IActionResult Index()
        {
            var khachHangs = db.KhachHangs.Select(kh => new KhachHangVM
            {
                MaKhachHang = kh.MaKhachHang,
                TenKhachHang = kh.TenKhachHang,
                DiaChi = kh.DiaChi,
                SoDienThoai = kh.SoDienThoai,
                Email = kh.Email,
                LoaiKhachHang = kh.LoaiKhachHang,
                NgayTao = kh.NgayTao,
                GhiChu = kh.GhiChu
            }).ToList();

            return View(khachHangs);
        }
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(KhachHangVM model)
        {
            if (ModelState.IsValid)
            {
                var khachHang = new KhachHang
                {
                    TenKhachHang = model.TenKhachHang,
                    DiaChi = model.DiaChi,
                    SoDienThoai = model.SoDienThoai,
                    Email = model.Email,
                    LoaiKhachHang = model.LoaiKhachHang,
                    NgayTao = model.NgayTao ?? DateTime.Now,
                    GhiChu = model.GhiChu
                };

                var userName = User.Identity.Name;
                var nhanVien = db.NhanViens.FirstOrDefault(nv => nv.TenNhanVien == userName);

                if (nhanVien != null)
                {
                    db.HoatDongNhanViens.Add(new HoatDongNhanVien
                    {
                        MaNhanVien = nhanVien.MaNhanVien,
                        HanhDong = "Thêm",
                        MoTa = $"Thêm khách hàng mới: \"{model.TenKhachHang}\"",
                        ThoiGian = DateTime.Now
                    });
                }

                db.KhachHangs.Add(khachHang);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(model);
        }

        public IActionResult Edit(int id)
        {
            var khachHang = db.KhachHangs.Find(id);
            if (khachHang == null)
            {
                return NotFound();
            }

            var model = new KhachHangVM
            {
                MaKhachHang = khachHang.MaKhachHang,
                TenKhachHang = khachHang.TenKhachHang,
                DiaChi = khachHang.DiaChi,
                SoDienThoai = khachHang.SoDienThoai,
                Email = khachHang.Email,
                LoaiKhachHang = khachHang.LoaiKhachHang,
                NgayTao = khachHang.NgayTao,
                GhiChu = khachHang.GhiChu
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, KhachHangVM model)
        {
            if (id != model.MaKhachHang)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                var khachHang = db.KhachHangs.Find(id);
                if (khachHang == null)
                {
                    return NotFound();
                }

                khachHang.TenKhachHang = model.TenKhachHang;
                khachHang.DiaChi = model.DiaChi;
                khachHang.SoDienThoai = model.SoDienThoai;
                khachHang.Email = model.Email;
                khachHang.LoaiKhachHang = model.LoaiKhachHang;
                khachHang.NgayTao = model.NgayTao;
                khachHang.GhiChu = model.GhiChu;
                var userName = User.Identity.Name;
                var nhanVien = db.NhanViens.FirstOrDefault(nv => nv.TenNhanVien == userName);

                if (nhanVien != null)
                {
                    db.HoatDongNhanViens.Add(new HoatDongNhanVien
                    {
                        MaNhanVien = nhanVien.MaNhanVien,
                        HanhDong = "Chỉnh sửa",
                        MoTa = $"Chỉnh sửa thông tin khách hàng: \"{model.TenKhachHang}\"",
                        ThoiGian = DateTime.Now
                    });
                }

                    db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(model);
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var khachHang = db.KhachHangs.Find(id);
            if (khachHang == null)
            {
                return NotFound();
            }

            var model = new KhachHangVM
            {
                MaKhachHang = khachHang.MaKhachHang,
                TenKhachHang = khachHang.TenKhachHang,
                DiaChi = khachHang.DiaChi,
                SoDienThoai = khachHang.SoDienThoai,
                Email = khachHang.Email,
                LoaiKhachHang = khachHang.LoaiKhachHang,
                NgayTao = khachHang.NgayTao,
                GhiChu = khachHang.GhiChu
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var khachHang = db.KhachHangs.Find(id);
            if (khachHang == null)
            {
                return Json(new { success = false, message = "Khách hàng không tồn tại" });
            }

            db.KhachHangs.Remove(khachHang);
            db.SaveChanges();

            return Json(new { success = true });
        }

    }
}

