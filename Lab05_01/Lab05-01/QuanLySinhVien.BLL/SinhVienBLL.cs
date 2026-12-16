using QuanLySinhVien.DAL;
using QuanLySinhVien.DAL.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace QuanLySinhVien.BLL
{
    public class SinhVienBLL
    {
        private readonly SinhVienDAL sinhVienDAL = new SinhVienDAL();

        public List<SinhVien> LayDanhSach()
        {
            return sinhVienDAL.LayDanhSach();
        }

        public SinhVien? LayTheoId(int id)
        {
            return sinhVienDAL.LayTheoId(id);
        }

        private void ValidateDuLieu(string maSV, string hoTen,
            string? diemTBText, out double? diemTB)
        {
            if (string.IsNullOrWhiteSpace(maSV))
                throw new Exception("Mã sinh viên không được để trống.");

            if (string.IsNullOrWhiteSpace(hoTen))
                throw new Exception("Họ tên không được để trống.");

            diemTB = null;
            if (!string.IsNullOrWhiteSpace(diemTBText))
            {
                // Cho phép nhập cả "7.5" lẫn "7,5"
                var text = diemTBText.Trim().Replace(',', '.');

                if (!double.TryParse(text, NumberStyles.Float,
                        CultureInfo.InvariantCulture, out double diem))
                    throw new Exception("Điểm trung bình phải là một số.");

                if (diem < 0 || diem > 10)
                    throw new Exception("Điểm trung bình phải nằm trong khoảng từ 0 đến 10.");

                diemTB = diem;
            }
        }

        public void ThemMoi(string maSV, string hoTen, DateTime ngaySinh,
            string gioiTinh, string? diemTBText)
        {
            ValidateDuLieu(maSV, hoTen, diemTBText, out double? diemTB);

            maSV = maSV.Trim();
            hoTen = hoTen.Trim();

            if (sinhVienDAL.KiemTraTrungMa(maSV))
                throw new Exception("Mã sinh viên đã tồn tại.");

            var sv = new SinhVien
            {
                MaSV = maSV,
                HoTen = hoTen,
                NgaySinh = ngaySinh,
                GioiTinh = gioiTinh,
                DiemTB = diemTB
            };
            sinhVienDAL.ThemMoi(sv);
        }

        public void CapNhat(int id, string maSVHienTai, string hoTen,
            DateTime ngaySinh, string gioiTinh, string? diemTBText)
        {
            ValidateDuLieu(maSVHienTai, hoTen, diemTBText, out double? diemTB);

            var sv = new SinhVien
            {
                Id = id,
                MaSV = maSVHienTai.Trim(),
                HoTen = hoTen.Trim(),
                NgaySinh = ngaySinh,
                GioiTinh = gioiTinh,
                DiemTB = diemTB
            };
            sinhVienDAL.CapNhat(sv);
        }

        public void Xoa(int id)
        {
            sinhVienDAL.Xoa(id);
        }

        public List<SinhVien> TimKiem(string? tuKhoaVanBan,
            double diemTu, double diemDen, bool baoGomChuaCoDiem)
        {
            if (diemTu > diemDen)
                throw new Exception("Điểm bắt đầu không được lớn hơn điểm kết thúc.");

            return sinhVienDAL.TimKiem(tuKhoaVanBan, diemTu, diemDen, baoGomChuaCoDiem);
        }
    }
}
