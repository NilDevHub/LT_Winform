using QuanLyGiaoDich.DAL;
using QuanLyGiaoDich.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyGiaoDich.BLL
{
    public class GiaoDichHienThi
    {
        public int Id { get; set; }
        public string LoaiGD { get; set; }
        public int SoTien { get; set; }
        public string NoiDung { get; set; }
        public string STK { get; set; }
    }

    public class GiaoDichSaoKe
    {
        public int Id { get; set; }
        public int SoTien { get; set; }
        public string NoiDung { get; set; }
    }

    public class GiaoDichBLL
    {
        private readonly GiaoDichDAL dal = new GiaoDichDAL();
        private readonly TaiKhoanDAL tkDal = new TaiKhoanDAL();

        public List<GiaoDichHienThi> LayDanhSachHienThi()
        {
            List<GiaoDich> dsGiaoDich = dal.LayTatCa();
            List<GiaoDichHienThi> ketQua = new List<GiaoDichHienThi>();

            foreach (GiaoDich g in dsGiaoDich)
            {
                GiaoDichHienThi hienThi = new GiaoDichHienThi();
                hienThi.Id = g.Id;
                hienThi.LoaiGD = g.SoTien > 0 ? "Nhận tiền" : "Rút tiền";
                hienThi.SoTien = Math.Abs(g.SoTien);
                hienThi.NoiDung = g.NoiDung;
                hienThi.STK = g.STK;
                ketQua.Add(hienThi);
            }

            return ketQua;
        }

        public decimal TinhSoDuCuoiKy(string stk)
        {
            decimal dauKy = tkDal.LaySoDuDauKy(stk);
            int tong = dal.TongSoTien(stk);
            return dauKy + tong;
        }

        public void ThemGiaoDich(string stk, bool laRut, string soTienText, string noiDung)
        {
            int soTien;
            if (!int.TryParse(soTienText, out soTien) || soTien < 1 || soTien > 100000000)
            {
                throw new Exception("Vui lòng nhập số tiền từ 1-100000000!");
            }

            if (laRut)
            {
                if (soTien > TinhSoDuCuoiKy(stk))
                {
                    throw new Exception("Tài khoản không đủ số tiền để rút!");
                }
                soTien = -soTien;
            }

            GiaoDich gd = new GiaoDich();
            gd.SoTien = soTien;
            gd.NoiDung = noiDung;
            gd.STK = stk;
            dal.Them(gd);
        }

        public List<GiaoDichHienThi> LayGiaoDichGuiTien()
        {
            List<GiaoDichHienThi> ketQua = new List<GiaoDichHienThi>();
            foreach (GiaoDichHienThi gd in LayDanhSachHienThi())
            {
                if (gd.LoaiGD == "Nhận tiền")
                {
                    ketQua.Add(gd);
                }
            }
            return ketQua;
        }

        public List<GiaoDichSaoKe> LaySaoKe(string stk)
        {
            List<GiaoDichSaoKe> ketQua = new List<GiaoDichSaoKe>();
            foreach (GiaoDich g in dal.LayTheoTaiKhoan(stk))
            {
                GiaoDichSaoKe sk = new GiaoDichSaoKe();
                sk.Id = g.Id;
                sk.SoTien = g.SoTien;
                sk.NoiDung = g.NoiDung;
                ketQua.Add(sk);
            }
            return ketQua;
        }
    }
}
