using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QuanLyGiaoDich.DAL.Models
{
    [Table("GiaoDich")]
    public class GiaoDich
    {
        public int Id { get; set; }

        [Required]
        public int SoTien { get; set; }

        [MaxLength(255)]
        public string NoiDung { get; set; }

        [Required, MaxLength(10)]
        public string STK { get; set; }
        
        [ForeignKey(nameof(STK))]
        public TaiKhoan TaiKhoan { get; set; }
    }
}
