using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyKhoHangAkg.Data;
using QuanLyKhoHangAkg.Models;

namespace QuanLyKhoHangAkg.Controllers
{
    [Authorize]
    public class DanhMucsController : Controller
    {
        private readonly QuanLyKhoHangDbContext _context;

        public DanhMucsController(QuanLyKhoHangDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.DanhMucs.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var danhMuc = await _context.DanhMucs.FirstOrDefaultAsync(m => m.MaDanhMuc == id);
            if (danhMuc == null) return NotFound();

            return View(danhMuc);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaDanhMuc,TenDanhMuc")] DanhMuc danhMuc)
        {
            if (ModelState.IsValid)
            {
                _context.Add(danhMuc);
                await _context.SaveChangesAsync();

                // Ghi nhật ký thêm danh mục
                await GhiNhatKy("Thêm", $"Thêm danh mục mới: \"{danhMuc.TenDanhMuc}\"");

                return RedirectToAction(nameof(Index));
            }
            return View(danhMuc);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var danhMuc = await _context.DanhMucs.FindAsync(id);
            if (danhMuc == null) return NotFound();

            return View(danhMuc);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaDanhMuc,TenDanhMuc")] DanhMuc danhMuc)
        {
            if (id != danhMuc.MaDanhMuc) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(danhMuc);
                    await _context.SaveChangesAsync();

                    // Ghi nhật ký chỉnh sửa danh mục
                    await GhiNhatKy("Chỉnh sửa", $"Chỉnh sửa danh mục: \"{danhMuc.TenDanhMuc}\"");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DanhMucExists(danhMuc.MaDanhMuc)) return NotFound();
                    else throw;
                }

                return RedirectToAction(nameof(Index));
            }
            return View(danhMuc);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var danhMuc = await _context.DanhMucs.FirstOrDefaultAsync(m => m.MaDanhMuc == id);
            if (danhMuc == null) return NotFound();

            return View(danhMuc);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var danhMuc = _context.DanhMucs.Find(id);
            if (danhMuc == null)
            {
                return Json(new { success = false });
            }

            _context.DanhMucs.Remove(danhMuc);
            await _context.SaveChangesAsync();

            // Ghi nhật ký xoá danh mục
            await GhiNhatKy("Xoá", $"Xoá danh mục: \"{danhMuc.TenDanhMuc}\"");

            return Json(new { success = true });
        }

        private bool DanhMucExists(int id)
        {
            return _context.DanhMucs.Any(e => e.MaDanhMuc == id);
        }

        // ✨ HÀM GHI NHẬT KÝ
        private async Task GhiNhatKy(string hanhDong, string moTa)
        {
            var tenDangNhap = User.Identity.Name;
            var nhanVien = _context.NhanViens.FirstOrDefault(nv => nv.TenNhanVien == tenDangNhap);
            if (nhanVien != null)
            {
                var hoatDong = new HoatDongNhanVien
                {
                    MaNhanVien = nhanVien.MaNhanVien,
                    HanhDong = hanhDong,
                    MoTa = moTa,
                    ThoiGian = DateTime.Now
                };
                _context.HoatDongNhanViens.Add(hoatDong);
                await _context.SaveChangesAsync();
            }
        }
    }
}
