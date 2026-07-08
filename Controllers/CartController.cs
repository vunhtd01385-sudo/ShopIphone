using Microsoft.AspNetCore.Mvc;
using CuaHangDienTu.Models;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http;
using CuaHangDienTu.Infrastructure;

namespace CuaHangDienTu.Controllers
{
    public class CartController : Controller
    {
        private readonly AppDbContext _context;

        public CartController(AppDbContext context)
        {
            _context = context;
        }

        // ========================================================
        // 1. HIỂN THỊ DANH SÁCH GIỎ HÀNG
        // ========================================================
        public IActionResult Index()
        {
            var cart = SessionHelper.GetJson<List<CartItem>>(HttpContext.Session, "Cart") ?? new List<CartItem>();
            return View(cart);
        }

        // ========================================================
        // 2. ACTION XỬ LÝ THÊM VÀO GIỎ
        // ========================================================
        public IActionResult AddToCart(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            var cart = SessionHelper.GetJson<List<CartItem>>(HttpContext.Session, "Cart") ?? new List<CartItem>();

            var cartItem = cart.FirstOrDefault(p => p.ProductId == id);

            if (cartItem == null)
            {
                cart.Add(new CartItem
                {
                    ProductId = product.ProductId,
                    Price = product.Price,
                    Quantity = 1
                });
            }
            else
            {
                cartItem.Quantity++;
            }

            SessionHelper.SetJson(HttpContext.Session, "Cart", cart);
            return RedirectToAction("Index");
        }

        // ========================================================
        // 3. CẬP NHẬT SỐ LƯỢNG (Khi khách thay đổi ô số lượng)
        // ========================================================
        [HttpPost]
        public IActionResult UpdateQuantity(int productId, int quantity)
        {
            var cart = SessionHelper.GetJson<List<CartItem>>(HttpContext.Session, "Cart") ?? new List<CartItem>();

            var cartItem = cart.FirstOrDefault(p => p.ProductId == productId);

            if (cartItem != null)
            {
                if (quantity > 0)
                {
                    cartItem.Quantity = quantity;
                }
                else
                {
                    cart.Remove(cartItem);
                }
            }

            SessionHelper.SetJson(HttpContext.Session, "Cart", cart);
            return RedirectToAction("Index");
        }

        // ========================================================
        // 4. XÓA SẢN PHẨM KHỎI GIỎ (Khớp chính xác với nút bấm ngoài View)
        // ========================================================
        public IActionResult Remove(int productId)
        {
            var cart = SessionHelper.GetJson<List<CartItem>>(HttpContext.Session, "Cart");
            if (cart != null)
            {
                // Tìm và xóa tất cả sản phẩm có ProductId trùng khớp
                cart.RemoveAll(p => p.ProductId == productId);

                if (cart.Count == 0)
                {
                    // Nếu giỏ hàng trống thì xóa luôn Key "Cart" khỏi Session
                    HttpContext.Session.Remove("Cart");
                }
                else
                {
                    SessionHelper.SetJson(HttpContext.Session, "Cart", cart);
                }
            }
            return RedirectToAction("Index");
        }
    }
}