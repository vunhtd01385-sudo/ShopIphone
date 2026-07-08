using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace CuaHangDienTu.Controllers
{
    [Authorize(Roles = "Staff")] // Ổ khóa: Chỉ Nhân viên bán hàng (Staff) mới vào được
    public class StaffOrderController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}