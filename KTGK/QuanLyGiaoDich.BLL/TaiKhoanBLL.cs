using QuanLyGiaoDich.DAL;
using QuanLyGiaoDich.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyGiaoDich.BLL
{
    public class TaiKhoanBLL
    {
        private readonly TaiKhoanDAL dal = new TaiKhoanDAL();

        public List<string> LayDanhSachSTK()
        {
            List<string> ketQua = new List<string>();
            foreach (var tk in dal.LayTatCa())
            {
                ketQua.Add(tk.STK);
            }
            return ketQua;
        }

        public List<string> LayDanhSachSoDuCuoiKy()
        {
            GiaoDichBLL gdBLL = new GiaoDichBLL();
            List<string> ketQua = new List<string>();
            int stt = 1;

            foreach (TaiKhoan tk in dal.LayTatCa())
            {
                decimal soDu = gdBLL.TinhSoDuCuoiKy(tk.STK);
                ketQua.Add(stt + ". TK " + tk.STK + " - SDCK: " + soDu);
                stt++;
            }
            return ketQua;
        }

        public string LayTenNH(string stk)
        {
            foreach (TaiKhoan tk in dal.LayTatCa())
            {
                if (tk.STK == stk)
                {
                    return tk.TenNH;
                }
            }
            return "";
        }
    }
}
