using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLySinhVien.DAL.Models
{
    public class Khoa
    {
        public int Id { get; set; }
        public string TenKhoa { get; set; } = "";
        public int? NamThanhLap { get; set; }
        public int? TongSoGiangVien { get; set; }
        public List<ChuyenNganh> ChuyenNganhs { get; set; } = new();
    }
}
