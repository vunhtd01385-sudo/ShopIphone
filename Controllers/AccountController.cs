using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using CuaHangDienTu.Models;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CuaHangDienTu.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // ========================================================
        // --- ĐĂNG NHẬP (Dùng chung cho 5 tác nhân) ---
        // ========================================================
        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == username && u.PasswordHash == password); // Cần mã hóa mật khẩu ở bước sau

            if (user != null)
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Role, user.Role)
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                // Chuyển hướng theo từng tác nhân
                return user.Role switch
                {
                    "Manager" => RedirectToAction("Index", "Manager"),
                    "Warehouse" => RedirectToAction("Index", "Warehouse"),
                    "Staff" => RedirectToAction("Index", "Staff"),
                    "Shipper" => RedirectToAction("Index", "Shipper"),
                    "Customer" => RedirectToAction("Index", "Product"), // SỬA Ở ĐÂY: Đưa khách về thẳng trang Sản Phẩm
                    _ => RedirectToAction("Index", "Product")  // SỬA Ở ĐÂY: Dự phòng cũng về trang Sản Phẩm
                };
            }

            ViewBag.Error = "Sai tên đăng nhập hoặc mật khẩu!";
            return View();
        }

        // ========================================================
        // --- ĐĂNG KÝ (Chỉ dành cho Khách hàng - ĐÃ CẬP NHẬT CODE MỚI) ---
        // ========================================================
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User model)
        {
            // 1. Kiểm tra Username có tồn tại trong Database chưa
            var isExists = _context.Users.Any(u => u.Username == model.Username);

            if (isExists)
            {
                ViewBag.Error = "Tên đăng nhập đã tồn tại, vui lòng chọn tên khác!";
                return View(model); // Giữ lại dữ liệu đã nhập trên Form, không bắt nhập lại từ đầu
            }

            // 2. Nếu chưa trùng, tạo tài khoản mới
            var newUser = new User
            {
                Username = model.Username,
                PasswordHash = model.PasswordHash, // LƯU Ý: Ở phần sau sẽ hướng dẫn mã hóa bằng BCrypt
                FullName = model.FullName,
                Role = "Customer" // CỐ ĐỊNH: Chỉ cho phép tự đăng ký làm Customer
            };

            _context.Users.Add(newUser);
            _context.SaveChanges();

            return RedirectToAction("Login", "Account");
        }

        // ========================================================
        // --- ĐĂNG XUẤT ---
        // ========================================================
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }
    }
    }
