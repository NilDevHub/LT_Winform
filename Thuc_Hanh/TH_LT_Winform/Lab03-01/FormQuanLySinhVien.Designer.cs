namespace Lab03_01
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            lblMaSV = new Label();
            lblNgaySinh = new Label();
            lblKhoa = new Label();
            lblHoTen = new Label();
            lblGioiTinh = new Label();
            lblDiemTB = new Label();
            lblTongSV = new Label();
            lblTimKiem = new Label();
            txtMaSV = new TextBox();
            txtHoTen = new TextBox();
            txtDiemTB = new TextBox();
            txtTimKiem = new TextBox();
            dtpNgaySinh = new DateTimePicker();
            cboKhoa = new ComboBox();
            btnThem = new Button();
            btnCapNhat = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            grpSinhVien = new GroupBox();
            rdoNu = new RadioButton();
            rdoNam = new RadioButton();
            dgvSinhVien = new DataGridView();
            MaSV = new DataGridViewTextBoxColumn();
            HoTen = new DataGridViewTextBoxColumn();
            NgaySinh = new DataGridViewTextBoxColumn();
            GioiTinh = new DataGridViewTextBoxColumn();
            Khoa = new DataGridViewTextBoxColumn();
            DiemTB = new DataGridViewTextBoxColumn();
            grpSinhVien.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();
            // 
            // lblMaSV
            // 
            lblMaSV.AutoSize = true;
            lblMaSV.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMaSV.Location = new Point(20, 40);
            lblMaSV.Name = "lblMaSV";
            lblMaSV.Size = new Size(43, 15);
            lblMaSV.TabIndex = 0;
            lblMaSV.Text = "Mã SV:";
            // 
            // lblNgaySinh
            // 
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNgaySinh.Location = new Point(20, 80);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(63, 15);
            lblNgaySinh.TabIndex = 0;
            lblNgaySinh.Text = "Ngày sinh:";
            // 
            // lblKhoa
            // 
            lblKhoa.AutoSize = true;
            lblKhoa.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblKhoa.Location = new Point(20, 120);
            lblKhoa.Name = "lblKhoa";
            lblKhoa.Size = new Size(37, 15);
            lblKhoa.TabIndex = 0;
            lblKhoa.Text = "Khoa:";
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHoTen.Location = new Point(250, 40);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(63, 15);
            lblHoTen.TabIndex = 0;
            lblHoTen.Text = "Họ và Tên:";
            // 
            // lblGioiTinh
            // 
            lblGioiTinh.AutoSize = true;
            lblGioiTinh.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGioiTinh.Location = new Point(250, 80);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Size = new Size(55, 15);
            lblGioiTinh.TabIndex = 0;
            lblGioiTinh.Text = "Giới tính:";
            // 
            // lblDiemTB
            // 
            lblDiemTB.AutoSize = true;
            lblDiemTB.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDiemTB.Location = new Point(415, 80);
            lblDiemTB.Name = "lblDiemTB";
            lblDiemTB.Size = new Size(55, 15);
            lblDiemTB.TabIndex = 0;
            lblDiemTB.Text = "Điểm TB:";
            // 
            // lblTongSV
            // 
            lblTongSV.AutoSize = true;
            lblTongSV.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTongSV.ForeColor = Color.RoyalBlue;
            lblTongSV.Location = new Point(12, 426);
            lblTongSV.Name = "lblTongSV";
            lblTongSV.Size = new Size(105, 15);
            lblTongSV.TabIndex = 0;
            lblTongSV.Text = "Tổng số sinh viên:";
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTimKiem.Location = new Point(12, 233);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(62, 15);
            lblTimKiem.TabIndex = 0;
            lblTimKiem.Text = "Tìm kiếm:";
            // 
            // txtMaSV
            // 
            txtMaSV.Location = new Point(69, 32);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(150, 23);
            txtMaSV.TabIndex = 2;
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(319, 32);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(150, 23);
            txtHoTen.TabIndex = 2;
            // 
            // txtDiemTB
            // 
            txtDiemTB.Location = new Point(476, 72);
            txtDiemTB.Name = "txtDiemTB";
            txtDiemTB.Size = new Size(50, 23);
            txtDiemTB.TabIndex = 2;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(78, 225);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(272, 23);
            txtTimKiem.TabIndex = 2;
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(89, 72);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(130, 23);
            dtpNgaySinh.TabIndex = 3;
            // 
            // cboKhoa
            // 
            cboKhoa.FormattingEnabled = true;
            cboKhoa.Items.AddRange(new object[] { "Công nghệ thông tin", "Quản trị kinh doanh", "Kỹ thuật Công trình", "Ngôn ngữ Anh", "Dược" });
            cboKhoa.Location = new Point(69, 112);
            cboKhoa.Name = "cboKhoa";
            cboKhoa.Size = new Size(150, 23);
            cboKhoa.TabIndex = 4;
            cboKhoa.Text = "Công nghệ thông tin";
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.MediumSeaGreen;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(12, 179);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(80, 40);
            btnThem.TabIndex = 5;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnCapNhat
            // 
            btnCapNhat.BackColor = Color.RoyalBlue;
            btnCapNhat.FlatStyle = FlatStyle.Flat;
            btnCapNhat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCapNhat.ForeColor = Color.White;
            btnCapNhat.Location = new Point(98, 179);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(80, 40);
            btnCapNhat.TabIndex = 5;
            btnCapNhat.Text = "Cập nhật";
            btnCapNhat.UseVisualStyleBackColor = false;
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.Red;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(184, 179);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(80, 40);
            btnXoa.TabIndex = 5;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.DarkGray;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(270, 179);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(80, 40);
            btnLamMoi.TabIndex = 5;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // grpSinhVien
            // 
            grpSinhVien.Controls.Add(rdoNu);
            grpSinhVien.Controls.Add(rdoNam);
            grpSinhVien.Controls.Add(lblMaSV);
            grpSinhVien.Controls.Add(txtMaSV);
            grpSinhVien.Controls.Add(lblNgaySinh);
            grpSinhVien.Controls.Add(dtpNgaySinh);
            grpSinhVien.Controls.Add(lblKhoa);
            grpSinhVien.Controls.Add(cboKhoa);
            grpSinhVien.Controls.Add(txtDiemTB);
            grpSinhVien.Controls.Add(lblHoTen);
            grpSinhVien.Controls.Add(txtHoTen);
            grpSinhVien.Controls.Add(lblGioiTinh);
            grpSinhVien.Controls.Add(lblDiemTB);
            grpSinhVien.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpSinhVien.Location = new Point(12, 8);
            grpSinhVien.Name = "grpSinhVien";
            grpSinhVien.Size = new Size(649, 165);
            grpSinhVien.TabIndex = 6;
            grpSinhVien.TabStop = false;
            grpSinhVien.Text = "Thông tin sinh viên";
            // 
            // rdoNu
            // 
            rdoNu.AutoSize = true;
            rdoNu.Location = new Point(368, 78);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(42, 19);
            rdoNu.TabIndex = 5;
            rdoNu.TabStop = true;
            rdoNu.Text = "Nữ";
            rdoNu.UseVisualStyleBackColor = true;
            // 
            // rdoNam
            // 
            rdoNam.AutoSize = true;
            rdoNam.Location = new Point(311, 78);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(51, 19);
            rdoNam.TabIndex = 5;
            rdoNam.TabStop = true;
            rdoNam.Text = "Nam";
            rdoNam.UseVisualStyleBackColor = true;
            // 
            // dgvSinhVien
            // 
            dgvSinhVien.AllowUserToAddRows = false;
            dgvSinhVien.AllowUserToDeleteRows = false;
            dgvSinhVien.AllowUserToResizeColumns = false;
            dgvSinhVien.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.White;
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.GradientActiveCaption;
            dataGridViewCellStyle1.SelectionForeColor = Color.Black;
            dgvSinhVien.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvSinhVien.BackgroundColor = Color.White;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvSinhVien.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSinhVien.Columns.AddRange(new DataGridViewColumn[] { MaSV, HoTen, NgaySinh, GioiTinh, Khoa, DiemTB });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvSinhVien.DefaultCellStyle = dataGridViewCellStyle3;
            dgvSinhVien.GridColor = Color.White;
            dgvSinhVien.Location = new Point(12, 254);
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.RowHeadersVisible = false;
            dgvSinhVien.Size = new Size(649, 169);
            dgvSinhVien.TabIndex = 7;
            dgvSinhVien.CellClick += dgvSinhVien_CellClick;
            // 
            // MaSV
            // 
            MaSV.DataPropertyName = "MaSV";
            MaSV.HeaderText = "Mã SV";
            MaSV.Name = "MaSV";
            MaSV.Width = 70;
            // 
            // HoTen
            // 
            HoTen.DataPropertyName = "HoTen";
            HoTen.HeaderText = "Họ và Tên";
            HoTen.Name = "HoTen";
            HoTen.Width = 150;
            // 
            // NgaySinh
            // 
            NgaySinh.DataPropertyName = "NgaySinh";
            NgaySinh.HeaderText = "Ngày sinh";
            NgaySinh.Name = "NgaySinh";
            // 
            // GioiTinh
            // 
            GioiTinh.DataPropertyName = "GioiTinh";
            GioiTinh.HeaderText = "Giới tính";
            GioiTinh.Name = "GioiTinh";
            // 
            // Khoa
            // 
            Khoa.DataPropertyName = "Khoa";
            Khoa.HeaderText = "Khoa";
            Khoa.Name = "Khoa";
            Khoa.Width = 125;
            // 
            // DiemTB
            // 
            DiemTB.DataPropertyName = "DiemTB";
            DiemTB.HeaderText = "Điểm TB";
            DiemTB.Name = "DiemTB";
            // 
            // FormQuanLySinhVien
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(673, 450);
            Controls.Add(dgvSinhVien);
            Controls.Add(grpSinhVien);
            Controls.Add(btnLamMoi);
            Controls.Add(btnXoa);
            Controls.Add(btnCapNhat);
            Controls.Add(btnThem);
            Controls.Add(txtTimKiem);
            Controls.Add(lblTongSV);
            Controls.Add(lblTimKiem);
            Name = "FormQuanLySinhVien";
            Text = "Quản Lý Sinh Viên";
            grpSinhVien.ResumeLayout(false);
            grpSinhVien.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMaSV;
        private Label lblNgaySinh;
        private Label lblKhoa;
        private Label lblHoTen;
        private Label lblGioiTinh;
        private Label lblDiemTB;
        private Label lblTongSV;
        private Label lblTimKiem;
        private TextBox txtMaSV;
        private TextBox txtHoTen;
        private TextBox txtDiemTB;
        private TextBox txtTimKiem;
        private DateTimePicker dtpNgaySinh;
        private ComboBox cboKhoa;
        private Button btnThem;
        private Button btnCapNhat;
        private Button btnXoa;
        private Button btnLamMoi;
        private GroupBox grpSinhVien;
        private RadioButton rdoNu;
        private RadioButton rdoNam;
        private DataGridView dgvSinhVien;
        private DataGridViewTextBoxColumn MaSV;
        private DataGridViewTextBoxColumn HoTen;
        private DataGridViewTextBoxColumn NgaySinh;
        private DataGridViewTextBoxColumn GioiTinh;
        private DataGridViewTextBoxColumn Khoa;
        private DataGridViewTextBoxColumn DiemTB;
    }
}
