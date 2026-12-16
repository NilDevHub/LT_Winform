using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lab04_01.Models
{
    public class Student
    {
        public int Id { get; set; }
        public required string FullName { get; set; }
        public double Grade { get; set; }
        public override string ToString()
        {
            return $"{Id} - {FullName} - {Grade}";
        }
        public Class? Class { get; set; }

        public async Task ThemSinhVienAsync(string hoTen, double diem)
        {
            using (var context = new AppDbContext())
            {
                Student svMoi = new Student
                {
                    FullName = hoTen,
                    Grade = diem
                };
                context.Students.Add(svMoi);
                await context.SaveChangesAsync();
            }
        }

        public async Task<List<Student>> LayDanhSachAsync()
        {
            using (var context = new AppDbContext())
            {
                return await context.Students.ToListAsync();
            }
        }

        public async Task<List<Student>> LocSinhVienDatAsync()
        {
            using (var context = new AppDbContext())
            {
                return await context.Students
                    .Where(sv => sv.Grade >= 5)
                    .OrderByDescending(sv => sv.Grade)
                    .ToListAsync();
            }
        }

        public async Task SuaSinhVienAsync(int id, string hoTenMoi, double diemMoi)
        {
            using (var context = new AppDbContext())
            {
                Student sv = await context.Students.FindAsync(id);

                if (sv != null)
                {
                    sv.FullName = hoTenMoi;
                    sv.Grade = diemMoi;
                    await context.SaveChangesAsync();
                }
            }
        }

        public async Task XoaSinhVienAsync(int id)
        {
            using (var context = new AppDbContext())
            {
                Student sv = await context.Students.FindAsync(id);

                if (sv != null)
                {
                    context.Students.Remove(sv);
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}
