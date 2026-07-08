using System.ComponentModel.DataAnnotations;

namespace CuaHangDienTu.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        public string ProductName { get; set; }

        public decimal Price { get; set; }

        public int CategoryID { get; set; }

        public string? ImageUrl { get; set; }

        public string? Description { get; set; }
    }
}