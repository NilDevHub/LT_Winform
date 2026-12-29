
using QuanLySinhVien.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLySinhVien.DAL
{
    public class KhoaDAL
    {
        public List<Khoa> LayDanhSach()
        {
            using var db = new QuanLySinhVienDbContext();
            return db.Khoas.OrderBy(k => k.TenKhoa).ToList();
        }

        public bool KiemTraTrungTen(string tenKhoa)
        {
            using var db = new QuanLySinhVienDbContext();
            return db.Khoas.Any(k => k.TenKhoa == tenKhoa);
        }

        public void ThemMoi(Khoa khoa)
        {
            using var db = new QuanLySinhVienDbContext();
            db.Khoas.Add(khoa);
            db.SaveChanges();
        }

        public void CapNhat(Khoa khoa)
        {
            using var db = new QuanLySinhVienDbContext();
            var khoaDb = db.Khoas.Find(khoa.Id) ?? throw new Exception("Không tìm thấy khoa!");
            khoaDb.TenKhoa = khoa.TenKhoa;
            db.SaveChanges();
        }

        public int DemSoSinhVienThuocKhoa(int khoaId)
        {
            using var db = new QuanLySinhVienDbContext();
            return db.SinhViens.Count(sv => sv.ChuyenNganh != null && sv.ChuyenNganh.KhoaId == khoaId);
        }

        public void Xoa(int id)
        {
            using var db = new QuanLySinhVienDbContext();
            var khoa = db.Khoas.Find(id) ?? throw new Exception("Không tìm thấy khoa!");
            db.Khoas.Remove(khoa);
            db.SaveChanges();
        }
    }
}
