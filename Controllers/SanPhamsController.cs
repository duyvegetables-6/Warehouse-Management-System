using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QuanLyKhoHangAkg.Data;
using QuanLyKhoHangAkg.Models;
using QuanLyKhoHangAkg.ViewModels;

namespace QuanLyKhoHangAkg.Controllers
{
    [Authorize]
    public class SanPhamsController : Controller
    {
        private readonly QuanLyKhoHangDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public SanPhamsController(QuanLyKhoHangDbContext context, ILogger<SanPhamsController> logger, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: SanPhams
        public async Task<IActionResult> Index(int? danhmuc)
        {
            var sanPhams = _context.SanPhams
                .Include(s => s.MaDanhMucNavigation)
                .Include(s => s.MaNhaCungCapNavigation)
                .AsQueryable();

            if (danhmuc.HasValue)
            {
                sanPhams = sanPhams.Where(p => p.MaDanhMuc == danhmuc.Value);
            }

            return View(await sanPhams.ToListAsync());
        }

        // GET: SanPhams/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var sanPham = await _context.SanPhams
                .Include(s => s.MaDanhMucNavigation)
                .Include(s => s.MaNhaCungCapNavigation)
                .FirstOrDefaultAsync(m => m.MaSanPham == id);

            if (sanPham == null)
                return NotFound();

            return View(sanPham);
        }

        // GET: SanPhams/Create
        public IActionResult Create()
        {
            ViewData["MaDanhMuc"] = new SelectList(_context.DanhMucs, "MaDanhMuc", "TenDanhMuc");
            ViewData["MaNhaCungCap"] = new SelectList(_context.NhaCungCaps, "MaNhaCungCap", "TenNhaCungCap");
            return View();
        }

        // POST: SanPhams/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IFormFile Image, [Bind("MaSanPham,TenSanPham,MoTa,Gia,DonVi,MaDanhMuc,MaNhaCungCap,SoLuongTon,h")] SanPham sanPham)
        {
            ModelState.Remove("MaDanhMucNavigation");
            ModelState.Remove("MaNhaCungCapNavigation");

            if (ModelState.IsValid)
            {
                sanPham.SoLuongTon = 0;
                sanPham.Hinh = Upload(Image);
                _context.Add(sanPham);
                await _context.SaveChangesAsync();

                GhiNhatKy("Thêm", $"Thêm sản phẩm mới: {sanPham.TenSanPham}");

                return RedirectToAction(nameof(Index));
            }

            ViewData["MaDanhMuc"] = new SelectList(_context.DanhMucs, "MaDanhMuc", "TenDanhMuc", sanPham.MaDanhMuc);
            ViewData["MaNhaCungCap"] = new SelectList(_context.NhaCungCaps, "MaNhaCungCap", "TenNhaCungCap", sanPham.MaNhaCungCap);
            return View(sanPham);
        }

        // GET: SanPhams/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var sanPham = await _context.SanPhams.FindAsync(id);
            if (sanPham == null)
                return NotFound();

            ViewData["MaDanhMuc"] = new SelectList(_context.DanhMucs, "MaDanhMuc", "TenDanhMuc", sanPham.MaDanhMuc);
            ViewData["MaNhaCungCap"] = new SelectList(_context.NhaCungCaps, "MaNhaCungCap", "TenNhaCungCap", sanPham.MaNhaCungCap);
            return View(sanPham);
        }

