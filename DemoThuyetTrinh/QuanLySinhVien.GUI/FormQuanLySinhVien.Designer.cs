namespace QuanLySinhVien.GUI
{
    partial class FormQuanLySinhVien
    {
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
            menuStrip1 = new MenuStrip();
            mnuTep = new ToolStripMenuItem();
            mnuDuLieu = new ToolStripMenuItem();
            mnuQuanLyKhoa = new ToolStripMenuItem();
            mnuTimKiem = new ToolStripMenuItem();
            lblTieuDe = new Label();
            grpThongTinSinhVien = new GroupBox();
            btnLamMoi = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            btnThemKhoa = new Button();
            cboKhoa = new ComboBox();
            rdoNu = new RadioButton();
            rdoNam = new RadioButton();
            dtpNgaySinh = new DateTimePicker();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            txtDiemTB = new TextBox();
            txtHoTen = new TextBox();
            txtMaSV = new TextBox();
            pnlTrangThai = new Panel();
            lblTongSV = new Label();
            lblTrangThai = new Label();
            dgvSinhVien = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colMaSV = new DataGridViewTextBoxColumn();
            colHoTen = new DataGridViewTextBoxColumn();
            colNgaySinh = new DataGridViewTextBoxColumn();
            colGioiTinh = new DataGridViewTextBoxColumn();
            colKhoa = new DataGridViewTextBoxColumn();
            colDiemTB = new DataGridViewTextBoxColumn();
            mnuQuanLyChuyenNganh = new ToolStripMenuItem();
            mnuDangKiChuyenNganh = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            grpThongTinSinhVien.SuspendLayout();
            pnlTrangThai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuTep, mnuDuLieu });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(984, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStripMain";
            // 
            // mnuTep
            // 
            mnuTep.Name = "mnuTep";
            mnuTep.Size = new Size(39, 20);
            mnuTep.Text = "Tệp";
            // 
            // mnuDuLieu
            // 
            mnuDuLieu.DropDownItems.AddRange(new ToolStripItem[] { mnuQuanLyKhoa, mnuTimKiem, mnuQuanLyChuyenNganh, mnuDangKiChuyenNganh });
            mnuDuLieu.Name = "mnuDuLieu";
            mnuDuLieu.Size = new Size(59, 20);
            mnuDuLieu.Text = "Dữ Liệu";
            // 
            // mnuQuanLyKhoa
            // 
            mnuQuanLyKhoa.Name = "mnuQuanLyKhoa";
            mnuQuanLyKhoa.ShortcutKeys = Keys.F1;
            mnuQuanLyKhoa.Size = new Size(194, 22);
            mnuQuanLyKhoa.Text = "Quản Lý Khoa";
            mnuQuanLyKhoa.Click += mnuQuanLyKhoa_Click;
            // 
            // mnuTimKiem
            // 
            mnuTimKiem.Name = "mnuTimKiem";
            mnuTimKiem.ShortcutKeys = Keys.Control | Keys.F;
            mnuTimKiem.Size = new Size(194, 22);
            mnuTimKiem.Text = "Tìm kiếm";
            mnuTimKiem.Click += mnuTimKiem_Click;
            // 
            // lblTieuDe
            // 
            lblTieuDe.BackColor = Color.LightSkyBlue;
            lblTieuDe.Dock = DockStyle.Top;
            lblTieuDe.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.ForeColor = Color.DarkBlue;
            lblTieuDe.Location = new Point(0, 24);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(984, 61);
            lblTieuDe.TabIndex = 1;
            lblTieuDe.Text = "QUẢN LÝ THÔNG TIN SINH VIÊN";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpThongTinSinhVien
            // 
            grpThongTinSinhVien.CausesValidation = false;
            grpThongTinSinhVien.Controls.Add(btnLamMoi);
            grpThongTinSinhVien.Controls.Add(btnXoa);
            grpThongTinSinhVien.Controls.Add(btnSua);
            grpThongTinSinhVien.Controls.Add(btnThem);
            grpThongTinSinhVien.Controls.Add(btnThemKhoa);
            grpThongTinSinhVien.Controls.Add(cboKhoa);
            grpThongTinSinhVien.Controls.Add(rdoNu);
            grpThongTinSinhVien.Controls.Add(rdoNam);
            grpThongTinSinhVien.Controls.Add(dtpNgaySinh);
            grpThongTinSinhVien.Controls.Add(label7);
            grpThongTinSinhVien.Controls.Add(label6);
            grpThongTinSinhVien.Controls.Add(label5);
            grpThongTinSinhVien.Controls.Add(label4);
            grpThongTinSinhVien.Controls.Add(label3);
            grpThongTinSinhVien.Controls.Add(label2);
            grpThongTinSinhVien.Controls.Add(txtDiemTB);
            grpThongTinSinhVien.Controls.Add(txtHoTen);
            grpThongTinSinhVien.Controls.Add(txtMaSV);
            grpThongTinSinhVien.Dock = DockStyle.Left;
            grpThongTinSinhVien.Location = new Point(0, 85);
            grpThongTinSinhVien.Name = "grpThongTinSinhVien";
            grpThongTinSinhVien.Size = new Size(230, 458);
            grpThongTinSinhVien.TabIndex = 2;
            grpThongTinSinhVien.TabStop = false;
            grpThongTinSinhVien.Text = "Thông tin sinh viên";
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.DarkGray;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(126, 378);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(98, 42);
            btnLamMoi.TabIndex = 5;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.Red;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(6, 378);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(98, 42);
            btnXoa.TabIndex = 5;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.DodgerBlue;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(126, 330);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(98, 42);
            btnSua.TabIndex = 5;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.LimeGreen;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(6, 330);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(98, 42);
            btnThem.TabIndex = 5;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnThemKhoa
            // 
            btnThemKhoa.BackColor = Color.Gold;
            btnThemKhoa.FlatStyle = FlatStyle.Flat;
            btnThemKhoa.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThemKhoa.Location = new Point(191, 213);
            btnThemKhoa.Name = "btnThemKhoa";
            btnThemKhoa.Size = new Size(33, 23);
            btnThemKhoa.TabIndex = 5;
            btnThemKhoa.Text = "+";
            btnThemKhoa.UseVisualStyleBackColor = false;
            btnThemKhoa.Click += btnThemKhoa_Click;
            // 
            // cboKhoa
            // 
            cboKhoa.FormattingEnabled = true;
            cboKhoa.Location = new Point(6, 213);
            cboKhoa.Name = "cboKhoa";
            cboKhoa.Size = new Size(179, 23);
            cboKhoa.TabIndex = 4;
            // 
            // rdoNu
            // 
            rdoNu.AutoSize = true;
            rdoNu.Location = new Point(63, 173);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(41, 19);
            rdoNu.TabIndex = 3;
            rdoNu.TabStop = true;
            rdoNu.Text = "Nữ";
            rdoNu.UseVisualStyleBackColor = true;
            // 
            // rdoNam
            // 
            rdoNam.AutoSize = true;
            rdoNam.Location = new Point(6, 173);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(51, 19);
            rdoNam.TabIndex = 3;
            rdoNam.TabStop = true;
            rdoNam.Text = "Nam";
            rdoNam.UseVisualStyleBackColor = true;
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(6, 129);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(218, 23);
            dtpNgaySinh.TabIndex = 2;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 283);
            label7.Name = "label7";
            label7.Size = new Size(55, 15);
            label7.TabIndex = 1;
            label7.Text = "Điểm TB:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 195);
            label6.Name = "label6";
            label6.Size = new Size(37, 15);
            label6.TabIndex = 1;
            label6.Text = "Khoa:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 155);
            label5.Name = "label5";
            label5.Size = new Size(55, 15);
            label5.TabIndex = 1;
            label5.Text = "Giới tính:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 111);
            label4.Name = "label4";
            label4.Size = new Size(63, 15);
            label4.TabIndex = 1;
            label4.Text = "Ngày sinh:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 67);
            label3.Name = "label3";
            label3.Size = new Size(48, 15);
            label3.TabIndex = 1;
            label3.Text = "Họ Tên:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 19);
            label2.Name = "label2";
            label2.Size = new Size(59, 15);
            label2.TabIndex = 1;
            label2.Text = "Mã Số SV:";
            // 
            // txtDiemTB
            // 
            txtDiemTB.Location = new Point(6, 301);
            txtDiemTB.Name = "txtDiemTB";
            txtDiemTB.Size = new Size(218, 23);
            txtDiemTB.TabIndex = 0;
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(6, 85);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(218, 23);
            txtHoTen.TabIndex = 0;
            // 
            // txtMaSV
            // 
            txtMaSV.Location = new Point(6, 41);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(218, 23);
            txtMaSV.TabIndex = 0;
            // 
            // pnlTrangThai
            // 
            pnlTrangThai.Controls.Add(lblTongSV);
            pnlTrangThai.Controls.Add(lblTrangThai);
            pnlTrangThai.Dock = DockStyle.Bottom;
            pnlTrangThai.Location = new Point(0, 543);
            pnlTrangThai.Name = "pnlTrangThai";
            pnlTrangThai.Size = new Size(984, 18);
            pnlTrangThai.TabIndex = 3;
            // 
            // lblTongSV
            // 
            lblTongSV.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTongSV.Location = new Point(668, 3);
            lblTongSV.Name = "lblTongSV";
            lblTongSV.Size = new Size(129, 13);
            lblTongSV.TabIndex = 0;
            lblTongSV.Text = "Tổng số sinh viên: ";
            lblTongSV.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTrangThai.Location = new Point(3, 3);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(54, 13);
            lblTrangThai.TabIndex = 0;
            lblTrangThai.Text = "Sẵn sàng";
            lblTrangThai.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvSinhVien
            // 
            dgvSinhVien.AllowUserToAddRows = false;
            dgvSinhVien.AllowUserToDeleteRows = false;
            dgvSinhVien.AllowUserToResizeColumns = false;
            dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSinhVien.Columns.AddRange(new DataGridViewColumn[] { colId, colMaSV, colHoTen, colNgaySinh, colGioiTinh, colKhoa, colDiemTB });
            dgvSinhVien.Dock = DockStyle.Fill;
            dgvSinhVien.Location = new Point(230, 85);
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.RowHeadersVisible = false;
            dgvSinhVien.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.Size = new Size(754, 458);
            dgvSinhVien.TabIndex = 4;
            dgvSinhVien.CellClick += dgvSinhVien_CellClick;
            dgvSinhVien.CellDoubleClick += dgvSinhVien_CellDoubleClick;
            // 
            // colId
            // 
            colId.HeaderText = "Id";
            colId.Name = "colId";
            // 
            // colMaSV
            // 
            colMaSV.HeaderText = "Mã SV";
            colMaSV.Name = "colMaSV";
            // 
            // colHoTen
            // 
            colHoTen.HeaderText = "Họ Tên";
            colHoTen.Name = "colHoTen";
            // 
            // colNgaySinh
            // 
            colNgaySinh.HeaderText = "Ngày Sinh";
            colNgaySinh.Name = "colNgaySinh";
            // 
            // colGioiTinh
            // 
            colGioiTinh.HeaderText = "Giới Tính";
            colGioiTinh.Name = "colGioiTinh";
            // 
            // colKhoa
            // 
            colKhoa.HeaderText = "Khoa";
            colKhoa.Name = "colKhoa";
            // 
            // colDiemTB
            // 
            colDiemTB.HeaderText = "Điểm TB";
            colDiemTB.Name = "colDiemTB";
            // 
            // mnuQuanLyChuyenNganh
            // 
            mnuQuanLyChuyenNganh.Name = "mnuQuanLyChuyenNganh";
            mnuQuanLyChuyenNganh.Size = new Size(194, 22);
            mnuQuanLyChuyenNganh.Text = "Quản lý chuyên ngành";
            mnuQuanLyChuyenNganh.Click += mnuQuanLyChuyenNganh_Click;
            // 
            // mnuDangKiChuyenNganh
            // 
            mnuDangKiChuyenNganh.Name = "mnuDangKiChuyenNganh";
            mnuDangKiChuyenNganh.Size = new Size(194, 22);
            mnuDangKiChuyenNganh.Text = "Đăng kí chuyên ngành";
            mnuDangKiChuyenNganh.Click += mnuDangKiChuyenNganh_Click;
            // 
            // FormQuanLySinhVien
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 561);
            Controls.Add(dgvSinhVien);
            Controls.Add(grpThongTinSinhVien);
            Controls.Add(lblTieuDe);
            Controls.Add(pnlTrangThai);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FormQuanLySinhVien";
            Text = "Quản Lý Sinh Viên";
            Load += FormQuanLySinhVien_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            grpThongTinSinhVien.ResumeLayout(false);
            grpThongTinSinhVien.PerformLayout();
            pnlTrangThai.ResumeLayout(false);
            pnlTrangThai.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuTep;
        private ToolStripMenuItem mnuDuLieu;
        private Label lblTieuDe;
        private GroupBox grpThongTinSinhVien;
        private Panel pnlTrangThai;
        private Label lblTongSV;
        private Label lblTrangThai;
        private DataGridView dgvSinhVien;
        private Label label3;
        private Label label2;
        private TextBox txtHoTen;
        private TextBox txtMaSV;
        private RadioButton rdoNu;
        private RadioButton rdoNam;
        private DateTimePicker dtpNgaySinh;
        private Label label5;
        private Label label4;
        private Button btnThemKhoa;
        private ComboBox cboKhoa;
        private Label label6;
        private Button btnLamMoi;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private Label label7;
        private TextBox txtDiemTB;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colMaSV;
        private DataGridViewTextBoxColumn colHoTen;
        private DataGridViewTextBoxColumn colNgaySinh;
        private DataGridViewTextBoxColumn colGioiTinh;
        private DataGridViewTextBoxColumn colKhoa;
        private DataGridViewTextBoxColumn colDiemTB;
        private ToolStripMenuItem mnuQuanLyKhoa;
        private ToolStripMenuItem mnuTimKiem;
        private ToolStripMenuItem mnuQuanLyChuyenNganh;
        private ToolStripMenuItem mnuDangKiChuyenNganh;
    }
}
