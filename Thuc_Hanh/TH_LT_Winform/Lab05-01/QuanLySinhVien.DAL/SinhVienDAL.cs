using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.DAL;

public class SinhVienDAL
{
    private static IQueryable<SinhVien> TruyVan(QuanLySinhVienDbContext db)
        => db.SinhViens.Include(s => s.ChuyenNganh).ThenInclude(c => c!.Khoa).OrderBy(s => s.MaSV);

    public List<SinhVien> LayDanhSach()
    {
        using var db = new QuanLySinhVienDbContext();
        return TruyVan(db).ToList();
    }

    public List<SinhVien> TimKiem(string? tuKhoa, int? khoaId, double tu, double den, bool gomChuaCoDiem)
    {
        using var db = new QuanLySinhVienDbContext();
        var q = TruyVan(db);
        if (!string.IsNullOrWhiteSpace(tuKhoa))
            q = q.Where(s => s.MaSV.Contains(tuKhoa) || s.HoTen.Contains(tuKhoa));
        if (khoaId > 0)
            q = q.Where(s => s.ChuyenNganh!.KhoaId == khoaId);
        return q.Where(s => s.DiemTB == null ? gomChuaCoDiem : s.DiemTB >= tu && s.DiemTB <= den).ToList();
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

    public void DangKy(int sinhVienId, int chuyenNganhId)
    {
        using var db = new QuanLySinhVienDbContext();
        var sv = db.SinhViens.Find(sinhVienId) ?? throw new Exception("Không tìm thấy sinh viên!");
        sv.ChuyenNganhId = chuyenNganhId;
        db.SaveChanges();
    }

    public void Xoa(int id)
    {
        using var db = new QuanLySinhVienDbContext();
        db.SinhViens.Where(s => s.Id == id).ExecuteDelete();
    }
}