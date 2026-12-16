using QuanLySinhVien.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLySinhVien.DAL
{
    public class SinhVienDAL
    {
        public List<SinhVien> LayDanhSach()
        {
            using var db = new QuanLySinhVienDbContext();
            return db.SinhViens.OrderBy(sv => sv.MaSV).ToList();
        }

        public SinhVien? LayTheoId(int id)
        {
            using var db = new QuanLySinhVienDbContext();
            return db.SinhViens.FirstOrDefault(sv => sv.Id == id);
        }

        public bool KiemTraTrungMa(string maSV)
        {
            using var db = new QuanLySinhVienDbContext();
            return db.SinhViens.Any(sv => sv.MaSV == maSV);
        }

        public void ThemMoi(SinhVien sv)
        {
            using var db = new QuanLySinhVienDbContext();
            db.SinhViens.Add(sv);
            db.SaveChanges();
        }

        public void CapNhat(SinhVien sv)
        {
            using var db = new QuanLySinhVienDbContext();

            var svTrongDb = db.SinhViens.FirstOrDefault(x => x.Id == sv.Id);
            if (svTrongDb == null)
                throw new Exception("Không tìm thấy sinh viên cần cập nhật.");

            // Không gán Id và MaSV
            svTrongDb.HoTen = sv.HoTen;
            svTrongDb.NgaySinh = sv.NgaySinh;
            svTrongDb.GioiTinh = sv.GioiTinh;
            svTrongDb.DiemTB = sv.DiemTB;

            db.SaveChanges();
        }

        public void Xoa(int id)
        {
            using var db = new QuanLySinhVienDbContext();

            var sv = db.SinhViens.FirstOrDefault(x => x.Id == id);
            if (sv == null)
                throw new Exception("Không tìm thấy sinh viên cần xóa.");

            db.SinhViens.Remove(sv);
            db.SaveChanges();
        }

        public List<SinhVien> TimKiem(string? tuKhoaVanBan,
            double diemTu, double diemDen, bool baoGomChuaCoDiem)
        {
            using var db = new QuanLySinhVienDbContext();

            var truyVan = db.SinhViens.AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoaVanBan))
            {
                var tuKhoa = tuKhoaVanBan.Trim();
                truyVan = truyVan.Where(sv => sv.MaSV.Contains(tuKhoa)
                                           || sv.HoTen.Contains(tuKhoa));
            }

            if (baoGomChuaCoDiem)
                truyVan = truyVan.Where(sv => sv.DiemTB == null
                                          || (sv.DiemTB >= diemTu && sv.DiemTB <= diemDen));
            else
                truyVan = truyVan.Where(sv => sv.DiemTB != null
                                          && sv.DiemTB >= diemTu && sv.DiemTB <= diemDen);

            return truyVan.OrderBy(sv => sv.MaSV).ToList();
        }
    }
}
