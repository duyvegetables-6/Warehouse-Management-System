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
using static BaoCaoPdfGenerator;
using static PhieuXuatPdfGenerator;



namespace QuanLyKhoHangAkg.Controllers
{
    [Authorize]
    public class NhapKhoController : Controller
    {
        private readonly QuanLyKhoHangDbContext db;
        private readonly IMapper _mapper;
        private readonly ILogger<NhapKhoController> _logger;
        public NhapKhoController(QuanLyKhoHangDbContext context, ILogger<NhapKhoController> logger)
        {
            db = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger;

        }

        public async Task<IActionResult> Index()
        {
            var danhSachNhapKho = await db.NhapKhos.AsNoTracking().OrderByDescending(nk => nk.NgayNhap)
        .Select(nk => new NhapKhoVM
        {
            MaNhapKho = nk.MaNhapKho,
            TenNhaCungCap = nk.MaNhaCungCapNavigation.TenNhaCungCap,
            TenNhanVien = nk.MaNhanVienNavigation.TenNhanVien,
            NgayNhap = nk.NgayNhap.Value
        })
        .ToListAsync();


            return View(danhSachNhapKho);
        }

        // GET: NhapKho/Create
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
            ViewBag.NhaCungCapList = new SelectList(db.NhaCungCaps, "MaNhaCungCap", "TenNhaCungCap");

            return View();
        }

        // POST: NhapKho/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NhapKhoVM model)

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
                    ViewBag.NhaCungCapList = new SelectList(db.NhaCungCaps, "MaNhaCungCap", "TenNhaCungCap");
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

                var nhaCungCap = await db.NhaCungCaps.FirstOrDefaultAsync(ncc => ncc.MaNhaCungCap == model.MaNhaCungCap);
                if (nhaCungCap == null)
                {
                    ModelState.AddModelError("", "Nhà cung cấp không tồn tại.");
                    return View(model);
                }

                // Tạo bản ghi NhapKho
                var nhapKho = new NhapKho
                {
                    MaNhaCungCap = model.MaNhaCungCap,
                    MaNhanVien = model.MaNhanVien,
                    NgayNhap = model.NgayNhap,
                };

                // Ghi lại hoạt động nhân viên
                GhiLaiHoatDongNhanVien(nhanVien.MaNhanVien, "Nhập kho", $"Nhân viên {nhanVien.TenNhanVien} đã tạo phiếu nhập kho từ nhà cung cấp {nhaCungCap.TenNhaCungCap}");

                db.NhapKhos.Add(nhapKho);
                await db.SaveChangesAsync();