        // POST: SanPhams/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, IFormFile? Image, string? Hinh, [Bind("MaSanPham,TenSanPham,MoTa,GiaNhap,GiaBan,DonVi,MaDanhMuc,MaNhaCungCap,SoLuongTon")] SanPham sanPham)
        {
            if (id != sanPham.MaSanPham)
                return NotFound();

            ModelState.Remove("MaDanhMucNavigation");
            ModelState.Remove("MaNhaCungCapNavigation");

            if (!ModelState.IsValid)
            {
                ViewData["MaDanhMuc"] = new SelectList(_context.DanhMucs, "MaDanhMuc", "TenDanhMuc", sanPham.MaDanhMuc);
                ViewData["MaNhaCungCap"] = new SelectList(_context.NhaCungCaps, "MaNhaCungCap", "TenNhaCungCap", sanPham.MaNhaCungCap);
                return View(sanPham);
            }

            try
            {
                var existingProduct = await _context.SanPhams.FindAsync(id);
                if (existingProduct == null)
                    return NotFound();

                existingProduct.TenSanPham = sanPham.TenSanPham;
                existingProduct.MoTa = sanPham.MoTa;
                existingProduct.GiaNhap = sanPham.GiaNhap;
                existingProduct.GiaBan = sanPham.GiaBan;
                existingProduct.DonVi = sanPham.DonVi;
                existingProduct.SoLuongTon = sanPham.SoLuongTon;
                existingProduct.MaDanhMuc = sanPham.MaDanhMuc;
                existingProduct.MaNhaCungCap = sanPham.MaNhaCungCap;

                existingProduct.Hinh = (Image != null && Image.Length > 0) ? Upload(Image) : Hinh;

                _context.Update(existingProduct);
                await _context.SaveChangesAsync();

                GhiNhatKy("Cập nhật sản phẩm", $"Cập nhật sản phẩm: {sanPham.TenSanPham} (ID: {sanPham.MaSanPham})");

                TempData["SuccessMessage"] = "Sản phẩm đã được cập nhật thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.SanPhams.Any(e => e.MaSanPham == sanPham.MaSanPham))
                    return NotFound();
                else
                    throw;
            }
        }

        // GET: SanPhams/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var sanPham = await _context.SanPhams
                .Include(s => s.MaDanhMucNavigation)
                .Include(s => s.MaNhaCungCapNavigation)
                .FirstOrDefaultAsync(m => m.MaSanPham == id);

            if (sanPham == null)
                return NotFound();

            return View(sanPham);
        }

        // POST: SanPhams/Delete/5
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var product = _context.SanPhams.FirstOrDefault(p => p.MaSanPham == id);
            if (product == null)
                return Json(new { success = false });

            _context.SanPhams.Remove(product);
            _context.SaveChanges();

            GhiNhatKy("Xoá", $"Xoá sản phẩm: {product.TenSanPham} (ID: {product.MaSanPham})");

            return Json(new { success = true });
        }

        public string? Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return null;

            string uploadsFolder = Path.Combine(_environment.WebRootPath, "img");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            string uploadFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(file.FileName);
            string filePath = Path.Combine(uploadsFolder, uploadFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            return uploadFileName;
        }

        private void GhiNhatKy(string hanhDong, string moTa)
        {
            var maNhanVien = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (maNhanVien != null)
            {
                var log = new HoatDongNhanVien
                {
                    MaNhanVien = int.Parse(maNhanVien),
                    ThoiGian = DateTime.Now,
                    HanhDong = hanhDong,
                    MoTa = moTa
                };
                _context.HoatDongNhanViens.Add(log);
                _context.SaveChanges();
            }
        }

        private bool SanPhamExists(int id)
        {
            return _context.SanPhams.Any(e => e.MaSanPham == id);
        }

        public async Task<IActionResult> DSSanPhamSapHet()
        {
            var lowStockProducts = await _context.SanPhams
                .Where(sp => sp.SoLuongTon < 5)
                .Include(sp => sp.MaDanhMucNavigation) // nếu có liên kết
                .Include(sp => sp.MaNhaCungCapNavigation)
                .Select(sp => new SanPhamVM
                {
                    TenSanPham = sp.TenSanPham,
                    MaSanPham = sp.MaSanPham,
                    DanhMuc = sp.MaDanhMucNavigation.TenDanhMuc,
                    NhaCungCap = sp.MaNhaCungCapNavigation.TenNhaCungCap,
                    SoLuongTon = sp.SoLuongTon,
                    DonViTinh = sp.DonVi
                })
                .ToListAsync();

            return View(lowStockProducts);
        }
    }
}
