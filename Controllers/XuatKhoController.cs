using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using QuanLyKhoHangAkg.Data;
using QuanLyKhoHangAkg.Models;
using QuanLyKhoHangAkg.ViewModels;
using static PhieuXuatPdfGenerator;

namespace QuanLyKhoHangAkg.Controllers
{
    [Authorize]
    public class XuatKhoController : Controller
    {
        private readonly QuanLyKhoHangDbContext db;
        private readonly IMapper _mapper;

        public XuatKhoController(QuanLyKhoHangDbContext context)
        {
            db = context ?? throw new ArgumentNullException(nameof(context));
        }
        private void GhiLaiHoatDongNhanVien(int maNhanVien, string hanhDong, string moTa)
        {
            db.HoatDongNhanViens.Add(new HoatDongNhanVien
            {
                MaNhanVien = maNhanVien,
                HanhDong = hanhDong,
                MoTa = moTa,
                ThoiGian = DateTime.Now
            });
            db.SaveChanges();
        }
        // GET: XuatKho
        public async Task<IActionResult> Index()
        {
            var danhSachXuatKho = await db.XuatKhos.AsNoTracking()
                .OrderByDescending(xk => xk.NgayXuat)
                .Select(xk => new XuatKhoVM
                {
                    MaXuatKho = xk.MaXuatKho,
                    TenKhachHang = xk.MaKhachHangNavigation.TenKhachHang,
                    TenNhanVien = xk.MaNhanVienNavigation.TenNhanVien,
                    NgayXuat = xk.NgayXuat.Value
                })
                .ToListAsync();

            return View(danhSachXuatKho);
        }


        // GET: XuatKho/Create
        public IActionResult Create()
        {
            var maNhanVienStr = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(maNhanVienStr, out int maNhanVien))
            {
                return RedirectToAction("Login", "Account");
            }

            var nhanVien = db.NhanViens.FirstOrDefault(nv => nv.MaNhanVien == maNhanVien);

