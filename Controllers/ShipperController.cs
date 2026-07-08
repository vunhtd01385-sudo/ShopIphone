using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace CuaHangDienTu.Controllers
{
    [Authorize(Roles = "Shipper")] // Ổ khóa: Chỉ Nhân viên giao hàng (Shipper) mới vào được
    public class DeliveryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}