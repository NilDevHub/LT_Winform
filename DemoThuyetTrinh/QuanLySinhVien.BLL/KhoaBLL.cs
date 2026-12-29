using QuanLySinhVien.DAL;
using QuanLySinhVien.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLySinhVien.BLL
{
    public class KhoaBLL
    {
        private readonly KhoaDAL dal = new();

        public List<Khoa> LayDanhSach() => dal.LayDanhSach();

        public void ThemMoi(string tenKhoa)
        {
            tenKhoa = tenKhoa.Trim();
            if (tenKhoa == "")
                throw new Exception("Tên khoa không được trống!");
            if (dal.KiemTraTrungTen(tenKhoa))
                throw new Exception($"Khoa \"{tenKhoa}\" đã tồn tại!");
            dal.ThemMoi(new Khoa { TenKhoa = tenKhoa });
        }

        public void CapNhat(int id, string tenKhoa)
        {
            tenKhoa = tenKhoa.Trim();
            if (tenKhoa == "")
                throw new Exception("Tên khoa không được trống!");
            if (dal.LayDanhSach().Any(k => k.Id != id && k.TenKhoa == tenKhoa))
                throw new Exception($"Khoa \"{tenKhoa}\" đã tồn tại!");
            dal.CapNhat(new Khoa { Id = id, TenKhoa = tenKhoa });
        }

        public void Xoa(int id)
        {
            int soSV = dal.DemSoSinhVienThuocKhoa(id);
            if (soSV > 0)
                throw new Exception($"Không thể xóa: khoa này còn {soSV} sinh viên!");
            dal.Xoa(id);
        }
    }
}
