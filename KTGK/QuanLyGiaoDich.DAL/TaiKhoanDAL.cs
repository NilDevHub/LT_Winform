using QuanLyGiaoDich.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyGiaoDich.DAL
{
    public class TaiKhoanDAL
    {
        public List<TaiKhoan> LayTatCa()
        {
            using var db = new QLTKContext();
            return db.TaiKhoans.ToList();
        }

        public decimal LaySoDuDauKy(string stk)
        {
            using var db = new QLTKContext();
            TaiKhoan tk = db.TaiKhoans.Find(stk);
            return tk.SoDuDauKy;
        }
    }
}
