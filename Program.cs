using CuaHangDienTu.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies; // Ð? thêm namespace này ð? dùng Cookie

namespace CuaHangDienTu
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // C?u h?nh k?t n?i tr?c ti?p ð?n Database QuanLyBanHang c?a b?n
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer("Server=TAAN\\SQLEXPRESS;Database=QuanLyBanHang;Trusted_Connection=True;TrustServerCertificate=True;"));

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // BÝ?C 2.1: THÊM SESSION VÀO SERVICE TRÝ?C D?NG BUILDER.BUILD()
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30); // Gi? hàng s? lýu trong 30 phút t? ð?ng h?y n?u không thao tác
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            // --- Ð? THÊM: C?U H?NH ÐÃNG NH?P B?NG COOKIE (Ð?t trý?c builder.Build()) ---
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Account/Login"; // Ðý?ng d?n ð?n trang ðãng nh?p n?u chýa ðãng nh?p
                    options.AccessDeniedPath = "/Account/AccessDenied"; // Ðý?ng d?n ð?n trang báo l?i n?u vào vùng c?m
                });

            var builderApp = builder.Build();
            var app = builderApp;

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            // BÝ?C 2.2: KÍCH HO?T SESSION S? D?NG SAU D?NG APP.USEROUTING()
            app.UseSession();

            // --- Ð? THÊM VÀ S?P X?P ÐÚNG TH? T?: KÍCH HO?T XÁC TH?C VÀ PHÂN QUY?N ---
            app.UseAuthentication(); // Ðãng nh?p (Ai ðãng nh?p?) - Ph?i ð?t TRÝ?C UseAuthorization
            app.UseAuthorization();  // Phân quy?n (H? ðý?c làm g??)

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Product}/{action=Index}/{id?}");

            app.Run();
        }
    }
}