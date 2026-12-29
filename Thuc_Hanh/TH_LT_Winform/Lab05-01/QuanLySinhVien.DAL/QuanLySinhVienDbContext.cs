using System;
using System.Collections.Generic;
using System.Text;
using QuanLySinhVien.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace QuanLySinhVien.DAL
{
    public class QuanLySinhVienDbContext : DbContext
    {
        public DbSet<SinhVien> SinhViens => Set<SinhVien>();
        public DbSet<Khoa> Khoas => Set<Khoa>();
        public DbSet<ChuyenNganh> ChuyenNganhs => Set<ChuyenNganh>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Sửa lại Server cho đúng máy của bạn trước khi chạy thử 
            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\MSSQLLocalDB;" +
                "Database=QuanLySinhVien;" +
                "Trusted_Connection=True;TrustServerCertificate=True;"
            );
        }
    }
}
