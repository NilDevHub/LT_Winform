namespace QuanLySinhVien.GUI
{
    partial class FormTimKiem
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTieuDe = new Label();
            label1 = new Label();
            txtTuKhoa = new TextBox();
            label2 = new Label();
            cboKhoa = new ComboBox();
            label3 = new Label();
            numDiemTu = new NumericUpDown();
            label4 = new Label();
            numDiemDen = new NumericUpDown();
            chkChuaCoDiem = new CheckBox();
            btnXoaBoLoc = new Button();
            lblKetQua = new Label();
            dgvKetQua = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colMaSV = new DataGridViewTextBoxColumn();
            colHoTen = new DataGridViewTextBoxColumn();
            colNgaySinh = new DataGridViewTextBoxColumn();
            colGioiTinh = new DataGridViewTextBoxColumn();
            colDiemTB = new DataGridViewTextBoxColumn();
            colKhoa = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)numDiemTu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDiemDen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.BackColor = Color.LightSkyBlue;
            lblTieuDe.Dock = DockStyle.Top;
            lblTieuDe.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.ForeColor = Color.DarkBlue;
            lblTieuDe.Location = new Point(0, 0);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(720, 61);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "TRA CỨU SINH VIÊN";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 80);
            label1.Name = "label1";
            label1.Size = new Size(90, 15);
            label1.TabIndex = 12;
            label1.Text = "Mã SV / Họ tên:";
            // 
            // txtTuKhoa
            // 
            txtTuKhoa.Location = new Point(130, 77);
            txtTuKhoa.Name = "txtTuKhoa";
            txtTuKhoa.Size = new Size(250, 23);
            txtTuKhoa.TabIndex = 1;
            txtTuKhoa.TextChanged += txtTuKhoa_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 112);
            label2.Name = "label2";
            label2.Size = new Size(37, 15);
            label2.TabIndex = 11;
            label2.Text = "Khoa:";
            // 
            // cboKhoa
            // 
            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhoa.Location = new Point(130, 109);
            cboKhoa.Name = "cboKhoa";
            cboKhoa.Size = new Size(250, 23);
            cboKhoa.TabIndex = 2;
            cboKhoa.SelectedIndexChanged += cboKhoa_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 144);
            label3.Name = "label3";
            label3.Size = new Size(69, 15);
            label3.TabIndex = 10;
            label3.Text = "Điểm TB từ:";
            // 
            // numDiemTu
            // 
            numDiemTu.DecimalPlaces = 1;
            numDiemTu.Location = new Point(130, 141);
            numDiemTu.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numDiemTu.Name = "numDiemTu";
            numDiemTu.Size = new Size(80, 23);
            numDiemTu.TabIndex = 3;
            numDiemTu.ValueChanged += numDiemTu_ValueChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(222, 144);
            label4.Name = "label4";
            label4.Size = new Size(30, 15);
            label4.TabIndex = 9;
            label4.Text = "đến:";
            // 
            // numDiemDen
            // 
            numDiemDen.DecimalPlaces = 1;
            numDiemDen.Location = new Point(255, 141);
            numDiemDen.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numDiemDen.Name = "numDiemDen";
            numDiemDen.Size = new Size(80, 23);
            numDiemDen.TabIndex = 4;
            numDiemDen.Value = new decimal(new int[] { 10, 0, 0, 0 });
            numDiemDen.ValueChanged += numDiemDen_ValueChanged;
            // 
            // chkChuaCoDiem
            // 
            chkChuaCoDiem.AutoSize = true;
            chkChuaCoDiem.Checked = true;
            chkChuaCoDiem.CheckState = CheckState.Checked;
            chkChuaCoDiem.Location = new Point(130, 175);
            chkChuaCoDiem.Name = "chkChuaCoDiem";
            chkChuaCoDiem.Size = new Size(165, 19);
            chkChuaCoDiem.TabIndex = 5;
            chkChuaCoDiem.Text = "Bao gồm SV chưa có điểm";
            chkChuaCoDiem.UseVisualStyleBackColor = true;
            chkChuaCoDiem.CheckedChanged += chkChuaCoDiem_CheckedChanged;
            // 
            // btnXoaBoLoc
            // 
            btnXoaBoLoc.BackColor = Color.DarkGray;
            btnXoaBoLoc.FlatStyle = FlatStyle.Flat;
            btnXoaBoLoc.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoaBoLoc.ForeColor = Color.White;
            btnXoaBoLoc.Location = new Point(130, 205);
            btnXoaBoLoc.Name = "btnXoaBoLoc";
            btnXoaBoLoc.Size = new Size(120, 30);
            btnXoaBoLoc.TabIndex = 6;
            btnXoaBoLoc.Text = "Xóa bộ lọc";
            btnXoaBoLoc.UseVisualStyleBackColor = false;
            btnXoaBoLoc.Click += btnXoaBoLoc_Click;
            // 
            // lblKetQua
            // 
            lblKetQua.AutoSize = true;
            lblKetQua.Location = new Point(12, 250);
            lblKetQua.Name = "lblKetQua";
            lblKetQua.Size = new Size(116, 15);
            lblKetQua.TabIndex = 8;
            lblKetQua.Text = "Tìm thấy: 0 sinh viên";
            // 
            // dgvKetQua
            // 
            dgvKetQua.AllowUserToAddRows = false;
            dgvKetQua.AllowUserToDeleteRows = false;
            dgvKetQua.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvKetQua.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKetQua.Columns.AddRange(new DataGridViewColumn[] { colId, colMaSV, colHoTen, colNgaySinh, colGioiTinh, colDiemTB, colKhoa });
            dgvKetQua.Location = new Point(12, 275);
            dgvKetQua.MultiSelect = false;
            dgvKetQua.Name = "dgvKetQua";
            dgvKetQua.ReadOnly = true;
            dgvKetQua.RowHeadersVisible = false;
            dgvKetQua.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKetQua.Size = new Size(696, 270);
            dgvKetQua.TabIndex = 7;
            // 
            // colId
            // 
            colId.HeaderText = "Id";
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colMaSV
            // 
            colMaSV.HeaderText = "Mã SV";
            colMaSV.Name = "colMaSV";
            colMaSV.ReadOnly = true;
            // 
            // colHoTen
            // 
            colHoTen.HeaderText = "Họ tên";
            colHoTen.Name = "colHoTen";
            colHoTen.ReadOnly = true;
            // 
            // colNgaySinh
            // 
            colNgaySinh.HeaderText = "Ngày sinh";
            colNgaySinh.Name = "colNgaySinh";
            colNgaySinh.ReadOnly = true;
            // 
            // colGioiTinh
            // 
            colGioiTinh.HeaderText = "Giới tính";
            colGioiTinh.Name = "colGioiTinh";
            colGioiTinh.ReadOnly = true;
            // 
            // colDiemTB
            // 
            colDiemTB.HeaderText = "Điểm TB";
            colDiemTB.Name = "colDiemTB";
            colDiemTB.ReadOnly = true;
            // 
            // colKhoa
            // 
            colKhoa.HeaderText = "Khoa";
            colKhoa.Name = "colKhoa";
            colKhoa.ReadOnly = true;
            // 
            // FormTimKiem
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(720, 560);
            Controls.Add(dgvKetQua);
            Controls.Add(lblKetQua);
            Controls.Add(btnXoaBoLoc);
            Controls.Add(chkChuaCoDiem);
            Controls.Add(numDiemDen);
            Controls.Add(label4);
            Controls.Add(numDiemTu);
            Controls.Add(label3);
            Controls.Add(cboKhoa);
            Controls.Add(label2);
            Controls.Add(txtTuKhoa);
            Controls.Add(label1);
            Controls.Add(lblTieuDe);
            Name = "FormTimKiem";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Tra cứu Sinh viên";
            Load += FormTimKiem_Load;
            ((System.ComponentModel.ISupportInitialize)numDiemTu).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDiemDen).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private Label label1;
        private TextBox txtTuKhoa;
        private Label label2;
        private ComboBox cboKhoa;
        private Label label3;
        private NumericUpDown numDiemTu;
        private Label label4;
        private NumericUpDown numDiemDen;
        private CheckBox chkChuaCoDiem;
        private Button btnXoaBoLoc;
        private Label lblKetQua;
        private DataGridView dgvKetQua;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colMaSV;
        private DataGridViewTextBoxColumn colHoTen;
        private DataGridViewTextBoxColumn colNgaySinh;
        private DataGridViewTextBoxColumn colGioiTinh;
        private DataGridViewTextBoxColumn colDiemTB;
        private DataGridViewTextBoxColumn colKhoa;
    }
}