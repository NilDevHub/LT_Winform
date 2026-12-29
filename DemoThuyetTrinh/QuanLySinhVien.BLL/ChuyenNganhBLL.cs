using QuanLySinhVien.DAL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.BLL;

public class ChuyenNganhBLL
{
    private readonly ChuyenNganhDAL dal = new();

    public List<ChuyenNganh> LayDanhSach() => dal.LayDanhSach();

    public List<ChuyenNganh> LayTheoKhoa(int khoaId) => LayDanhSach().Where(c => c.KhoaId == khoaId).ToList();

    public void Luu(int id, string ten, int khoaId)
    {
        ten = ten.Trim();
        if (ten == "") throw new Exception("Tên chuyên ngành không được trống!");
        if (khoaId <= 0) throw new Exception("Vui lòng chọn Khoa!");
        if (dal.KiemTraTrung(ten, khoaId, id)) throw new Exception("Khoa này đã có chuyên ngành đó!");
        dal.Luu(new ChuyenNganh { Id = id, TenChuyenNganh = ten, KhoaId = khoaId });
    }

    public void Xoa(int id)
    {
        int so = dal.DemSinhVien(id);
        if (so > 0) throw new Exception($"Không thể xóa: còn {so} sinh viên đăng ký chuyên ngành này!");
        dal.Xoa(id);
    }
}
