using QuanLyGiaoDich.BLL;

namespace QuanLyGiaoDich.GUI
{
    public partial class frmQuanLyGiaoDich : Form
    {
        private readonly TaiKhoanBLL tkBLL = new TaiKhoanBLL();
        private readonly GiaoDichBLL gdBLL = new GiaoDichBLL();

        public frmQuanLyGiaoDich()
        {
            InitializeComponent();
        }
        private void LoadDanhSachGiaoDich()
        {
            dgvGiaoDich.DataSource = gdBLL.LayDanhSachHienThi();
        }

        private void XoaNhap()
        {
            cboSTK.SelectedIndex = 0;
            cboGD.SelectedIndex = 0;
            txtSoTien.Clear();
            txtNoiDung.Clear();
        }

        private void frmQuanLyGiaoDich_Load(object sender, EventArgs e)
        {
            cboGD.Items.Clear();
            cboGD.Items.Add("Nhận tiền");
            cboGD.Items.Add("Rút tiền");
            cboGD.SelectedIndex = 0;

            cboSTK.DataSource = tkBLL.LayDanhSachSTK();
            cboSTK.SelectedIndex = 0;

            LoadDanhSachGiaoDich();
        }

        private void dgvGiaoDich_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var gd = (GiaoDichHienThi)dgvGiaoDich.Rows[e.RowIndex].DataBoundItem;

            cboSTK.SelectedItem = gd.STK;
            cboGD.SelectedItem = gd.LoaiGD;
            txtSoTien.Text = gd.SoTien.ToString();
            txtNoiDung.Text = gd.NoiDung;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                gdBLL.ThemGiaoDich(
                    cboSTK.SelectedItem.ToString(),
                    cboGD.SelectedIndex == 1,
                    txtSoTien.Text,
                    txtNoiDung.Text);

                MessageBox.Show("Thêm mới giao dịch thành công!");
                LoadDanhSachGiaoDich();
                XoaNhap();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void mnuGiaoDichGuiTien_Click(object sender, EventArgs e)
        {
            dgvGiaoDich.DataSource = gdBLL.LayGiaoDichGuiTien();
        }

        private void mnuSoDuCuoiKy_Click(object sender, EventArgs e)
        {
            List<string> ds = tkBLL.LayDanhSachSoDuCuoiKy();
            MessageBox.Show("Số dư cuối kỳ:\n" + string.Join("\n", ds), "Số dư cuối kỳ");
        }

        private void mnuXuatBaoCao_Click(object sender, EventArgs e)
        {

        }
    }
}
