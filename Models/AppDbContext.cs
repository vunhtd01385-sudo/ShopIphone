using Microsoft.EntityFrameworkCore;

namespace CuaHangDienTu.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Bảng quản lý sản phẩm có sẵn của bạn
        public DbSet<Product> Products { get; set; }

        // --- ĐÃ THÊM: Dòng này giúp Controller kết nối và tìm thấy bảng Users trong Database ---
        public DbSet<User> Users { get; set; }
    }
}