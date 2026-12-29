using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLySinhVien.DAL.Models
{
    public class SinhVien
    {
        public int Id { get; set; }
        public string MaSV { get; set; } = "";
        public string HoTen { get; set; } = "";
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; } = "";
        public double? DiemTB { get; set; }

        public int? ChuyenNganhId { get; set; }
        public ChuyenNganh? ChuyenNganh { get; set; }

        public string TenKhoa => ChuyenNganh?.Khoa?.TenKhoa ?? "";
    }
}
