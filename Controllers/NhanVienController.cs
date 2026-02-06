using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using QuanLyKhoHangAkg.Data;
using QuanLyKhoHangAkg.Helpers;
using QuanLyKhoHangAkg.Models;
using QuanLyKhoHangAkg.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using System.Net;
using Org.BouncyCastle.Crypto.Generators;

namespace QuanLyKhoHangAkg.Controllers
{
    
    public class NhanVienController : Controller
    {
        private readonly QuanLyKhoHangDbContext db;
        private readonly IMapper _mapper;
        private readonly ILogger<NhanVienController> _logger;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IEmailSender _emailSender;

        public NhanVienController(QuanLyKhoHangDbContext context, IMapper mapper, ILogger<NhanVienController> logger, UserManager<IdentityUser> userManager, IEmailSender emailSender)
        {
            db = context;
            _mapper = mapper;
            _logger = logger;
            _userManager = userManager;
            _emailSender = emailSender;
        }
        [Authorize]
        [HttpGet]
        public IActionResult DanhSachNV()
        {
            var nhanViens = db.NhanViens.ToList();
            return View(nhanViens);
        }
        [Authorize]
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var nhanVien = db.NhanViens.Find(id);
            if (nhanVien == null)
            {
                return Json(new { success = false, message = "Nhân viên không tồn tại!" });
            }

            try
            {
                db.NhanViens.Remove(nhanVien);
                db.SaveChanges();
                return Json(new { success = true, message = "Xóa thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Xóa thất bại: " + ex.Message });
            }
        }
        [Authorize]
        // 🔹 Hiển thị form chỉnh sửa (GET)
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nhanVien = await db.NhanViens.FindAsync(id);
            if (nhanVien == null)
            {
                return NotFound();
            }

            // Chuyển đổi từ NhanVien sang DangKyVM
            var model = new DangKyVM
            {
                MaNhanVien = nhanVien.MaNhanVien,
                TenTaiKhoan = nhanVien.Tentaikhoan,
                TenNhanVien = nhanVien.TenNhanVien,
                ChucVu = nhanVien.ChucVu,     
                SoDienThoai = nhanVien.SoDienThoai,
                Email = nhanVien.Email,
                MatKhau = nhanVien.MatKhau,             
                HieuLuc = nhanVien.HieuLuc,
                HinhAnh = nhanVien.Hinh,
                DiaChi = nhanVien.DiaChi,
                NgayTao = nhanVien.NgayTao ?? DateTime.Now,


            };

