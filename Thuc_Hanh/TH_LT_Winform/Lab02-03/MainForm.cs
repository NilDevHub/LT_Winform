using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace Lab02_03
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        int kichThuocGhe = 40, khoangCach = 2;

        const int giaVe = 80000;

        Color MAU_TRONG = Color.White;
        Color MAU_DANG_CHON = Color.Yellow;
        Color MAU_DA_BAN = Color.Red;

        private string InGheDangChon()
        {
            string ghe = "";

            foreach (Control c in pnlSoDoGhe.Controls)
            {
                if (c is Button b && (string)b.Tag == "DangChon")
                {
                    if (ghe != "")
                    {
                        ghe += ", ";
                    }
                    ghe += $"{b.Text} ";
                }
            }

            if (ghe == "")
            {
                return "(chưa chọn ghế nào)";
            }

            return ghe;
        }

        private int DemGheDangChon()
        {
            int dem = 0;

            foreach (Control c in pnlSoDoGhe.Controls)
            {
                if (c is Button b && (string)b.Tag == "DangChon")
                {
                    dem++;
                }
            }

            return dem;
        }

        private void TongTien(int soGhe)
        {
            lblTongTien.Text = $"{giaVe * soGhe:N0}đ";
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            for (int hang = 0; hang < 5; hang++)
            {
                for (int cot = 0; cot < 8; cot++)
                {
                    Button btnGhe = new Button();
                    btnGhe.Text = $"{(char)('A' + hang)}{cot + 1}"; // A1, A2 ... E8 
                    btnGhe.Size = new Size(kichThuocGhe, kichThuocGhe - 8);
                    btnGhe.Location = new Point(
                        cot * (kichThuocGhe + khoangCach),
                        hang * (kichThuocGhe - 8 + khoangCach));
                    btnGhe.FlatStyle = FlatStyle.Flat;
                    btnGhe.BackColor = MAU_TRONG;
                    btnGhe.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
                    btnGhe.Tag = "Trong";   // trạng thái: Trong / DangChon / DaBan 
                    btnGhe.Click += btnGhe_Click;
                    pnlSoDoGhe.Controls.Add(btnGhe);
                }
            }
        }

        private void btnGhe_Click(object sender, EventArgs e)
        {
            Button btnGhe = (Button)sender;
            string trangThai = (string)btnGhe.Tag;

            if (trangThai == "DaBan")
            {
                return;
            }
            if (trangThai == "Trong")
            {
                if (DemGheDangChon() >= 8)
                {
                    MessageBox.Show("Mỗi lượt tối đa 8 ghế", "Vượt giới hạn",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                btnGhe.Tag = "DangChon";
                btnGhe.BackColor = MAU_DANG_CHON;
            }
            else
            {
                btnGhe.Tag = "Trong";
                btnGhe.BackColor = MAU_TRONG;
            }

            TongTien(DemGheDangChon());
            lblGheDaChon.Text = InGheDangChon();
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (DemGheDangChon() == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 ghế", "Chưa chọn ghế", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                DialogResult kq = MessageBox.Show($"Xác nhận đặt {DemGheDangChon()} ghế: {InGheDangChon()}\nTổng tiền: {lblTongTien.Text}", "Xác nhận đặt vé", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (kq == DialogResult.Yes)
                {
                    foreach (Control c in pnlSoDoGhe.Controls)
                    {
                        if (c is Button b && (string)b.Tag == "DangChon")
                        {
                            b.Tag = "DaBan";
                            b.BackColor = MAU_DA_BAN;
                        }
                    }
                    MessageBox.Show("Đặt vé thành công! Chúc bạn xem phim vui vẻ", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }

                TongTien(DemGheDangChon());
                lblGheDaChon.Text = InGheDangChon();
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            foreach (Control c in pnlSoDoGhe.Controls)
            {
                if (c is Button b && (string)b.Tag == "DangChon")
                {
                    b.Tag = "Trong";
                    b.BackColor = MAU_TRONG;
                }
            }
        }

        int phimTruoc = -1;
        bool dangHoanTac = false;

        private void cboPhim_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangHoanTac)
            {
                return;
            }
            if (DemGheDangChon() != 0)
            {
                DialogResult kq = MessageBox.Show($"Bạn còn ghế đang chọn, xác nhận đổi sang phim khác?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if(kq == DialogResult.Yes)
                {
                    foreach (Control c in pnlSoDoGhe.Controls)
                    {
                        c.Tag = "Trong";
                        c.BackColor = MAU_TRONG;
                    }
                    TongTien(DemGheDangChon());
                    lblGheDaChon.Text = InGheDangChon();
                    phimTruoc = cboPhim.SelectedIndex;
                }
                else
                {
                    dangHoanTac = true;
                    cboPhim.SelectedIndex = phimTruoc;
                    dangHoanTac = false;
                }
                return;
            }
            foreach (Control c in pnlSoDoGhe.Controls)
            {
                c.Tag = "Trong";
                c.BackColor = MAU_TRONG;
            }
            phimTruoc = cboPhim.SelectedIndex;
        }
    }
}
