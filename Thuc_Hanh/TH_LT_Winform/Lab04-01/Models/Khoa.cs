using System;
using System.Collections.Generic;
using System.Text;

namespace Lab04_01.Models
{
    public class Khoa
    {
        public int Id { get; set; }
        public string TenKhoa { get; set; } = "";
        public int? NamThanhLap { get; set; }
        public int? TongSoGiangVien { get; set; }
    }
}
