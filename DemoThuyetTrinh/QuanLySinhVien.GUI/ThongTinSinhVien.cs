using QRCoder;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.GUI
{
    public partial class ThongTinSinhVien : Form
    {
        public ThongTinSinhVien(SinhVien sv)
        {
            InitializeComponent();
            HienThiThongTin(sv);
        }

        private void HienThiThongTin(SinhVien sv)
        {
            string nganhHoc = sv.ChuyenNganh?.TenChuyenNganh ?? "Chưa có";
            string khoa = string.IsNullOrEmpty(sv.TenKhoa) ? "Chưa có" : sv.TenKhoa;

            lblMaSV.Text = sv.MaSV;
            lblHoTen.Text = sv.HoTen;
            lblNgaySinh.Text = sv.NgaySinh.ToString("dd/MM/yyyy");
            lblGioiTinh.Text = sv.GioiTinh;
            lblDiemTB.Text = sv.DiemTB?.ToString() ?? "Chưa có";
            lblChuyenNganh.Text = nganhHoc;
            lblKhoa.Text = khoa;

            // Lưu thông tin vào mã QR (SinhVien chưa có thuộc tính Lop nên tạm dùng Khoa)
            string qrText = "Ma SV: " + sv.MaSV + "\n"
                          + "Ho Ten: " + sv.HoTen + "\n"
                          + "Nganh Hoc: " + nganhHoc + "\n"
                          + "Khoa: " + khoa;

            TaoQRCode(qrText);
        }

        private void TaoQRCode(string text)
        {
            using QRCodeGenerator qrGenerator = new QRCodeGenerator();
            using QRCodeData qrCodeData = qrGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);
            using QRCode qrCode = new QRCode(qrCodeData);
            picQRCode.Image = qrCode.GetGraphic(10);
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
