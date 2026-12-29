using QuanLySinhVien.DAL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.BLL;

public class SinhVienBLL
{
    private readonly SinhVienDAL dal = new();

    public List<SinhVien> LayDanhSach() => dal.LayDanhSach();

    public List<SinhVien> TimKiem(string? tuKhoa, int? khoaId, double tu, double den, bool gomChuaCoDiem)
    {
        if (tu > den) throw new Exception("Điểm từ không được lớn hơn điểm đến!");
        return dal.TimKiem(tuKhoa?.Trim(), khoaId, tu, den, gomChuaCoDiem);
    }

    // Id = 0 thì thêm mới, ngược lại cập nhật (không đổi Mã SV)
    public void Luu(int id, string maSV, string hoTen, DateTime ngaySinh, string gioiTinh, string diemText)
    {
        maSV = maSV.Trim();
        hoTen = hoTen.Trim();
        if (maSV == "" || hoTen == "") throw new Exception("Vui lòng nhập đầy đủ Mã SV và Họ tên!");

        double? diem = null;
        if (!string.IsNullOrWhiteSpace(diemText))
        {
            if (!double.TryParse(diemText, out var d) || d < 0 || d > 10)
                throw new Exception("Điểm TB phải là số từ 0 đến 10!");
            diem = d;
        }

        var sv = new SinhVien { Id = id, MaSV = maSV, HoTen = hoTen, NgaySinh = ngaySinh, GioiTinh = gioiTinh, DiemTB = diem };
        if (id != 0) dal.CapNhat(sv);
        else if (dal.KiemTraTrungMa(maSV)) throw new Exception("Mã SV đã tồn tại!");
        else dal.ThemMoi(sv);
    }

    public void DangKy(int sinhVienId, int chuyenNganhId)
    {
        if (sinhVienId <= 0 || chuyenNganhId <= 0) throw new Exception("Vui lòng chọn sinh viên và chuyên ngành!");
        dal.DangKy(sinhVienId, chuyenNganhId);
    }

    public void Xoa(int id) => dal.Xoa(id);
}