using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLySinhVien.DAL.Models
{
    public class ChuyenNganh
    {
        public int Id { get; set; }
        public string TenChuyenNganh { get; set; } = "";
        public int? KhoaId { get; set; }
        public Khoa? Khoa { get; set; }
    }
}
