using QuanLySinhVien.BLL;

namespace QuanLySinhVien.GUI
{
    public partial class FormQuanLyKhoa : Form
    {
        private readonly KhoaBLL khoaBLL = new();
        private int? idDangSua;

        public FormQuanLyKhoa()
        {
            InitializeComponent();
            label2.Visible = false;
            label3.Visible = false;
            numNamThanhLap.Visible = false;
            chkNamChuaRo.Visible = false;
            numTongGV.Visible = false;
            chkTongGVChuaRo.Visible = false;
            dgvKhoa.Columns[2].Visible = false;
            dgvKhoa.Columns[3].Visible = false;
            btnThem.Top = 90;
            btnSua.Top = 90;
            btnXoa.Top = 140;
            btnLamMoi.Top = 140;
        }

        private void FormQuanLyKhoa_Load(object sender, EventArgs e)
        {
            LoadKhoa();
            LamMoiForm();
        }

        private void chkNamChuaRo_CheckedChanged(object sender, EventArgs e)
        {
            numNamThanhLap.Enabled = !chkNamChuaRo.Checked;
        }

        private void chkTongGVChuaRo_CheckedChanged(object sender, EventArgs e)
        {
            numTongGV.Enabled = !chkTongGVChuaRo.Checked;
        }

        private void LoadKhoa()
        {
            var ds = khoaBLL.LayDanhSach();

            dgvKhoa.Rows.Clear();
            foreach (var khoa in ds)
                dgvKhoa.Rows.Add(khoa.Id, khoa.TenKhoa);

            lblTongKhoa.Text = "Tổng số Khoa: " + ds.Count;
        }

        private void LamMoiForm()
        {
            txtTenKhoa.Clear();
            idDangSua = null;
            dgvKhoa.ClearSelection();
        }

        private bool KiemTraNhap()
        {
            if (string.IsNullOrWhiteSpace(txtTenKhoa.Text))
            {
                MessageBox.Show("Nhập tên khoa!");
                return false;
            }
            return true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraNhap()) return;

            try
            {
                khoaBLL.ThemMoi(txtTenKhoa.Text);
                LoadKhoa();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (idDangSua == null) { MessageBox.Show("Chọn một khoa trước!"); return; }
            if (!KiemTraNhap()) return;

            try
            {
                khoaBLL.CapNhat(idDangSua.Value, txtTenKhoa.Text);
                LoadKhoa();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (idDangSua == null) { MessageBox.Show("Chọn một khoa trước!"); return; }
            if (MessageBox.Show("Xóa khoa này?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {
                khoaBLL.Xoa(idDangSua.Value);
                LoadKhoa();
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

        private void dgvKhoa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvKhoa.Rows[e.RowIndex];
            idDangSua = Convert.ToInt32(row.Cells[0].Value);
            txtTenKhoa.Text = row.Cells[1].Value?.ToString() ?? "";
        }
    }
}
