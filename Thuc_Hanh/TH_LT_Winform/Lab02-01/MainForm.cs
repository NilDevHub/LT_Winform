namespace Lab02_01
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnCong_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSo1.Text, out int a) || !int.TryParse(txtSo2.Text, out int b))
            {
                MessageBox.Show("Vui lòng nhập số nguyên");
                return;
            }

            int ketQua = a + b;

            lblKetQua.Text = "Kết quả: " + a + " + " + b + " = " + ketQua;
            lstLichSu.Items.Add(a + " + " + b + " = " + ketQua);
        }

        private void btnTru_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSo1.Text, out int a) || !int.TryParse(txtSo2.Text, out int b))
            {
                MessageBox.Show("Vui lòng nhập số nguyên");
                return;
            }

            int ketQua = a - b;

            lblKetQua.Text = "Kết quả: " + a + " - " + b + " = " + ketQua;
            lstLichSu.Items.Add(a + " - " + b + " = " + ketQua);
        }

        private void btnNhan_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSo1.Text, out int a) || !int.TryParse(txtSo2.Text, out int b))
            {
                MessageBox.Show("Vui lòng nhập số nguyên");
                return;
            }

            int ketQua = a * b;

            lblKetQua.Text = "Kết quả: " + a + " x " + b + " = " + ketQua;
            lstLichSu.Items.Add(a + " x " + b + " = " + ketQua);
        }

        private void btnChia_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSo1.Text, out int a) || !int.TryParse(txtSo2.Text, out int b))
            {
                MessageBox.Show("Vui lòng nhập số nguyên");
                return;
            }

            if (b == 0)
            {
                MessageBox.Show("Mẫu không bằng 0, vui lòng nhập số khác");
                return;
            }

            int ketQua = a / b;

            lblKetQua.Text = "Kết quả: " + a + " / " + b + " = " + ketQua;
            lstLichSu.Items.Add(a + " / " + b + " = " + ketQua);
        }

        private void btnXoaLichSu_Click(object sender, EventArgs e)
        {
            if(lstLichSu.Items.Count == 0)
            {
                MessageBox.Show("Lịch sử rỗng");
            }
            else
            {
                DialogResult kq = MessageBox.Show($"Xác nhập xoá lịch sử", "Xác nhận xoá", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (kq == DialogResult.Yes)
                {
                    lstLichSu.Items.Clear();
                    return;
                }
            }
        }
    }
}
