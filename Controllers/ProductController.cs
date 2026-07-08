using Microsoft.AspNetCore.Mvc;
using CuaHangDienTu.Models;
using CuaHangDienTu.Infrastructure; // Bắt buộc để dùng được các hàm Session
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace CuaHangDienTu.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        // 1. TRANG DANH SÁCH
        public async Task<IActionResult> Index(string searchString, int? categoryId)
        {
            var products = from p in _context.Products select p;

            if (!string.IsNullOrEmpty(searchString))
            {
                products = products.Where(s => s.ProductName.Contains(searchString));
            }

            if (categoryId.HasValue && categoryId > 0)
            {
                products = products.Where(p => p.CategoryID == categoryId);
            }

            return View(await products.ToListAsync());
        }

        // 2. TRANG CHI TIẾT
        public IActionResult Details(int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.ProductId == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
       

        // 3. TÍNH NĂNG GIỎ HÀNG
        // Chuyển sang HTTP GET để dùng thẻ <a>, tránh lỗi 405
        public IActionResult AddToCart(int id)
        {
            var product = _context.Products.Find(id);

            if (product == null)
            {
                return NotFound();
            }

            // Đọc giỏ hàng từ Session
            var cart = HttpContext.Session.GetJson<List<CartItem>>("Cart") ?? new List<CartItem>();

            // Kiểm tra xem sản phẩm đã có trong giỏ chưa
            var existingItem = cart.FirstOrDefault(i => i.ProductId == id);
            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.ProductId, // Đảm bảo khớp với thuộc tính trong Model
                    ProductName = product.ProductName,
                    Price = product.Price,
                    ImageUrl = product.ImageUrl, // Thêm dòng này để giỏ hàng có ảnh
                    Quantity = 1
                });

            }

            // Lưu lại vào Session
            HttpContext.Session.SetJson("Cart", cart);

            return RedirectToAction("Index", "Cart");
        }
    }
}