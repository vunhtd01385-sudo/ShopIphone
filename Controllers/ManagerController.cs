using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace CuaHangDienTu.Controllers
{
    [Authorize(Roles = "Manager")] // Ổ khóa: Chỉ người Quản lý (Manager) mới vào được
    public class ManagerController : Controller
    {
        public IActionResult Index()
        {
            return View(); // Chỉ người quản lý mới thấy View này
        }
    }
}