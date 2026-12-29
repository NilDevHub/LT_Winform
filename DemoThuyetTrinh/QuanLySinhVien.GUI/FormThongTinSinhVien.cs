using QRCoder;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.GUI;

public partial class FormThongTinSinhVien : Form
{
    public FormThongTinSinhVien()
    {
        InitializeComponent();
    }

    public FormThongTinSinhVien(SinhVien sv) : this()
    {
        // Hiển thị thông tin sinh viên và tạo mã QR.
        string nganh = sv.ChuyenNganh?.TenChuyenNganh ?? "Chưa có";
        string khoa = string.IsNullOrEmpty(sv.TenKhoa) ? "Chưa có" : sv.TenKhoa;
        lblMaSV.Text = sv.MaSV;
        lblHoTen.Text = sv.HoTen;
        lblNgaySinh.Text = sv.NgaySinh.ToString("dd/MM/yyyy");
        lblGioiTinh.Text = sv.GioiTinh;
        lblDiemTB.Text = sv.DiemTB?.ToString() ?? "Chưa có";
        lblChuyenNganh.Text = nganh;
        lblKhoa.Text = khoa;

        // Tạo ảnh QR từ mã, họ tên, ngành học và khoa.
        string noiDung = "Mã SV: " + sv.MaSV + "\nHọ tên: " + sv.HoTen + "\nNgành học: " + nganh + "\nKhoa: " + khoa;
        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(noiDung, QRCodeGenerator.ECCLevel.Q);
        using var qr = new QRCode(data);
        picQRCode.Image = qr.GetGraphic(10);
    }

    // Giải phóng ảnh QR khi đóng cửa sổ.
    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        picQRCode.Image?.Dispose();
        picQRCode.Image = null;
        base.OnFormClosed(e);
    }

    private void btnDong_Click(object? sender, EventArgs e) => Close();
}
