using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace CuaHangDienTu.Controllers
{
    [Authorize(Roles = "Warehouse")] // Ổ khóa: Chỉ Quản lý kho (Warehouse) mới vào được
    public class WarehouseController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}