using System.ComponentModel;

namespace Lab03_02
{
    public partial class FormDanhSachSinhVien : Form
    {
        BindingList<SinhVien> ds = new BindingList<SinhVien>();

        public FormDanhSachSinhVien()
        {
            InitializeComponent();
            dgvSinhVien.DataSource = ds;
        }

        private bool TrungMaSV(string maSV)
        {
            foreach (SinhVien sv in ds)
            {
                if (sv.MaSV == maSV)
                    return true;
            }

            return false;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            FormChiTietSinhVien form = new FormChiTietSinhVien();

            if (form.ShowDialog() == DialogResult.OK)
            {
                if (TrungMaSV(form.sv.MaSV))
                {
                    MessageBox.Show("Mã sinh viên đã tồn tại.");
                    return;
                }

                ds.Add(form.sv);
                lblTongSV.Text = "Tổng số sinh viên: " + ds.Count;
                MessageBox.Show("Thêm sinh viên thành công.");
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần cập nhật.");
                return;
            }

            SinhVien sv = (SinhVien)dgvSinhVien.CurrentRow.DataBoundItem;

            FormChiTietSinhVien form = new FormChiTietSinhVien();
            form.HienThiSinhVien(sv);

            if (form.ShowDialog() == DialogResult.OK)
            {
                dgvSinhVien.Refresh();
                MessageBox.Show("Cập nhật sinh viên thành công.");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa.");
                return;
            }

            SinhVien sv = (SinhVien)dgvSinhVien.CurrentRow.DataBoundItem;

            if (MessageBox.Show("Bạn có chắc muốn xóa sinh viên này?",
                "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                ds.Remove(sv);
                lblTongSV.Text = "Tổng số sinh viên: " + ds.Count;
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            dgvSinhVien.ClearSelection();
        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            dgvSinhVien.Rows[e.RowIndex].Selected = true;
        }
    }
}
