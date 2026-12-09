namespace Lab03_01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            Form2 frm = new Form2();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                dgvNV.Rows.Add(frm.txtMaNV.Text, frm.txtTenNV.Text, frm.txtLuongCB.Text);
            }

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvNV.CurrentRow == null)
            {
                MessageBox.Show("Chọn 1 dòng để sửa");
                return;
            }

            DataGridViewRow row = dgvNV.CurrentRow;

            Form2 frm = new Form2();
            frm.txtMaNV.Text = row.Cells[0].Value?.ToString();
            frm.txtTenNV.Text = row.Cells[1].Value?.ToString();
            frm.txtLuongCB.Text = row.Cells[2].Value?.ToString();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                row.Cells[0].Value = frm.txtMaNV.Text;
                row.Cells[1].Value = frm.txtTenNV.Text;
                row.Cells[2].Value = frm.txtLuongCB.Text;
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvNV.CurrentRow == null)
            {
                MessageBox.Show("Chọn 1 dòng để xoá");
                return;
            }

            if (MessageBox.Show("Xác nhận xoá", "Xác nhận",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                dgvNV.Rows.Remove(dgvNV.CurrentRow);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
