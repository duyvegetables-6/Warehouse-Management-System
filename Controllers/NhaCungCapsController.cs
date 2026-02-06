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
    public class NhaCungCapsController : Controller
    {
        private readonly QuanLyKhoHangDbContext _context;

        public NhaCungCapsController(QuanLyKhoHangDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.NhaCungCaps.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var nhaCungCap = await _context.NhaCungCaps.FirstOrDefaultAsync(m => m.MaNhaCungCap == id);
            if (nhaCungCap == null) return NotFound();

            return View(nhaCungCap);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaNhaCungCap,TenNhaCungCap,DiaChi,SoDienThoai,Email")] NhaCungCap nhaCungCap)
        {
            if (ModelState.IsValid)
            {
                _context.Add(nhaCungCap);
                await _context.SaveChangesAsync();

                await GhiNhatKy("Thêm", $"Thêm nhà cung cấp: \"{nhaCungCap.TenNhaCungCap}\"");

                return RedirectToAction(nameof(Index));
            }
            return View(nhaCungCap);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var nhaCungCap = await _context.NhaCungCaps.FindAsync(id);
            if (nhaCungCap == null) return NotFound();

            return View(nhaCungCap);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaNhaCungCap,TenNhaCungCap,DiaChi,SoDienThoai,Email")] NhaCungCap nhaCungCap)
        {
            if (id != nhaCungCap.MaNhaCungCap) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(nhaCungCap);
                    await _context.SaveChangesAsync();

                    await GhiNhatKy("Chỉnh sửa", $"Chỉnh sửa nhà cung cấp: \"{nhaCungCap.TenNhaCungCap}\"");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NhaCungCapExists(nhaCungCap.MaNhaCungCap)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(nhaCungCap);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var nhaCungCap = await _context.NhaCungCaps.FirstOrDefaultAsync(m => m.MaNhaCungCap == id);
            if (nhaCungCap == null) return NotFound();

            return View(nhaCungCap);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var supplier = _context.NhaCungCaps.Find(id);
            if (supplier == null)
            {
                return Json(new { success = false, message = "Nhà cung cấp không tồn tại." });
            }

            bool coSanPhamLienQuan = _context.SanPhams.Any(sp => sp.MaNhaCungCap == id);
            if (coSanPhamLienQuan)
            {
                return Json(new { success = false, message = "Không thể xoá nhà cung cấp vì còn sản phẩm liên quan." });
            }

            try
            {
                _context.NhaCungCaps.Remove(supplier);
                await _context.SaveChangesAsync();

                await GhiNhatKy("Xoá", $"Xoá nhà cung cấp: \"{supplier.TenNhaCungCap}\"");

                return Json(new { success = true, message = "Xoá nhà cung cấp thành công." });
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra khi xoá nhà cung cấp." });
            }
        }

        private bool NhaCungCapExists(int id)
        {
            return _context.NhaCungCaps.Any(e => e.MaNhaCungCap == id);
        }

        // ✨ Hàm ghi nhật ký hoạt động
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
