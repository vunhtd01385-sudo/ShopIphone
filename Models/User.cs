using System;
using System.ComponentModel.DataAnnotations;

namespace CuaHangDienTu.Models
{
    public class User
    {
        [Key]
        public int UserID { get; set; }

        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        // --- ĐÃ THÊM: Dòng này để sửa lỗi tìm kiếm FullName ---
        public string? FullName { get; set; }

        public string Role { get; set; } = "Customer";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}