            ViewBag.MaNhanVien = nhanVien.MaNhanVien;
            ViewBag.TenNhanVien = nhanVien.TenNhanVien;
            ViewBag.KhachHangList = new SelectList(db.KhachHangs, "MaKhachHang", "TenKhachHang");

            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(XuatKhoVM model)
        {

            var nhanVien = await db.NhanViens.FirstOrDefaultAsync(nv => nv.MaNhanVien == model.MaNhanVien);
            try
            {
                if (!ModelState.IsValid)
                {
                    foreach (var modelError in ModelState)
                    {
                        foreach (var error in modelError.Value.Errors)
                        {
                            Console.WriteLine($"Model error on field {modelError.Key}: {error.ErrorMessage}");
                        }
                    }
                    ViewBag.KhachHangList = new SelectList(db.KhachHangs, "MaKhachHang", "TenKhachHang");
                    if (nhanVien != null)
                    {
                        ViewBag.TenNhanVien = nhanVien.TenNhanVien;
                        ViewBag.MaNhanVien = nhanVien.MaNhanVien;
                    }

                    return View(model);
                }

                if (nhanVien == null)
                {
                    ModelState.AddModelError("", "Nhân viên không tồn tại.");
                    return View(model);
                }

                var khachHang = await db.KhachHangs.FirstOrDefaultAsync(kh => kh.MaKhachHang == model.MaKhachHang);
                if (khachHang == null)
                {
                    ModelState.AddModelError("", "Khách hàng không tồn tại.");
                    return View(model);
                }

                // Tạo bản ghi XuatKho
                var xuatKho = new XuatKho
                {
                    MaKhachHang = model.MaKhachHang,
                    MaNhanVien = model.MaNhanVien,
                    NgayXuat = model.NgayXuat,
                };

                // Ghi lại hoạt động nhân viên
                GhiLaiHoatDongNhanVien(nhanVien.MaNhanVien, "Xuất kho", $"Nhân viên {nhanVien.TenNhanVien} đã tạo phiếu xuất kho cho khách hàng {khachHang.TenKhachHang}");

                db.XuatKhos.Add(xuatKho);
                await db.SaveChangesAsync();

                return RedirectToAction("Create_CTXK", new { maXuatKho = xuatKho.MaXuatKho });
            }
            catch (Exception ex)
            {
                string errorMessage = ex.Message;
                if (ex.InnerException != null)
                {
                    errorMessage += " Inner Exception: " + ex.InnerException.Message;
                    if (ex.InnerException.InnerException != null)
                    {
                        errorMessage += " Inner Inner Exception: " + ex.InnerException.InnerException.Message;
                    }
                }
                ModelState.AddModelError("", "Đã xảy ra lỗi khi lưu phiếu xuất kho: " + errorMessage);
                ViewBag.KhachHangList = new SelectList(db.KhachHangs, "MaKhachHang", "TenKhachHang");
                if (nhanVien != null)
                {
                    ViewBag.TenNhanVien = nhanVien.TenNhanVien;
                    ViewBag.MaNhanVien = nhanVien.MaNhanVien;
                }
                return View(model);
            }
        }
        // GET: ChiTietXuatKho/Create?maXuatKho=33
        [HttpGet]
        public IActionResult Create_CTXK(int maXuatKho)
        {
            var vm = new ChiTietXuatKhoVM
            {
                MaXuatKho = maXuatKho,
                // Lấy danh sách sản phẩm để hiển thị
                SanPhams = db.SanPhams.Select(sp => new SelectListItem
                {
                    Value = sp.MaSanPham.ToString(),
                    Text = sp.TenSanPham
                }).ToList()
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create_CTXK(ChiTietXuatKhoVM vm)
        {
            var role = User.Claims.FirstOrDefault(c => c.Type == "ChucVu")?.Value;
            var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            // 🔐 Lấy phiếu xuất kho để kiểm tra quyền
            var xuatKho = db.XuatKhos.FirstOrDefault(xk => xk.MaXuatKho == vm.MaXuatKho);
            if (xuatKho == null)
            {
                return NotFound();
            }

            // 🔐 Chỉ Admin hoặc nhân viên tạo phiếu mới được thêm chi tiết
            if (role != "Admin" && xuatKho.MaNhanVien.ToString() != userId)
            {
                return RedirectToAction("AccessDenied", "Home");
            }

            if (ModelState.IsValid)
            {
                var sanPham = db.SanPhams.FirstOrDefault(sp => sp.MaSanPham == vm.MaSanPham);

                if (sanPham == null)
                {
                    ModelState.AddModelError("", "Sản phẩm không tồn tại.");
                }
                else if (sanPham.SoLuongTon < vm.SoLuong)
                {
                    ModelState.AddModelError("", "Số lượng tồn kho không đủ.");
                }
                else if (vm.GiaBan < sanPham.GiaNhap)
                {
                    ModelState.AddModelError("", $"Giá bán ({vm.GiaBan:N0}) thấp hơn giá nhập ({sanPham.GiaNhap:N0}). Vui lòng kiểm tra lại.");
                }
                else
                {
                    var existingProduct = db.ChiTietXuatKhos
                        .FirstOrDefault(ct => ct.MaXuatKho == vm.MaXuatKho && ct.MaSanPham == vm.MaSanPham);

                    if (existingProduct != null)
                    {
                        existingProduct.SoLuong += vm.SoLuong;
                        existingProduct.GiaBan = vm.GiaBan;
                        existingProduct.GhiChu = vm.GhiChu;

                        db.ChiTietXuatKhos.Update(existingProduct);
                    }
                    else
                    {
                        var chiTiet = new ChiTietXuatKho
                        {
                            MaXuatKho = vm.MaXuatKho,
                            MaSanPham = vm.MaSanPham,
                            SoLuong = vm.SoLuong,
                            GiaBan = vm.GiaBan,
                            GhiChu = vm.GhiChu
                        };

                        db.ChiTietXuatKhos.Add(chiTiet);
                    }

                    // Trừ số lượng tồn kho
                    sanPham.SoLuongTon -= vm.SoLuong;
                    if (vm.GiaBan > 0 && sanPham.GiaBan != vm.GiaBan)
                    {
                        sanPham.GiaBan = vm.GiaBan;
                    }

                    db.SanPhams.Update(sanPham);

                    db.SaveChanges();

                    TempData["SuccessMessage"] = "Thêm sản phẩm xuất kho thành công!";
                    return RedirectToAction("ChiTietPhieuXuat", new { maXuatKho = vm.MaXuatKho });
                }
            }

            // Nếu ModelState không hợp lệ, load lại danh sách sản phẩm
            vm.SanPhams = db.SanPhams.Select(sp => new SelectListItem
            {
                Value = sp.MaSanPham.ToString(),
                Text = sp.TenSanPham
            }).ToList();

            return View(vm);
        }


        public IActionResult ChiTietPhieuXuat(int maXuatKho)
        {
            var role = User.Claims.FirstOrDefault(c => c.Type == "ChucVu")?.Value;
            var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            var xuatKho = db.XuatKhos
                .Include(x => x.MaNhanVienNavigation)
                .Include(x => x.MaKhachHangNavigation)
                .Include(x => x.ChiTietXuatKhos)
                    .ThenInclude(ct => ct.MaSanPhamNavigation)
                .FirstOrDefault(x => x.MaXuatKho == maXuatKho);

            if (xuatKho == null)
            {
                return NotFound();
            }

            // 🔐 Chỉ Admin hoặc nhân viên tạo phiếu được phép xem
            if (role != "Admin" && xuatKho.MaNhanVien.ToString() != userId)
            {
                return RedirectToAction("AccessDenied", "Home");
            }

            var chiTietSanPhams = db.ChiTietXuatKhos
                .Where(ct => ct.MaXuatKho == maXuatKho)
                .Include(ct => ct.MaSanPhamNavigation)
                .Select(ct => new ChiTietXuatKhoVM
                {
                    MaXuatKho = ct.MaXuatKho,
                    MaSanPham = ct.MaSanPham,
                    TenSanPham = ct.MaSanPhamNavigation.TenSanPham,
                    SoLuong = ct.SoLuong,
                    GiaBan = ct.GiaBan,
                    GhiChu = ct.GhiChu
                })
                .ToList();

            var viewModel = new XuatKhoVM
            {
                MaXuatKho = xuatKho.MaXuatKho,
                NgayXuat = xuatKho.NgayXuat.Value,
                TenKhachHang = xuatKho.MaKhachHangNavigation.TenKhachHang,
                TenNhanVien = xuatKho.MaNhanVienNavigation.TenNhanVien,
                ChiTietXuatKho = chiTietSanPhams
            };

            return View(viewModel);
        }


        [HttpGet]
        public IActionResult Edit_CTXK(int maXuatKho, int maSanPham)
        {
            var ct = db.ChiTietXuatKhos.FirstOrDefault(x => x.MaXuatKho == maXuatKho && x.MaSanPham == maSanPham);
            if (ct == null)
            {
                return NotFound();
            }

            var vm = new ChiTietXuatKhoVM
            {
                MaXuatKho = ct.MaXuatKho,
                MaSanPham = ct.MaSanPham,
                SoLuong = ct.SoLuong,
                GiaBan = ct.GiaBan,
                GhiChu = ct.GhiChu,
                SanPhams = db.SanPhams.Select(sp => new SelectListItem
                {
                    Value = sp.MaSanPham.ToString(),
                    Text = sp.TenSanPham
                }).ToList()
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit_CTXK(ChiTietXuatKhoVM vm)
        {
            if (ModelState.IsValid)
            {
                var ct = db.ChiTietXuatKhos.FirstOrDefault(x => x.MaXuatKho == vm.MaXuatKho && x.MaSanPham == vm.MaSanPham);
                if (ct == null)
                {
                    return NotFound();
                }

                var sanPham = db.SanPhams.FirstOrDefault(sp => sp.MaSanPham == vm.MaSanPham);
                if (sanPham != null)
                {
                    // Hoàn lại số lượng cũ trước khi cập nhật
                    sanPham.SoLuongTon += ct.SoLuong;

                    // Trừ đi số lượng mới
                    sanPham.SoLuongTon -= vm.SoLuong;

                    // Cập nhật giá bán nếu cần
                    sanPham.GiaBan = vm.GiaBan;
                    db.SanPhams.Update(sanPham);
                }

                // Cập nhật chi tiết xuất kho
                ct.SoLuong = vm.SoLuong;
                ct.GiaBan = vm.GiaBan;
                ct.GhiChu = vm.GhiChu;
                db.ChiTietXuatKhos.Update(ct);
                db.SaveChanges();

                // Ghi lại hoạt động nhân viên
                var nhanVien = db.NhanViens.FirstOrDefault(nv => nv.MaNhanVien == vm.MaNhanVien);
                if (nhanVien != null)
                {
                    GhiLaiHoatDongNhanVien(nhanVien.MaNhanVien, "Chỉnh sửa chi tiết xuất kho", $"Nhân viên {nhanVien.TenNhanVien} đã cập nhật sản phẩm {sanPham?.TenSanPham} trong phiếu xuất kho");
                }

                TempData["SuccessMessage"] = "Cập nhật chi tiết xuất kho thành công!";
                return RedirectToAction("ChiTietPhieuXuat", new { maXuatKho = vm.MaXuatKho });
            }

            // Nếu ModelState không hợp lệ, nạp lại danh sách sản phẩm
            vm.SanPhams = db.SanPhams.Select(sp => new SelectListItem
            {
                Value = sp.MaSanPham.ToString(),
                Text = sp.TenSanPham
            }).ToList();

            return View(vm);
        }

        //XOÁ CHI TIẾT PHIẾU NHẬP
        [HttpPost]
        public IActionResult Delete_CTXK(int maXuatKho, int maSanPham)
        {
            var ct = db.ChiTietXuatKhos
                       .FirstOrDefault(x => x.MaXuatKho == maXuatKho && x.MaSanPham == maSanPham);

            if (ct == null)
            {
                return Json(new { success = false, message = "Không tìm thấy sản phẩm cần xoá." });
            }

            // Cập nhật lại số lượng tồn kho sau khi xoá
            var sanPham = db.SanPhams.FirstOrDefault(sp => sp.MaSanPham == maSanPham);
            if (sanPham != null)
            {
                sanPham.SoLuongTon += ct.SoLuong;
                db.SanPhams.Update(sanPham);
            }

            db.ChiTietXuatKhos.Remove(ct);
            db.SaveChanges();

            return Json(new { success = true, message = "Xoá sản phẩm khỏi phiếu xuất thành công!" });
        }

        public IActionResult InPhieuXuat(int id)
        {
            // Lấy dữ liệu xuất kho và chi tiết theo id
            var xuatKho = db.XuatKhos
                .Where(x => x.MaXuatKho == id)
                .Select(x => new XuatKhoVM
                {
                    MaXuatKho = x.MaXuatKho,
                    NgayXuat = x.NgayXuat.Value,
                    TenKhachHang = x.MaKhachHangNavigation.TenKhachHang,
                    TenNhanVien = x.MaNhanVienNavigation.TenNhanVien,
                    ChiTietXuatKho = x.ChiTietXuatKhos.Select(ct => new ChiTietXuatKhoVM
                    {
                        TenSanPham = ct.MaSanPhamNavigation.TenSanPham,
                        SoLuong = ct.SoLuong,
                        GiaBan = ct.GiaBan,
                        GhiChu = ct.GhiChu
                    }).ToList()
                })
                .FirstOrDefault();

            if (xuatKho == null)
            {
                return NotFound();
            }

            // Sinh file PDF từ model
            var pdfBytes = PhieuXuatPdfGenerator.Generate(xuatKho);

            // Trả file về trình duyệt
            return File(pdfBytes, "application/pdf", $"PhieuXuat_{xuatKho.MaXuatKho}.pdf");
        }


        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var xuatKho = db.XuatKhos
                            .Include(x => x.ChiTietXuatKhos)
                            .FirstOrDefault(x => x.MaXuatKho == id);

            if (xuatKho == null)
            {
                return Json(new { success = false, message = "Không tìm thấy phiếu xuất." });
            }

            try
            {
                // Cộng lại số lượng tồn cho từng sản phẩm đã xuất
                foreach (var chiTiet in xuatKho.ChiTietXuatKhos)
                {
                    var sanPham = db.SanPhams.FirstOrDefault(sp => sp.MaSanPham == chiTiet.MaSanPham);
                    if (sanPham != null)
                    {
                        sanPham.SoLuongTon += chiTiet.SoLuong;
                    }
                }

                // Xoá chi tiết trước
                db.ChiTietXuatKhos.RemoveRange(xuatKho.ChiTietXuatKhos);

                // Sau đó xoá phiếu xuất kho
                db.XuatKhos.Remove(xuatKho);

                db.SaveChanges();

                return Json(new { success = true, message = "Xoá phiếu xuất thành công và cập nhật tồn kho." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        public IActionResult XuatExcelBaoCaoXuatKho(DateTime? tuNgay, DateTime? denNgay)
        {
            var data = db.XuatKhos
                .Where(nk => (!tuNgay.HasValue || nk.NgayXuat >= tuNgay) && (!denNgay.HasValue || nk.NgayXuat <= denNgay))
                .Include(nk => nk.ChiTietXuatKhos)
                .Include(x => x.MaKhachHangNavigation)
                .Include(x => x.MaNhanVienNavigation)
                .ToList();
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using (var package = new ExcelPackage())
            {

                var worksheet = package.Workbook.Worksheets.Add("BÁO CÁO XUẤT KHO");
                worksheet.Cells["A1"].Value = "Mã Xuất Kho";
                worksheet.Cells["B1"].Value = "Ngày Xuất kho: ";
                worksheet.Cells["C1"].Value = "Tên Khách Hàng";
                worksheet.Cells["D1"].Value = "Tên Nhân Viên";

                int row = 2;
                foreach (var item in data)
                {
                    worksheet.Cells[row, 1].Value = item.MaXuatKho;
                    worksheet.Cells[row, 2].Value = item.NgayXuat?.ToString("dd/MM/yyyy");
                    worksheet.Cells[row, 3].Value = item.MaKhachHangNavigation.TenKhachHang;
                    worksheet.Cells[row, 4].Value = item.MaNhanVienNavigation.TenNhanVien;
                    row++;
                }

                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;
                var fileName = $"Báo Cáo Xuất Kho_{DateTime.Now:yyyy-MM-dd-HH-mm-ss}.xlsx";
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }


        }
        public IActionResult XuatBaoCaoTongPdf()
        {
            var data = db.XuatKhos
                .Include(x => x.MaKhachHangNavigation)
                .Include(x => x.MaNhanVienNavigation)
                .Include(x => x.ChiTietXuatKhos)
                    .ThenInclude(ct => ct.MaSanPhamNavigation)
                .Select(x => new XuatKhoVM
                {
                    MaXuatKho = x.MaXuatKho,
                    NgayXuat = x.NgayXuat.Value,
                    TenKhachHang = x.MaKhachHangNavigation.TenKhachHang,
                    TenNhanVien = x.MaNhanVienNavigation.TenNhanVien,
                    ChiTietXuatKho = x.ChiTietXuatKhos.Select(ct => new ChiTietXuatKhoVM
                    {
                        TenSanPham = ct.MaSanPhamNavigation.TenSanPham,
                        SoLuong = ct.SoLuong,
                        GiaBan = ct.GiaBan,
                        GhiChu = ct.GhiChu
                    }).ToList()
                })
                .ToList();

            var pdfBytes = BaoCaoTongXuatKhoPdfGenerator.Generate(data);

            return File(pdfBytes, "application/pdf", "Báo Cáo Xuất Kho.pdf");
        }

        public IActionResult BaoCaoXuatKho(DateTime? tuNgay, DateTime? denNgay)
        {
            // Tạo query cơ bản với các include cần thiết
            var query = db.XuatKhos
                .Include(n => n.MaKhachHangNavigation)
                .Include(n => n.MaNhanVienNavigation)
                .Include(n => n.ChiTietXuatKhos)
                    .ThenInclude(ct => ct.MaSanPhamNavigation)
                .AsQueryable();

            // Lọc theo khoảng thời gian
            if (tuNgay.HasValue)
                query = query.Where(n => n.NgayXuat >= tuNgay.Value);

            if (denNgay.HasValue)
                query = query.Where(n => n.NgayXuat <= denNgay.Value);

            // Chuyển đổi dữ liệu từ NhapKhoVM sang BaoCaoNhapKhoVM
            var ketQua = query.Select(n => new XuatKhoVM
            {
                MaXuatKho = n.MaXuatKho,
                NgayXuat = n.NgayXuat.Value,
                TenKhachHang = n.MaKhachHangNavigation.TenKhachHang,
                TenNhanVien = n.MaNhanVienNavigation.TenNhanVien,
                ChiTietXuatKho = n.ChiTietXuatKhos.Select(ct => new ChiTietXuatKhoVM
                {
                    TenSanPham = ct.MaSanPhamNavigation.TenSanPham,
                    SoLuong = ct.SoLuong,
                    GiaBan = ct.GiaBan,
                    GhiChu = ct.GhiChu
                }).ToList()
            }).ToList();

            var model = new LocBaoCaoXuatKhoVM
            {
                TuNgay = tuNgay,
                DenNgay = denNgay,
                KetQua = ketQua
            };

            // Trả về kết quả cho View
            return View(model);
        }
    }
}
