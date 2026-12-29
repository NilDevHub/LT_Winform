using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.DAL;

public class ChuyenNganhDAL
{
    public List<ChuyenNganh> LayDanhSach()
    {
        using var db = new QuanLySinhVienDbContext();
        return db.ChuyenNganhs.Include(c => c.Khoa).OrderBy(c => c.TenChuyenNganh).ToList();
    }

    public bool KiemTraTrung(string ten, int khoaId, int idLoaiTru)
    {
        using var db = new QuanLySinhVienDbContext();
        return db.ChuyenNganhs.Any(c => c.TenChuyenNganh == ten && c.KhoaId == khoaId && c.Id != idLoaiTru);
    }

    public void Luu(ChuyenNganh cn)
    {
        using var db = new QuanLySinhVienDbContext();
        if (cn.Id == 0)
            db.ChuyenNganhs.Add(cn);
        else
        {
            var existing = db.ChuyenNganhs.Find(cn.Id) ?? throw new Exception("Không tìm thấy chuyên ngành!");
            existing.TenChuyenNganh = cn.TenChuyenNganh;
            existing.KhoaId = cn.KhoaId;
        }
        db.SaveChanges();
    }

    public int DemSinhVien(int id)
    {
        using var db = new QuanLySinhVienDbContext();
        return db.SinhViens.Count(s => s.ChuyenNganhId == id);
    }

    public void Xoa(int id)
    {
        using var db = new QuanLySinhVienDbContext();
        db.ChuyenNganhs.Where(c => c.Id == id).ExecuteDelete();
    }
}