namespace Lab04_01
{
    partial class FormQuanLyKhoa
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
            grpThongTinKhoa = new GroupBox();
            btnLamMoi = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            chkTongGVChuaRo = new CheckBox();
            numTongGV = new NumericUpDown();
            chkNamChuaRo = new CheckBox();
            numNamThanhLap = new NumericUpDown();
            txtTenKhoa = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            pnlTrangThai = new Panel();
            lblTongKhoa = new Label();
            lblTrangThai = new Label();
            dgvKhoa = new DataGridView();
            colKhoaId = new DataGridViewTextBoxColumn();
            colTenKhoa = new DataGridViewTextBoxColumn();
            colNamTL = new DataGridViewTextBoxColumn();
            colTongGV = new DataGridViewTextBoxColumn();
            grpThongTinKhoa.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numTongGV).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numNamThanhLap).BeginInit();
            pnlTrangThai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhoa).BeginInit();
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
            lblTieuDe.Size = new Size(700, 61);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "QUẢN LÝ KHOA";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpThongTinKhoa
            // 
            grpThongTinKhoa.Controls.Add(btnLamMoi);
            grpThongTinKhoa.Controls.Add(btnXoa);
            grpThongTinKhoa.Controls.Add(btnSua);
            grpThongTinKhoa.Controls.Add(btnThem);
            grpThongTinKhoa.Controls.Add(chkTongGVChuaRo);
            grpThongTinKhoa.Controls.Add(numTongGV);
            grpThongTinKhoa.Controls.Add(chkNamChuaRo);
            grpThongTinKhoa.Controls.Add(numNamThanhLap);
            grpThongTinKhoa.Controls.Add(txtTenKhoa);
            grpThongTinKhoa.Controls.Add(label3);
            grpThongTinKhoa.Controls.Add(label2);
            grpThongTinKhoa.Controls.Add(label1);
            grpThongTinKhoa.Dock = DockStyle.Left;
            grpThongTinKhoa.Location = new Point(0, 61);
            grpThongTinKhoa.Name = "grpThongTinKhoa";
            grpThongTinKhoa.Size = new Size(230, 418);
            grpThongTinKhoa.TabIndex = 1;
            grpThongTinKhoa.TabStop = false;
            grpThongTinKhoa.Text = "Thông tin Khoa";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 19);
            label1.Name = "label1";
            label1.Size = new Size(59, 15);
            label1.Text = "Tên khoa:";
            // 
            // txtTenKhoa
            // 
            txtTenKhoa.Location = new Point(6, 41);
            txtTenKhoa.Name = "txtTenKhoa";
            txtTenKhoa.Size = new Size(218, 23);
            txtTenKhoa.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 75);
            label2.Name = "label2";
            label2.Size = new Size(96, 15);
            label2.Text = "Năm thành lập:";
            // 
            // numNamThanhLap
            // 
            numNamThanhLap.Enabled = false;
            numNamThanhLap.Location = new Point(6, 97);
            numNamThanhLap.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            numNamThanhLap.Minimum = new decimal(new int[] { 1900, 0, 0, 0 });
            numNamThanhLap.Name = "numNamThanhLap";
            numNamThanhLap.Size = new Size(130, 23);
            numNamThanhLap.TabIndex = 1;
            numNamThanhLap.Value = new decimal(new int[] { 1900, 0, 0, 0 });
            // 
            // chkNamChuaRo
            // 
            chkNamChuaRo.AutoSize = true;
            chkNamChuaRo.Checked = true;
            chkNamChuaRo.CheckState = CheckState.Checked;
            chkNamChuaRo.Location = new Point(145, 99);
            chkNamChuaRo.Name = "chkNamChuaRo";
            chkNamChuaRo.Size = new Size(70, 19);
            chkNamChuaRo.TabIndex = 2;
            chkNamChuaRo.Text = "Chưa rõ";
            chkNamChuaRo.UseVisualStyleBackColor = true;
            chkNamChuaRo.CheckedChanged += chkNamChuaRo_CheckedChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 131);
            label3.Name = "label3";
            label3.Size = new Size(106, 15);
            label3.Text = "Tổng số Giảng viên:";
            // 
            // numTongGV
            // 
            numTongGV.Enabled = false;
            numTongGV.Location = new Point(6, 153);
            numTongGV.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numTongGV.Name = "numTongGV";
            numTongGV.Size = new Size(130, 23);
            numTongGV.TabIndex = 3;
            // 
            // chkTongGVChuaRo
            // 
            chkTongGVChuaRo.AutoSize = true;
            chkTongGVChuaRo.Checked = true;
            chkTongGVChuaRo.CheckState = CheckState.Checked;
            chkTongGVChuaRo.Location = new Point(145, 155);
            chkTongGVChuaRo.Name = "chkTongGVChuaRo";
            chkTongGVChuaRo.Size = new Size(70, 19);
            chkTongGVChuaRo.TabIndex = 4;
            chkTongGVChuaRo.Text = "Chưa rõ";
            chkTongGVChuaRo.UseVisualStyleBackColor = true;
            chkTongGVChuaRo.CheckedChanged += chkTongGVChuaRo_CheckedChanged;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.LimeGreen;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(6, 200);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(98, 42);
            btnThem.TabIndex = 5;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.DodgerBlue;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(126, 200);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(98, 42);
            btnSua.TabIndex = 6;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.Red;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(6, 250);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(98, 42);
            btnXoa.TabIndex = 7;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.DarkGray;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(126, 250);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(98, 42);
            btnLamMoi.TabIndex = 8;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // dgvKhoa
            // 
            dgvKhoa.AllowUserToAddRows = false;
            dgvKhoa.AllowUserToDeleteRows = false;
            dgvKhoa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKhoa.Columns.AddRange(new DataGridViewColumn[] { colKhoaId, colTenKhoa, colNamTL, colTongGV });
            dgvKhoa.Dock = DockStyle.Fill;
            dgvKhoa.Location = new Point(230, 61);
            dgvKhoa.MultiSelect = false;
            dgvKhoa.Name = "dgvKhoa";
            dgvKhoa.ReadOnly = true;
            dgvKhoa.RowHeadersVisible = false;
            dgvKhoa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhoa.Size = new Size(470, 418);
            dgvKhoa.TabIndex = 2;
            dgvKhoa.CellClick += dgvKhoa_CellClick;
            // 
            // colKhoaId
            // 
            colKhoaId.HeaderText = "Id";
            colKhoaId.Name = "colKhoaId";
            colKhoaId.Visible = false;
            // 
            // colTenKhoa
            // 
            colTenKhoa.HeaderText = "Tên Khoa";
            colTenKhoa.Name = "colTenKhoa";
            // 
            // colNamTL
            // 
            colNamTL.HeaderText = "Năm thành lập";
            colNamTL.Name = "colNamTL";
            // 
            // colTongGV
            // 
            colTongGV.HeaderText = "Tổng số Giảng viên";
            colTongGV.Name = "colTongGV";
            // 
            // pnlTrangThai
            // 
            pnlTrangThai.Controls.Add(lblTongKhoa);
            pnlTrangThai.Controls.Add(lblTrangThai);
            pnlTrangThai.Dock = DockStyle.Bottom;
            pnlTrangThai.Location = new Point(0, 479);
            pnlTrangThai.Name = "pnlTrangThai";
            pnlTrangThai.Size = new Size(700, 21);
            pnlTrangThai.TabIndex = 3;
            // 
            // lblTongKhoa
            // 
            lblTongKhoa.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTongKhoa.Location = new Point(560, 3);
            lblTongKhoa.Name = "lblTongKhoa";
            lblTongKhoa.Size = new Size(137, 15);
            lblTongKhoa.TextAlign = ContentAlignment.MiddleRight;
            lblTongKhoa.Text = "Tổng số Khoa: 0";
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTrangThai.Location = new Point(3, 3);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(54, 13);
            lblTrangThai.Text = "Sẵn sàng";
            // 
            // FormQuanLyKhoa
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 500);
            Controls.Add(dgvKhoa);
            Controls.Add(grpThongTinKhoa);
            Controls.Add(lblTieuDe);
            Controls.Add(pnlTrangThai);
            Name = "FormQuanLyKhoa";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý Khoa";
            Load += FormQuanLyKhoa_Load;
            grpThongTinKhoa.ResumeLayout(false);
            grpThongTinKhoa.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numTongGV).EndInit();
            ((System.ComponentModel.ISupportInitialize)numNamThanhLap).EndInit();
            pnlTrangThai.ResumeLayout(false);
            pnlTrangThai.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhoa).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private GroupBox grpThongTinKhoa;
        private Button btnLamMoi;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private CheckBox chkTongGVChuaRo;
        private NumericUpDown numTongGV;
        private CheckBox chkNamChuaRo;
        private NumericUpDown numNamThanhLap;
        private TextBox txtTenKhoa;
        private Label label3;
        private Label label2;
        private Label label1;
        private Panel pnlTrangThai;
        private Label lblTongKhoa;
        private Label lblTrangThai;
        private DataGridView dgvKhoa;
        private DataGridViewTextBoxColumn colKhoaId;
        private DataGridViewTextBoxColumn colTenKhoa;
        private DataGridViewTextBoxColumn colNamTL;
        private DataGridViewTextBoxColumn colTongGV;
    }
}