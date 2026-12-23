using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QuanLyGiaoDich.DAL.Models
{
    [Table("TaiKhoan")]
    public class TaiKhoan
    {
        [Key, MaxLength(10)]
        public string STK { get; set; }

        [Required, MaxLength(150)]
        public string TenNH { get; set; }

        [Column(TypeName = "decimal(18,0)")]
        public decimal SoDuDauKy { get; set; }

        public ICollection<GiaoDich> GiaoDiches { get; set; }
    }
}
