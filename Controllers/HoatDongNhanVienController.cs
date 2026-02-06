using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyKhoHangAkg.Data;
using QuanLyKhoHangAkg.ViewModels;

namespace QuanLyKhoHangAkg.Controllers
{
    public class HoatDongNhanVienController : Controller
    {
        private readonly QuanLyKhoHangDbContext _context;

        public HoatDongNhanVienController(QuanLyKhoHangDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var hoatDongList = _context.HoatDongNhanViens
                .Include(h => h.MaNhanVienNavigation)
                .OrderByDescending(h => h.ThoiGian)
                .Select(h => new HoatDongNhanVienVM
                {
                    Id = h.Id,
                    TenNhanVien = h.MaNhanVienNavigation.TenNhanVien,
                    HanhDong = h.HanhDong,
                    MoTa = h.MoTa,
                    ThoiGian = h.ThoiGian
                }).ToList();

            return View(hoatDongList);
        }
        // GET: HoatDongNhanVien/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();

            var hoatDong = _context.HoatDongNhanViens
                .Include(h => h.MaNhanVienNavigation)
                .FirstOrDefault(m => m.Id == id);

            if (hoatDong == null) return NotFound();

            return View(hoatDong);
        }

        // POST: HoatDongNhanVien/DeleteConfirmed/5
        [HttpPost]
        public JsonResult DeleteConfirmed(int id)
        {
            var hoatDong = _context.HoatDongNhanViens.Find(id);
            if (hoatDong == null)
            {
                return Json(new { success = false });
            }

            _context.HoatDongNhanViens.Remove(hoatDong);
            _context.SaveChanges();

            return Json(new { success = true });
        }


    }
}
