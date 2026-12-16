using QuanLySinhVien.BLL;

namespace QuanLySinhVien.GUI
{
    public partial class FormTimKiemSinhVien : Form
    {
        private readonly SinhVienBLL sinhVienBLL = new SinhVienBLL();

        public FormTimKiemSinhVien()
        {
            InitializeComponent();
        }

        private void FormTimKiemSinhVien_Load(object? sender, EventArgs e)
        {
            TimKiem();
        }

        private void BoLoc_Changed(object? sender, EventArgs e)
        {
            TimKiem();
        }

        private void TimKiem()
        {
            try
            {
                var ketQua = sinhVienBLL.TimKiem(txtTuKhoa.Text,
                    (double)nudDiemTu.Value, (double)nudDiemDen.Value,
                    chkChuaCoDiem.Checked);

                dgvKetQua.DataSource = ketQua;
                lblKetQua.ForeColor = Color.FromArgb(21, 66, 160);
                lblKetQua.Text = $"Tìm thấy: {ketQua.Count} sinh viên";
            }
            catch (Exception ex)
            {
                // Tìm kiếm chạy mỗi lần đổi bộ lọc nên báo lỗi ngay trên nhãn,
                // không dùng MessageBox để tránh hiện liên tục.
                lblKetQua.ForeColor = Color.Red;
                lblKetQua.Text = ex.Message;
            }
        }

        private void btnXoaBoLoc_Click(object? sender, EventArgs e)
        {
            txtTuKhoa.Clear();
            nudDiemTu.Value = 0;
            nudDiemDen.Value = 10;
            chkChuaCoDiem.Checked = true;
            TimKiem();
        }
    }
}