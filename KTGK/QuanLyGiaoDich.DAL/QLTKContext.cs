using Microsoft.EntityFrameworkCore;
using QuanLyGiaoDich.DAL.Models;

namespace QuanLyGiaoDich.DAL
{
    public class QLTKContext : DbContext
    {
        public DbSet<GiaoDich> GiaoDiches { get; set; }
        public DbSet<TaiKhoan> TaiKhoans { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Sửa lại Server cho đúng máy của bạn trước khi chạy thử 
            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\MSSQLLocalDB;" +
                "Database=TestQLTK;" +
                "Trusted_Connection=True;TrustServerCertificate=True;"
            );
        }
    }
}
