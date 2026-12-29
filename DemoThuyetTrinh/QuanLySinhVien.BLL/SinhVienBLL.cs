using QuanLySinhVien.DAL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.BLL;

public class SinhVienBLL
{
    private readonly SinhVienDAL dal = new();

    // Lấy danh sách sinh viên từ DAL.
    public List<SinhVien> LayDanhSach() => dal.LayDanhSach();

    // Kiểm tra dữ liệu trước khi thêm hoặc cập nhật sinh viên.
    public void Luu(int id, string maSV, string hoTen, DateTime ngaySinh, string gioiTinh, string diemText)
    {
        maSV = maSV.Trim();
        hoTen = hoTen.Trim();
        if (maSV == "" || hoTen == "")
            throw new Exception("Vui lòng nhập đầy đủ Mã SV và Họ tên!");

        double? diem = null;
        if (!string.IsNullOrWhiteSpace(diemText))
        {
            if (!double.TryParse(diemText, out var d) || !double.IsFinite(d) || d < 0 || d > 10)
                throw new Exception("Điểm TB phải là số từ 0 đến 10!");
            diem = d;
        }

        var sv = new SinhVien { Id = id, MaSV = maSV, HoTen = hoTen, NgaySinh = ngaySinh, GioiTinh = gioiTinh, DiemTB = diem };
        if (id != 0) dal.CapNhat(sv);
        else if (dal.KiemTraTrungMa(maSV)) throw new Exception("Mã SV đã tồn tại!");
        else dal.ThemMoi(sv);
    }

    // Xóa sinh viên theo Id.
    public void Xoa(int id) => dal.Xoa(id);
}
