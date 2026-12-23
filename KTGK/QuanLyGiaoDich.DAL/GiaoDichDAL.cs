using QuanLyGiaoDich.DAL;
using QuanLyGiaoDich.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyGiaoDich.DAL
{
    public class GiaoDichDAL
    {
        public List<GiaoDich> LayTatCa()
        {
            using var db = new QLTKContext();
            return db.GiaoDiches.ToList();
        }

        public int TongSoTien(string stk)
        {
            int tong = 0;
            using var db = new QLTKContext();
            foreach (GiaoDich g in db.GiaoDiches)
            {
                if (g.STK == stk)
                {
                    tong += g.SoTien;
                }
            }
            return tong;
        }

        public void Them(GiaoDich gd)
        {
            using var db = new QLTKContext();
            db.GiaoDiches.Add(gd);
            db.SaveChanges();
        }

        public List<GiaoDich> LayTheoTaiKhoan(string stk)
        {
            List<GiaoDich> ketQua = new List<GiaoDich>();
            using var db = new QLTKContext();
            foreach (GiaoDich g in db.GiaoDiches)
            {
                if (g.STK == stk)
                {
                    ketQua.Add(g);
                }
            }
            return ketQua;
        }
    }
}
