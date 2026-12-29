using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.DAL;

public class SinhVienDAL
{
    public List<SinhVien> LayDanhSach()
    {
        using var db = new QuanLySinhVienDbContext();
        return db.SinhViens.AsNoTracking()
            .Include(s => s.ChuyenNganh).ThenInclude(c => c!.Khoa)
            .OrderBy(s => s.MaSV).ToList();
    }

    public bool KiemTraTrungMa(string maSV)
    {
        using var db = new QuanLySinhVienDbContext();
        return db.SinhViens.Any(s => s.MaSV == maSV);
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
        var cu = db.SinhViens.Find(sv.Id) ?? throw new Exception("Không tìm thấy sinh viên!");
        (cu.HoTen, cu.NgaySinh, cu.GioiTinh, cu.DiemTB) = (sv.HoTen, sv.NgaySinh, sv.GioiTinh, sv.DiemTB);
        db.SaveChanges();
    }

    public void Xoa(int id)
    {
        using var db = new QuanLySinhVienDbContext();
        db.SinhViens.Where(s => s.Id == id).ExecuteDelete();
    }
}
