using QuanLySinhVien.BLL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.GUI
{
    public partial class FormQuanLySinhVien : Form
    {
        private readonly KhoaBLL khoaBLL = new();
        private readonly SinhVienBLL sinhVienBLL = new();
        private int? idDangSua;

        public FormQuanLySinhVien()
        {
            InitializeComponent();
        }

        private void LoadKhoa()
        {
            cboKhoa.DataSource = khoaBLL.LayDanhSach();
            cboKhoa.DisplayMember = nameof(Khoa.TenKhoa);
            cboKhoa.ValueMember = nameof(Khoa.Id);
        }

        private void LoadSinhVien()
        {
            var ds = sinhVienBLL.LayDanhSach();

            dgvSinhVien.Rows.Clear();
            foreach (var sv in ds)
            {
                dgvSinhVien.Rows.Add(sv.Id, sv.MaSV, sv.HoTen, sv.NgaySinh.ToString("dd/MM/yyyy"),
                    sv.GioiTinh, sv.TenKhoa, sv.DiemTB?.ToString() ?? "");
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

        private bool KiemTraNhap()
        {
            if (string.IsNullOrWhiteSpace(txtMaSV.Text) || string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Nhập đủ Mã SV và Họ tên!");
                return false;
            }
            return true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraNhap()) return;

            try
            {
                sinhVienBLL.Luu(0, txtMaSV.Text, txtHoTen.Text, dtpNgaySinh.Value,
                    rdoNam.Checked ? "Nam" : "Nữ", txtDiemTB.Text);
                LoadSinhVien();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (idDangSua == null) { MessageBox.Show("Chọn một sinh viên trước!"); return; }
            if (!KiemTraNhap()) return;

            try
            {
                sinhVienBLL.Luu(idDangSua.Value, txtMaSV.Text, txtHoTen.Text, dtpNgaySinh.Value,
                    rdoNam.Checked ? "Nam" : "Nữ", txtDiemTB.Text);
                LoadSinhVien();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (idDangSua == null) { MessageBox.Show("Chọn một sinh viên trước!"); return; }
            if (MessageBox.Show("Xóa sinh viên này?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {
                sinhVienBLL.Xoa(idDangSua.Value);
                LoadSinhVien();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void btnThemKhoa_Click(object sender, EventArgs e)
        {
            using var formThem = new FormThemKhoa();
            if (formThem.ShowDialog() != DialogResult.OK) return;

            try
            {
                khoaBLL.ThemMoi(formThem.TenKhoaMoi);
                LoadKhoa();
                MessageBox.Show("Thêm khoa mới thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            idDangSua = Convert.ToInt32(dgvSinhVien.Rows[e.RowIndex].Cells[0].Value);
            var sv = sinhVienBLL.LayDanhSach().FirstOrDefault(item => item.Id == idDangSua.Value);
            if (sv == null) return;

            txtMaSV.Text = sv.MaSV;
            txtHoTen.Text = sv.HoTen;
            dtpNgaySinh.Value = sv.NgaySinh;
            rdoNam.Checked = sv.GioiTinh == "Nam";
            rdoNu.Checked = sv.GioiTinh == "Nữ";
            if (sv.ChuyenNganh?.KhoaId is int khoaId)
                cboKhoa.SelectedValue = khoaId;
            txtDiemTB.Text = sv.DiemTB?.ToString() ?? "";
            txtMaSV.Enabled = false;
        }

        private void dgvSinhVien_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int id = Convert.ToInt32(dgvSinhVien.Rows[e.RowIndex].Cells[0].Value);
            var sv = sinhVienBLL.LayDanhSach().FirstOrDefault(item => item.Id == id);
            if (sv == null) return;

            using var form = new ThongTinSinhVien(sv);
            form.ShowDialog(this);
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

        private void mnuDangKiChuyenNganh_Click(object sender, EventArgs e)
        {
            using var form = new FormDangKyChuyenNganh();
            form.ShowDialog(this);
            FormQuanLySinhVien_Load(sender, e);   // reload the student list
        }

        private void mnuQuanLyChuyenNganh_Click(object sender, EventArgs e)
        {
            using var form = new FormQuanLyChuyenNganh();
            form.ShowDialog(this);
            FormQuanLySinhVien_Load(sender, e);
        }
    }
}
