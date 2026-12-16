using QuanLySinhVien.BLL;

namespace QuanLySinhVien.GUI
{
    public partial class FormChinh : Form
    {
        private readonly SinhVienBLL sinhVienBLL = new SinhVienBLL();
        private int sinhVienDangChonId;

        public FormChinh()
        {
            InitializeComponent();
        }

        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblMaSV = new Label();
            txtMaSV = new TextBox();
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            lblNgaySinh = new Label();
            dtpNgaySinh = new DateTimePicker();
            lblGioiTinh = new Label();
            rdoNam = new RadioButton();
            rdoNu = new RadioButton();
            lblDiemTB = new Label();
            txtDiemTB = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            btnTraCuu = new Button();
            dgvSinhVien = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();
            // 
            // lblMaSV
            // 
            lblMaSV.AutoSize = true;
            lblMaSV.Location = new Point(20, 23);
            lblMaSV.Name = "lblMaSV";
            lblMaSV.Size = new Size(41, 15);
            lblMaSV.TabIndex = 0;
            lblMaSV.Text = "Mã SV:";
            // 
            // txtMaSV
            // 
            txtMaSV.Location = new Point(110, 20);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(200, 27);
            txtMaSV.TabIndex = 1;
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(340, 23);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(48, 15);
            lblHoTen.TabIndex = 0;
            lblHoTen.Text = "Họ tên:";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(430, 20);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(250, 27);
            txtHoTen.TabIndex = 2;
            // 
            // lblNgaySinh
            // 
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Location = new Point(20, 63);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(61, 15);
            lblNgaySinh.TabIndex = 0;
            lblNgaySinh.Text = "Ngày sinh:";
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(110, 60);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(200, 27);
            dtpNgaySinh.TabIndex = 3;
            // 
            // lblGioiTinh
            // 
            lblGioiTinh.AutoSize = true;
            lblGioiTinh.Location = new Point(340, 63);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Size = new Size(55, 15);
            lblGioiTinh.TabIndex = 0;
            lblGioiTinh.Text = "Giới tính:";
            // 
            // rdoNam
            // 
            rdoNam.AutoSize = true;
            rdoNam.Checked = true;
            rdoNam.Location = new Point(430, 61);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(49, 19);
            rdoNam.TabIndex = 4;
            rdoNam.TabStop = true;
            rdoNam.Text = "Nam";
            rdoNam.UseVisualStyleBackColor = true;
            // 
            // rdoNu
            // 
            rdoNu.AutoSize = true;
            rdoNu.Location = new Point(500, 61);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(39, 19);
            rdoNu.TabIndex = 5;
            rdoNu.Text = "Nữ";
            rdoNu.UseVisualStyleBackColor = true;
            // 
            // lblDiemTB
            // 
            lblDiemTB.AutoSize = true;
            lblDiemTB.Location = new Point(20, 103);
            lblDiemTB.Name = "lblDiemTB";
            lblDiemTB.Size = new Size(54, 15);
            lblDiemTB.TabIndex = 0;
            lblDiemTB.Text = "Điểm TB:";
            // 
            // txtDiemTB
            // 
            txtDiemTB.Location = new Point(110, 100);
            txtDiemTB.Name = "txtDiemTB";
            txtDiemTB.Size = new Size(200, 27);
            txtDiemTB.TabIndex = 6;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(20, 145);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(100, 32);
            btnThem.TabIndex = 7;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(130, 145);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(100, 32);
            btnSua.TabIndex = 8;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(240, 145);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(100, 32);
            btnXoa.TabIndex = 9;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(350, 145);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(100, 32);
            btnLamMoi.TabIndex = 10;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnTraCuu
            // 
            btnTraCuu.Location = new Point(460, 145);
            btnTraCuu.Name = "btnTraCuu";
            btnTraCuu.Size = new Size(100, 32);
            btnTraCuu.TabIndex = 11;
            btnTraCuu.Text = "Tra cứu";
            btnTraCuu.UseVisualStyleBackColor = true;
            btnTraCuu.Click += btnTraCuu_Click;
            // 
            // dgvSinhVien
            // 
            dgvSinhVien.AllowUserToAddRows = false;
            dgvSinhVien.AllowUserToDeleteRows = false;
            dgvSinhVien.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSinhVien.Location = new Point(20, 195);
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.RowHeadersWidth = 51;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.Size = new Size(760, 255);
            dgvSinhVien.TabIndex = 12;
            dgvSinhVien.CellClick += dgvSinhVien_CellClick;
            // 
            // FormChinh
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 470);
            Controls.Add(dgvSinhVien);
            Controls.Add(btnTraCuu);
            Controls.Add(btnLamMoi);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(txtDiemTB);
            Controls.Add(lblDiemTB);
            Controls.Add(rdoNu);
            Controls.Add(rdoNam);
            Controls.Add(lblGioiTinh);
            Controls.Add(dtpNgaySinh);
            Controls.Add(lblNgaySinh);
            Controls.Add(txtHoTen);
            Controls.Add(lblHoTen);
            Controls.Add(txtMaSV);
            Controls.Add(lblMaSV);
            Name = "FormChinh";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý sinh viên";
            Load += FormChinh_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private void FormChinh_Load(object? sender, EventArgs e)
        {
            TaiDanhSach();
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            try
            {
                sinhVienBLL.ThemMoi(txtMaSV.Text, txtHoTen.Text,
                    dtpNgaySinh.Value, rdoNam.Checked ? "Nam" : "Nữ", txtDiemTB.Text);
                TaiDanhSach();
                LamMoiNhapLieu();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object? sender, EventArgs e)
        {
            if (sinhVienDangChonId == 0)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                sinhVienBLL.CapNhat(sinhVienDangChonId, txtMaSV.Text, txtHoTen.Text,
                    dtpNgaySinh.Value, rdoNam.Checked ? "Nam" : "Nữ", txtDiemTB.Text);
                TaiDanhSach();
                LamMoiNhapLieu();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (sinhVienDangChonId == 0)
                return;

            if (MessageBox.Show("Bạn có chắc muốn xóa sinh viên đã chọn?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                sinhVienBLL.Xoa(sinhVienDangChonId);
                TaiDanhSach();
                LamMoiNhapLieu();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object? sender, EventArgs e)
        {
            LamMoiNhapLieu();
        }

        private void btnTraCuu_Click(object? sender, EventArgs e)
        {
            using var formTraCuu = new FormTimKiemSinhVien();
            formTraCuu.ShowDialog(this);
        }

        private void dgvSinhVien_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvSinhVien.Rows[e.RowIndex].DataBoundItem is not QuanLySinhVien.DAL.Models.SinhVien sinhVien)
                return;

            sinhVienDangChonId = sinhVien.Id;
            txtMaSV.Text = sinhVien.MaSV;
            txtHoTen.Text = sinhVien.HoTen;
            dtpNgaySinh.Value = sinhVien.NgaySinh;
            rdoNam.Checked = sinhVien.GioiTinh == "Nam";
            rdoNu.Checked = !rdoNam.Checked;
            txtDiemTB.Text = sinhVien.DiemTB?.ToString() ?? "";
        }

        private void TaiDanhSach()
        {
            dgvSinhVien.DataSource = sinhVienBLL.LayDanhSach();
        }

        private void LamMoiNhapLieu()
        {
            sinhVienDangChonId = 0;
            txtMaSV.Clear();
            txtHoTen.Clear();
            dtpNgaySinh.Value = DateTime.Today;
            rdoNam.Checked = true;
            txtDiemTB.Clear();
            txtMaSV.Focus();
        }

        private Label lblMaSV;
        private TextBox txtMaSV;
        private Label lblHoTen;
        private TextBox txtHoTen;
        private Label lblNgaySinh;
        private DateTimePicker dtpNgaySinh;
        private Label lblGioiTinh;
        private RadioButton rdoNam;
        private RadioButton rdoNu;
        private Label lblDiemTB;
        private TextBox txtDiemTB;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Button btnTraCuu;
        private DataGridView dgvSinhVien;
    }
}