                return RedirectToAction("Create_CTNK", new { maNhapKho = nhapKho.MaNhapKho });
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
                ModelState.AddModelError("", "Đã xảy ra lỗi khi lưu phiếu nhập kho: " + errorMessage);
                ViewBag.NhaCungCapList = new SelectList(db.NhaCungCaps, "MaNhaCungCap", "TenNhaCungCap");
                if (nhanVien != null)
                {
                    ViewBag.TenNhanVien = nhanVien.TenNhanVien;
                    ViewBag.MaNhanVien = nhanVien.MaNhanVien;
                }
                return View(model);
            }
        }


        // GET: ChiTietNhapKho/Create?maNhapKho=33
        [HttpGet]
        public IActionResult Create_CTNK(int maNhapKho)
        {
            var vm = new ChiTietNhapKhoVM
            {
                MaNhapKho = maNhapKho,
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
        public IActionResult Create_CTNK(ChiTietNhapKhoVM vm)
        {
            var role = User.Claims.FirstOrDefault(c => c.Type == "ChucVu")?.Value;
            var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            var nhapKho = db.NhapKhos.FirstOrDefault(nk => nk.MaNhapKho == vm.MaNhapKho);
            if (nhapKho == null)
            {
                return NotFound();
            }

            // 🔐 Chỉ Admin hoặc đúng nhân viên tạo phiếu mới được phép thêm chi tiết
            if (role != "Admin" && nhapKho.MaNhanVien.ToString() != userId)
            {
                return RedirectToAction("AccessDenied", "Home");

            }

            if (ModelState.IsValid)
            {
                var existingProduct = db.ChiTietNhapKhos
                    .FirstOrDefault(ct => ct.MaNhapKho == vm.MaNhapKho && ct.MaSanPham == vm.MaSanPham);

                if (existingProduct != null)
                {
                    // Nếu sản phẩm đã tồn tại, cộng dồn số lượng
                    existingProduct.SoLuong += vm.SoLuong;
                    existingProduct.GiaNhap = vm.GiaNhap;
                    existingProduct.GhiChu = vm.GhiChu;

                    db.ChiTietNhapKhos.Update(existingProduct);
                }
                else
                {
                    // Nếu chưa có thì thêm mới
                    var chiTiet = new ChiTietNhapKho
                    {
                        MaNhapKho = vm.MaNhapKho,
                        MaSanPham = vm.MaSanPham,
                        SoLuong = vm.SoLuong,
                        GiaNhap = vm.GiaNhap,
                        GhiChu = vm.GhiChu
                    };

                    db.ChiTietNhapKhos.Add(chiTiet);
                }

                // Cập nhật tồn kho sản phẩm
                var sanPham = db.SanPhams.FirstOrDefault(sp => sp.MaSanPham == vm.MaSanPham);
                if (sanPham != null)
                {
                    sanPham.SoLuongTon += vm.SoLuong;
                    sanPham.GiaNhap = vm.GiaNhap;
                    db.SanPhams.Update(sanPham);
                }

                db.SaveChanges();

                TempData["SuccessMessage"] = "Thêm sản phẩm thành công!";
                return RedirectToAction("ChiTietPhieuNhap", new { maNhapKho = vm.MaNhapKho });
            }

            // Trường hợp ModelState không hợp lệ
            vm.SanPhams = db.SanPhams.Select(sp => new SelectListItem
            {
                Value = sp.MaSanPham.ToString(),
                Text = sp.TenSanPham
            }).ToList();

            return View(vm);
        }



        public IActionResult ChiTietPhieuNhap(int maNhapKho)
        {
            var role = User.Claims.FirstOrDefault(c => c.Type == "ChucVu")?.Value;
            var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            var nhapKho = db.NhapKhos
                .Include(n => n.MaNhanVienNavigation)
                .Include(n => n.MaNhaCungCapNavigation)
                .Include(n => n.ChiTietNhapKhos)
                    .ThenInclude(ct => ct.MaSanPhamNavigation)
                .FirstOrDefault(n => n.MaNhapKho == maNhapKho);

            if (nhapKho == null)
            {
                return NotFound();
            }

            // 🔒 Kiểm tra quyền: chỉ Admin hoặc nhân viên tạo phiếu mới được xem
            if (role != "Admin" && nhapKho.MaNhanVien.ToString() != userId)
            {
                return RedirectToAction("AccessDenied", "Home");
            }

            var chiTietSanPhams = nhapKho.ChiTietNhapKhos
                .Select(ct => new ChiTietNhapKhoVM
                {
                    MaNhapKho = ct.MaNhapKho,
                    MaSanPham = ct.MaSanPham,
                    TenSanPham = ct.MaSanPhamNavigation.TenSanPham,
                    SoLuong = ct.SoLuong,
                    GiaNhap = ct.GiaNhap,
                    GhiChu = ct.GhiChu
                })
                .ToList();

            var viewModel = new NhapKhoVM
            {
                MaNhapKho = nhapKho.MaNhapKho,
                NgayNhap = nhapKho.NgayNhap.Value,
                TenNhaCungCap = nhapKho.MaNhaCungCapNavigation.TenNhaCungCap,
                TenNhanVien = nhapKho.MaNhanVienNavigation.TenNhanVien,
                ChiTietNhapKho = chiTietSanPhams
            };

            return View(viewModel);
        }



        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var nhapKho = db.NhapKhos
                .Include(n => n.ChiTietNhapKhos)
                .FirstOrDefault(n => n.MaNhapKho == id);

            if (nhapKho == null)
            {
                return Json(new { success = false, message = "Phiếu nhập không tồn tại." });
            }

            // Cập nhật tồn kho: trừ đi số lượng từng sản phẩm
            foreach (var chiTiet in nhapKho.ChiTietNhapKhos)
            {
                var sanPham = db.SanPhams.FirstOrDefault(s => s.MaSanPham == chiTiet.MaSanPham);
                if (sanPham != null)
                {
                    sanPham.SoLuongTon -= chiTiet.SoLuong;

                    // Tránh tồn kho âm
                    if (sanPham.SoLuongTon < 0)
                        sanPham.SoLuongTon = 0;
                }
            }

            // Xoá chi tiết
            db.ChiTietNhapKhos.RemoveRange(nhapKho.ChiTietNhapKhos);

            // Xoá phiếu
            db.NhapKhos.Remove(nhapKho);

            db.SaveChanges();

            return Json(new { success = true, message = "Xoá phiếu nhập thành công và cập nhật tồn kho." });
        }


        [HttpGet]
        public IActionResult Edit_CTNK(int maNhapKho, int maSanPham)
        {
            var ct = db.ChiTietNhapKhos.FirstOrDefault(x => x.MaNhapKho == maNhapKho && x.MaSanPham == maSanPham);
            if (ct == null)
            {
                return NotFound();
            }

            var vm = new ChiTietNhapKhoVM
            {
                MaNhapKho = ct.MaNhapKho,
                MaSanPham = ct.MaSanPham,
                SoLuong = ct.SoLuong,
                GiaNhap = ct.GiaNhap,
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
        public IActionResult Edit_CTNK(ChiTietNhapKhoVM vm)
        {
            if (ModelState.IsValid)
            {
                var ct = db.ChiTietNhapKhos.FirstOrDefault(x => x.MaNhapKho == vm.MaNhapKho && x.MaSanPham == vm.MaSanPham);
                if (ct == null)
                {
                    return NotFound();
                }

                var sanPham = db.SanPhams.FirstOrDefault(sp => sp.MaSanPham == vm.MaSanPham);
                if (sanPham != null)
                {
                    sanPham.SoLuongTon -= ct.SoLuong;
                    sanPham.SoLuongTon += vm.SoLuong;
                    sanPham.GiaNhap = vm.GiaNhap;
                    db.SanPhams.Update(sanPham);
                }

                // Cập nhật chi tiết nhập kho
                ct.SoLuong = vm.SoLuong;
                ct.GiaNhap = vm.GiaNhap;
                ct.GhiChu = vm.GhiChu;
                db.ChiTietNhapKhos.Update(ct);
                db.SaveChanges();

                // Ghi lại hoạt động nhân viên
                var nhanVien = db.NhanViens.FirstOrDefault(nv => nv.MaNhanVien == vm.MaNhanVien);
                if (nhanVien != null)
                {
                    GhiLaiHoatDongNhanVien(nhanVien.MaNhanVien, "Chỉnh sửa chi tiết nhập kho", $"Nhân viên {nhanVien.TenNhanVien} đã cập nhật sản phẩm {sanPham?.TenSanPham} trong phiếu nhập kho");
                }

                TempData["SuccessMessage"] = "Cập nhật chi tiết nhập kho thành công!";
                return RedirectToAction("ChiTietPhieuNhap", new { maNhapKho = vm.MaNhapKho });
            }

            vm.SanPhams = db.SanPhams.Select(sp => new SelectListItem
            {
                Value = sp.MaSanPham.ToString(),
                Text = sp.TenSanPham
            }).ToList();

            return View(vm);
        }


        [HttpPost]
        public IActionResult Delete_CTNK(int maNhapKho, int maSanPham)
        {
            var ct = db.ChiTietNhapKhos
                       .FirstOrDefault(x => x.MaNhapKho == maNhapKho && x.MaSanPham == maSanPham);

            if (ct == null)
            {
                return Json(new { success = false, message = "Không tìm thấy sản phẩm cần xoá." });
            }

            db.ChiTietNhapKhos.Remove(ct);
            db.SaveChanges();

            return Json(new { success = true, message = "Xoá sản phẩm khỏi phiếu nhập thành công!" });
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

        // Action in phiếu nhập PDF
        public IActionResult InPhieuNhap(int id)
        {
            // Lấy dữ liệu nhập kho và chi tiết theo id
            var nhapKho = db.NhapKhos
                .Where(n => n.MaNhapKho == id)
                .Select(n => new NhapKhoVM
                {
                    MaNhapKho = n.MaNhapKho,
                    NgayNhap = n.NgayNhap.Value,
                    TenNhaCungCap = n.MaNhaCungCapNavigation.TenNhaCungCap,
                    TenNhanVien = n.MaNhanVienNavigation.TenNhanVien,
                    ChiTietNhapKho = n.ChiTietNhapKhos.Select(ct => new ChiTietNhapKhoVM
                    {
                        TenSanPham = ct.MaSanPhamNavigation.TenSanPham,
                        SoLuong = ct.SoLuong,
                        GiaNhap = ct.GiaNhap,
                        GhiChu = ct.GhiChu
                    }).ToList()
                })
                .FirstOrDefault();

            if (nhapKho == null)
            {
                return NotFound();
            }

            // Sinh file PDF từ model
            var pdfBytes = PhieuNhapPdfGenerator.Generate(nhapKho);

            // Trả file về trình duyệt
            return File(pdfBytes, "application/pdf", $"PhieuNhap_{nhapKho.MaNhapKho}.pdf");
        }

        public IActionResult BaoCaoNhapKho(DateTime? tuNgay, DateTime? denNgay)
        {
            // Tạo query cơ bản với các include cần thiết
            var query = db.NhapKhos
                .Include(n => n.MaNhaCungCapNavigation)
                .Include(n => n.MaNhanVienNavigation)
                .Include(n => n.ChiTietNhapKhos)
                    .ThenInclude(ct => ct.MaSanPhamNavigation)
                .AsQueryable();

            // Lọc theo khoảng thời gian
            if (tuNgay.HasValue)
                query = query.Where(n => n.NgayNhap >= tuNgay.Value);

            if (denNgay.HasValue)
                query = query.Where(n => n.NgayNhap <= denNgay.Value);

            // Chuyển đổi dữ liệu từ NhapKhoVM sang BaoCaoNhapKhoVM
            var ketQua = query.Select(n => new NhapKhoVM
            {
                MaNhapKho = n.MaNhapKho,
                NgayNhap = n.NgayNhap.Value,
                TenNhaCungCap = n.MaNhaCungCapNavigation.TenNhaCungCap,
                TenNhanVien = n.MaNhanVienNavigation.TenNhanVien,
                ChiTietNhapKho = n.ChiTietNhapKhos.Select(ct => new ChiTietNhapKhoVM
                {
                    TenSanPham = ct.MaSanPhamNavigation.TenSanPham,
                    SoLuong = ct.SoLuong,
                    GiaNhap = ct.GiaNhap,
                    GhiChu = ct.GhiChu
                }).ToList()
            }).ToList();

            // Tạo đối tượng LocBaoCaoNhapKhoVM chứa kết quả lọc
            var model = new LocBaoCaoNhapKhoVM
            {
                TuNgay = tuNgay,
                DenNgay = denNgay,
                KetQua = ketQua
            };

            // Trả về kết quả cho View
            return View(model);
        }


        public IActionResult XuatExcelBaoCaoNhapKho(DateTime? tuNgay, DateTime? denNgay)
        {
            var data = db.NhapKhos
                .Where(nk => (!tuNgay.HasValue || nk.NgayNhap >= tuNgay) && (!denNgay.HasValue || nk.NgayNhap <= denNgay))
                .Include(nk => nk.ChiTietNhapKhos)
                .Include(x => x.MaNhaCungCapNavigation)
                .Include(x => x.MaNhanVienNavigation)
                .ToList();
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using (var package = new ExcelPackage())
            {
               
                var worksheet = package.Workbook.Worksheets.Add("BaoCaoNhapKho");
                worksheet.Cells["A1"].Value = "Mã Nhập Kho";
                worksheet.Cells["B1"].Value = "Ngày Nhập";
                worksheet.Cells["C1"].Value = "Tên Nhà Cung Cấp";
                worksheet.Cells["D1"].Value = "Tên Nhân Viên";

                int row = 2;
                foreach (var item in data)
                {
                    worksheet.Cells[row, 1].Value = item.MaNhapKho;
                    worksheet.Cells[row, 2].Value = item.NgayNhap?.ToString("dd/MM/yyyy");
                    worksheet.Cells[row, 3].Value = item.MaNhaCungCapNavigation.TenNhaCungCap;
                    worksheet.Cells[row, 4].Value = item.MaNhanVienNavigation.TenNhanVien;
                    row++;
                }

                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;
                var fileName = $"BaoCaoNhapKho_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }


        }
        public IActionResult XuatBaoCaoTongPdf()
        {
            var data = db.NhapKhos
                .Include(x => x.MaNhaCungCapNavigation)
                .Include(x => x.MaNhanVienNavigation)
                .Include(x => x.ChiTietNhapKhos)
                    .ThenInclude(ct => ct.MaSanPhamNavigation)
                .Select(x => new NhapKhoVM
                {
                    MaNhapKho = x.MaNhapKho,
                    NgayNhap = x.NgayNhap.Value,
                    TenNhaCungCap = x.MaNhaCungCapNavigation.TenNhaCungCap,
                    TenNhanVien = x.MaNhanVienNavigation.TenNhanVien,
                    ChiTietNhapKho = x.ChiTietNhapKhos.Select(ct => new ChiTietNhapKhoVM
                    {
                        TenSanPham = ct.MaSanPhamNavigation.TenSanPham,
                        SoLuong = ct.SoLuong,
                        GiaNhap = ct.GiaNhap,
                        GhiChu = ct.GhiChu
                    }).ToList()
                })
                .ToList();

            var pdfBytes = BaoCaoTongNhapKhoPdfGenerator.Generate(data);

            return File(pdfBytes, "application/pdf", "BaoCaoTongNhapKho.pdf");
        }



    }
}


