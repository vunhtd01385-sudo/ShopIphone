using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization; // ĐÃ THÊM: Thư viện bắt buộc phải có để dùng được thuộc tính [Authorize]

namespace CuaHangDienTu.Controllers
{
    [Authorize(Roles = "Customer")] // ĐÃ THÊM: Ổ khóa bảo vệ - Chỉ những tài khoản có Role là "Customer" (Khách hàng) sau khi đăng nhập mới được phép truy cập vào Controller này
    public class CustomerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}