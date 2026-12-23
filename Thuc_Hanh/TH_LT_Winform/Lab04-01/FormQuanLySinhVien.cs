using Lab04_01.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab04_01
{
    public partial class FormQuanLySinhVien : Form
    {
        private int? idDangSua = null;

        public FormQuanLySinhVien()
        {
            InitializeComponent();
        }

        private void LoadKhoa()
        {
            using var db = new QuanLySinhVienDbContext();
            cboKhoa.DataSource = db.Khoas.ToList();
            cboKhoa.DisplayMember = "TenKhoa";
            cboKhoa.ValueMember = "Id";
        }

        private void LoadSinhVien()
        {
            using var db = new QuanLySinhVienDbContext();
            var ds = db.SinhViens.Include(sv => sv.Khoa).ToList();

            dgvSinhVien.Rows.Clear();
            foreach (var sv in ds)
            {
                dgvSinhVien.Rows.Add(sv.Id, sv.MaSV, sv.HoTen, sv.NgaySinh.ToString("dd/MM/yyyy"),
                    sv.GioiTinh, sv.Khoa?.TenKhoa, sv.DiemTB);
            }
            lblTongSV.Text = "Tổng số sinh viên: " + ds.Count;
        }

        private void LamMoiForm()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            rdoNam.Checked = true;
            txtMaSV.Enabled = true;
            idDangSua = null;
            dgvSinhVien.ClearSelection();
        }

        private bool KiemTraNhap(out double? diem)
        {
            diem = null;
            if (txtMaSV.Text.Trim() == "" || txtHoTen.Text.Trim() == "")
            {
                MessageBox.Show("Nhập đủ Mã SV và Họ tên!");
                return false;
            }
            if (txtDiemTB.Text.Trim() != "")
            {
                if (!double.TryParse(txtDiemTB.Text, out double d) || d < 0 || d > 10)
                {
                    MessageBox.Show("Điểm phải là số từ 0 đến 10!");
                    return false;
                }
                diem = d;
            }
            return true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraNhap(out double? diem)) return;

            using var db = new QuanLySinhVienDbContext();
            if (db.SinhViens.Any(x => x.MaSV == txtMaSV.Text.Trim()))
            {
                MessageBox.Show("Mã SV đã tồn tại!");
                return;
            }

            db.SinhViens.Add(new SinhVien
            {
                MaSV = txtMaSV.Text.Trim(),
                HoTen = txtHoTen.Text.Trim(),
                NgaySinh = dtpNgaySinh.Value,
                GioiTinh = rdoNam.Checked ? "Nam" : "Nữ",
                DiemTB = diem,
                KhoaId = (int)cboKhoa.SelectedValue
            });
            db.SaveChanges();

            LoadSinhVien();
            LamMoiForm();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (idDangSua == null) { MessageBox.Show("Chọn một sinh viên trước!"); return; }
            if (!KiemTraNhap(out double? diem)) return;

            using var db = new QuanLySinhVienDbContext();
            var sv = db.SinhViens.Find(idDangSua.Value);
            sv.HoTen = txtHoTen.Text.Trim();
            sv.NgaySinh = dtpNgaySinh.Value;
            sv.GioiTinh = rdoNam.Checked ? "Nam" : "Nữ";
            sv.DiemTB = diem;
            sv.KhoaId = (int)cboKhoa.SelectedValue;
            db.SaveChanges();

            LoadSinhVien();
            LamMoiForm();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (idDangSua == null) { MessageBox.Show("Chọn một sinh viên trước!"); return; }
            if (MessageBox.Show("Xóa sinh viên này?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            using var db = new QuanLySinhVienDbContext();
            db.SinhViens.Remove(db.SinhViens.Find(idDangSua.Value));
            db.SaveChanges();

            LoadSinhVien();
            LamMoiForm();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void btnThemKhoa_Click(object sender, EventArgs e)
        {
            using var formThem = new FormThemKhoa();
            if (formThem.ShowDialog() == DialogResult.OK)
            {
                using var db = new QuanLySinhVienDbContext();
                if (db.Khoas.Any(k => k.TenKhoa == formThem.TenKhoaMoi))
                {
                    MessageBox.Show("Khoa này đã tồn tại!");
                    return;
                }

                db.Khoas.Add(new Khoa { TenKhoa = formThem.TenKhoaMoi });
                db.SaveChanges();

                LoadKhoa();
                MessageBox.Show("Thêm khoa mới thành công!");
            }
        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            idDangSua = (int)dgvSinhVien.Rows[e.RowIndex].Cells[0].Value;

            using var db = new QuanLySinhVienDbContext();
            var sv = db.SinhViens.Find(idDangSua.Value);

            txtMaSV.Text = sv.MaSV;
            txtHoTen.Text = sv.HoTen;
            dtpNgaySinh.Value = sv.NgaySinh;
            rdoNam.Checked = sv.GioiTinh == "Nam";
            rdoNu.Checked = sv.GioiTinh == "Nữ";
            cboKhoa.SelectedValue = sv.KhoaId;
            txtDiemTB.Text = sv.DiemTB?.ToString() ?? "";
            txtMaSV.Enabled = false;
        }

        private void FormQuanLySinhVien_Load(object sender, EventArgs e)
        {
            LoadKhoa();
            LoadSinhVien();
        }

        private void mnuQuanLyKhoa_Click(object sender, EventArgs e)
        {
            using var f = new FormQuanLyKhoa();
            f.ShowDialog();
            LoadKhoa();
        }

        private void mnuTimKiem_Click(object sender, EventArgs e)
        {
            using var f = new FormTimKiem();
            f.ShowDialog();
        }
    }
}
