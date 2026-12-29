using QuanLySinhVien.BLL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.GUI
{
    public partial class FormTimKiem : Form
    {
        private readonly KhoaBLL khoaBLL = new();
        private readonly SinhVienBLL sinhVienBLL = new();

        public FormTimKiem()
        {
            InitializeComponent();
        }

        private void FormTimKiem_Load(object sender, EventArgs e)
        {
            var ds = new List<Khoa> { new() { Id = 0, TenKhoa = "-- Tất cả Khoa --" } };
            ds.AddRange(khoaBLL.LayDanhSach());

            cboKhoa.DataSource = ds;
            cboKhoa.DisplayMember = nameof(Khoa.TenKhoa);
            cboKhoa.ValueMember = nameof(Khoa.Id);
            cboKhoa.SelectedIndex = 0;

            TimKiem();
        }

        private void TimKiem()
        {
            if (cboKhoa.SelectedItem is not Khoa khoaChon) return;

            var ketQua = sinhVienBLL.TimKiem(
                txtTuKhoa.Text,
                khoaChon.Id == 0 ? null : khoaChon.Id,
                (double)numDiemTu.Value,
                (double)numDiemDen.Value,
                chkChuaCoDiem.Checked);

            dgvKetQua.Rows.Clear();
            foreach (var sv in ketQua)
            {
                dgvKetQua.Rows.Add(
                    sv.Id,
                    sv.MaSV,
                    sv.HoTen,
                    sv.NgaySinh.ToString("dd/MM/yyyy"),
                    sv.GioiTinh,
                    sv.DiemTB?.ToString() ?? "",
                    sv.TenKhoa);
            }
            lblKetQua.Text = "Tìm thấy: " + ketQua.Count + " sinh viên";
        }

        private void txtTuKhoa_TextChanged(object sender, EventArgs e) => TimKiem();

        private void cboKhoa_SelectedIndexChanged(object sender, EventArgs e) => TimKiem();

        private void numDiemTu_ValueChanged(object sender, EventArgs e) => TimKiem();

        private void numDiemDen_ValueChanged(object sender, EventArgs e) => TimKiem();

        private void chkChuaCoDiem_CheckedChanged(object sender, EventArgs e) => TimKiem();

        private void btnXoaBoLoc_Click(object sender, EventArgs e)
        {
            txtTuKhoa.Clear();
            cboKhoa.SelectedIndex = 0;
            numDiemTu.Value = 0;
            numDiemDen.Value = 10;
            chkChuaCoDiem.Checked = true;
        }
    }
}