            return View(model);
        }


        // POST: NhanViens/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DangKyVM model, IFormFile HinhAnh)
        {
            if (id != model.MaNhanVien)
            {
                return NotFound();
            }

            // Xóa lỗi nếu không chỉnh sửa mật khẩu
            if (string.IsNullOrEmpty(model.MatKhau))
            {
                ModelState.Remove("MatKhau");
                ModelState.Remove("MatKhauNhapLai");
            }
            var nhanVien = await db.NhanViens.FindAsync(id);
            if (HinhAnh != null && HinhAnh.Length > 0)
            {
                var fileName = Path.GetFileName(HinhAnh.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads", fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await HinhAnh.CopyToAsync(stream);
                }

                // Lưu đường dẫn ảnh vào database
                nhanVien.Hinh = "/uploads/" + fileName;
            }
            
            if (nhanVien == null)
            {
                return NotFound();
            }

            // Cập nhật thông tin cá nhân
            nhanVien.TenNhanVien = model.TenNhanVien;
            nhanVien.Email = model.Email;
            nhanVien.SoDienThoai = model.SoDienThoai;
            nhanVien.ChucVu = model.ChucVu;
            nhanVien.HieuLuc = model.HieuLuc;
            nhanVien.DiaChi = model.DiaChi;
            nhanVien.NgayTao = model.NgayTao;


            // Nếu nhập mật khẩu mới thì cập nhật, nếu không thì giữ nguyên
            if (!string.IsNullOrEmpty(model.MatKhau))
            {
                nhanVien.MatKhau = model.MatKhau; // Lưu ý: cần mã hóa mật khẩu trước khi lưu
            }

            try
            {
                db.Update(nhanVien);
                await db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!NhanVienExists(model.MaNhanVien))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToAction(nameof(TrangCaNhan));
        }


        private bool NhanVienExists(int id)
        {
            return db.NhanViens.Any(e => e.MaNhanVien == id);
        }

        [HttpPost]
        public JsonResult ToggleHieuLuc([FromBody] ToggleHieuLucRequest request)
        {
            try
            {
               

                var nhanVien = db.NhanViens.Find(request.Id);
                if (nhanVien == null)
                {
                     return Json(new { success = false, message = "Nhân viên không tồn tại!" });
                }

                nhanVien.HieuLuc = request.HieuLuc;
                db.SaveChanges();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        [Authorize]
        [HttpGet]
        public IActionResult DangKy()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> DangKy(DangKyVM model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    Console.WriteLine("ModelState không hợp lệ!");
                    foreach (var modelError in ModelState.Values)
                    {
                        foreach (var error in modelError.Errors)    
                        {
                            Console.WriteLine(error.ErrorMessage);
                        }
                    }
                    return View(model);
                }
                var existingUser = await db.NhanViens.FirstOrDefaultAsync(nv => nv.Email == model.Email);
                if (existingUser != null)
                {
                    ModelState.AddModelError("Email", "Email đã được sử dụng!");
                    return View(model);
                }

                var nhanvien = _mapper.Map<NhanVien>(model);
                nhanvien.MatKhauMaHoa = Util.GenerateRandomKey();
                nhanvien.NgayTao = DateTime.Now;
                nhanvien.MatKhau = model.MatKhau.ToMd5Hash(nhanvien.MatKhauMaHoa);
                nhanvien.HieuLuc = true;
                nhanvien.ChucVu = string.IsNullOrEmpty(model.ChucVu) ? "Nhân Viên" : model.ChucVu;

                // Xử lý upload ảnh nếu có
                if (model.HinhAnhFile != null && model.HinhAnhFile.Length > 0)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    string fileName = $"{Guid.NewGuid()}_{Path.GetFileName(model.HinhAnhFile.FileName)}";
                    string filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.HinhAnhFile.CopyToAsync(stream);
                    }

                    nhanvien.Hinh = "/uploads/" + fileName; // Lưu đường dẫn ảnh vào DB
                }
                else
                {
                    nhanvien.Hinh = "/uploads/default.jpg"; // Ảnh mặc định nếu không upload
                }

                db.Add(nhanvien);
                await db.SaveChangesAsync();

                Console.WriteLine("Đăng ký thành công!");

                return RedirectToAction("DangNhap", "NhanVien");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi đăng ký: {ex.Message}");
                return View(model);
            }
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult DangNhap(string? ReturnUrl)
        {
            ViewBag.ReturnUrl = ReturnUrl;

            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> DangNhap(DangNhapVM model, string? ReturnUrl)
        {
            ViewBag.ReturnUrl = ReturnUrl;
            Console.WriteLine($"ReturnUrl sau đăng nhập: {ReturnUrl}"); // 🛠 In giá trị ReturnUrl ra console

            if (ModelState.IsValid)
            {
                var nhanvien = db.NhanViens.SingleOrDefault(nv => nv.Tentaikhoan == model.TenTaiKhoan);
                if (nhanvien == null)
                {
                    ModelState.AddModelError("lỗi", "Tài khoản hoặc mật khẩu không đúng !");
                }
                else
                {
                    if (!nhanvien.HieuLuc)
                    {
                        ModelState.AddModelError("lỗi", "Tài khoản đã bị khoá");
                    }
                    else
                    {
                        if (nhanvien.MatKhau != model.Matkhau.ToMd5Hash(nhanvien.MatKhauMaHoa))
                        {
                            ModelState.AddModelError("lỗi", "Tài khoản hoặc mật khẩu không đúng !");
                        }
                        else
                        {
                            var claims = new List<Claim>
                            {
                                new Claim(ClaimTypes.Name, nhanvien.TenNhanVien),
                                new Claim(ClaimTypes.Email, nhanvien.Email),
                                new Claim("ChucVu", nhanvien.ChucVu),
                                new Claim("SDT", nhanvien.SoDienThoai),
                                new Claim("Hinh", nhanvien.Hinh),
                                new Claim("TenTaiKhoan", nhanvien.Tentaikhoan),
                                new Claim(ClaimTypes.NameIdentifier, nhanvien.MaNhanVien.ToString()),
                                //new Claim("NgayTao", nhanvien.NgayTao?.ToString("yyyy-MM-dd") ?? ""),
                                //new Claim("DiaChi", nhanvien.DiaChi),

                           };
                            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

                            await HttpContext.SignInAsync(IdentityConstants.ApplicationScheme, claimsPrincipal);
                            Console.WriteLine($"[Debug] Đăng nhập thành công. User Authenticated: {User.Identity.IsAuthenticated}");


                            TempData["SuccessMessage"] = "Đăng nhập thành công!";
                            Console.WriteLine(TempData["SuccessMessage"]);
                            if (!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl) && ReturnUrl != "/")
                            {
                                return Redirect(ReturnUrl);
                            }
                            else
                            {
                                return RedirectToAction("Index", "Home");

                            }
                        }

                    }
                }
            }
            return View(model);
        }
        [Authorize]
        public IActionResult TrangCaNhan()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier); // Lấy ID từ Claims
            if (string.IsNullOrEmpty(userId) || !int.TryParse(userId, out int nhanVienId))
            {
                return NotFound("Không tìm thấy ID người dùng.");
            }

            // Lấy thông tin nhân viên từ CSDL
            var nhanVien = db.NhanViens.FirstOrDefault(nv => nv.MaNhanVien == nhanVienId);
            if (nhanVien == null)
            {
                return NotFound("Không tìm thấy hồ sơ nhân viên.");
            }

            return View(nhanVien); // Trả về View với Model là nhân viên
        }


        private async Task<string> UploadFileAsync(IFormFile file)
        {
            // Kiểm tra file
            if (file == null || file.Length == 0)
                throw new ArgumentException("File không hợp lệ");

            // Giới hạn kích thước file (ví dụ: 5MB)
            if (file.Length > 5 * 1024 * 1024)
                throw new ArgumentException("Kích thước file quá lớn. Tối đa 5MB.");

            // Chỉ cho phép ảnh
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
                throw new ArgumentException("Chỉ cho phép file ảnh.");

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");

            // Tạo thư mục nếu chưa tồn tại
            Directory.CreateDirectory(uploadsFolder);

            // Tạo tên file duy nhất
            string fileName = $"{Guid.NewGuid()}{extension}";
            string filePath = Path.Combine(uploadsFolder, fileName);

            // Lưu file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/uploads/{fileName}";
        }


        [HttpGet]
        public IActionResult QuenMatKhau()
        {
            return View();
        }

        // POST: /NhanVien/QuenMatKhau
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> QuenMatKhau(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                ModelState.AddModelError(string.Empty, "Vui lòng nhập email.");
                return View();
            }

            var nhanVien = await db.NhanViens.FirstOrDefaultAsync(x => x.Email == email);

            // Không tiết lộ tài khoản có tồn tại hay không
            if (nhanVien != null)
            {
                // Giới hạn số lần gửi
                var recentRequests = await db.PasswordResetTokens
                    .CountAsync(x => x.Email == email && x.ExpiryTime > DateTime.UtcNow.AddHours(-1));

                if (recentRequests >= 3)
                {
                    ModelState.AddModelError(string.Empty, "Bạn đã yêu cầu quá nhiều lần. Vui lòng thử lại sau.");
                    return View();
                }

                // Xoá token cũ (tùy chọn)
                var oldTokens = db.PasswordResetTokens.Where(x => x.Email == email);
                db.PasswordResetTokens.RemoveRange(oldTokens);

                // Tạo token mới
                var token = Guid.NewGuid().ToString();
                var tokenEncoded = WebUtility.UrlEncode(token);

                var tokenEntity = new PasswordResetToken
                {
                    Email = nhanVien.Email,
                    Token = token,
                    ExpiryTime = DateTime.UtcNow.AddMinutes(5)
                };
                db.PasswordResetTokens.Add(tokenEntity);
                await db.SaveChangesAsync();

                // Tạo link đặt lại mật khẩu
                var resetLink = Url.Action("DatLaiMatKhau", "NhanVien",
                    new { email = nhanVien.Email, token = tokenEncoded }, Request.Scheme);

                var htmlMessage = $@"
                <h3>Đặt lại mật khẩu</h3>
                <p>Bạn đã yêu cầu đặt lại mật khẩu. Nhấn vào liên kết bên dưới để tiếp tục:</p>
                <p><a href='{resetLink}'>Đặt lại mật khẩu</a></p>";

                try
                {
                    await _emailSender.SendEmailAsync(nhanVien.Email, "Đặt lại mật khẩu", htmlMessage);
                    _logger.LogInformation("Đã gửi email đặt lại mật khẩu đến {Email}", nhanVien.Email);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Lỗi khi gửi email đặt lại mật khẩu cho {Email}", nhanVien.Email);
                    ModelState.AddModelError(string.Empty, "Có lỗi xảy ra khi gửi email. Vui lòng thử lại sau.");
                    return View();
                }
            }

            // Hiển thị thông báo chung (không phân biệt tài khoản có tồn tại hay không)
            return RedirectToAction("ForgotPasswordConfirmation");
        }

        public IActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        // GET: /NhanVien/DatLaiMatKhau
        [HttpGet]
        public IActionResult DatLaiMatKhau(string email, string token)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(token))
            {
                return BadRequest("Thông tin không hợp lệ.");
            }

            var model = new ResetPasswordViewModel
            {
                Email = email,
                Token = token
            };

            return View(model);
        }

        // POST: /NhanVien/DatLaiMatKhau
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DatLaiMatKhau(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var tokenRecord = await db.PasswordResetTokens
                .FirstOrDefaultAsync(x => x.Email == model.Email && x.Token == model.Token && x.ExpiryTime > DateTime.UtcNow);

            if (tokenRecord == null)
            {
                ModelState.AddModelError(string.Empty, "Token không hợp lệ hoặc đã hết hạn.");
                return View(model);
            }

            var nhanVien = await db.NhanViens.FirstOrDefaultAsync(x => x.Email == model.Email);
            if (nhanVien == null)
            {
                ModelState.AddModelError(string.Empty, "Không tìm thấy nhân viên.");
                return View(model);
            }

            // Tạo lại chuỗi mã hóa mới và hash mật khẩu mới
            string newSalt = Util.GenerateRandomKey();
            nhanVien.MatKhauMaHoa = newSalt;
            nhanVien.MatKhau = model.NewPassword.ToMd5Hash(newSalt);

            db.PasswordResetTokens.Remove(tokenRecord);
            await db.SaveChangesAsync();

            return RedirectToAction("DangNhap", "NhanVien");
        }

        [HttpGet]
        public IActionResult DoiMatKhau()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DoiMatKhau(DoiMatKhauVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var email = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;

            var nhanVien = await db.NhanViens.FirstOrDefaultAsync(x => x.Email == email);

            if (nhanVien == null)
            {
                return RedirectToAction("DangNhap", "NhanVien");
            }

            var matKhauHash = model.MatKhauHienTai.ToMd5Hash(nhanVien.MatKhauMaHoa);
            if (matKhauHash != nhanVien.MatKhau)
            {
                ModelState.AddModelError(string.Empty, "Mật khẩu hiện tại không đúng.");
                return View(model);
            }

            // Đổi salt và mật khẩu mới
            string newSalt = Util.GenerateRandomKey();
            nhanVien.MatKhauMaHoa = newSalt;
            nhanVien.MatKhau = model.MatKhauMoi.ToMd5Hash(newSalt);

            await db.SaveChangesAsync();

            TempData["SuccessMessage"] = "Bạn đã đổi mật khẩu thành công. Vui lòng đăng nhập lại.";
            return RedirectToAction("DangNhap", "NhanVien");
        }



    }

}

