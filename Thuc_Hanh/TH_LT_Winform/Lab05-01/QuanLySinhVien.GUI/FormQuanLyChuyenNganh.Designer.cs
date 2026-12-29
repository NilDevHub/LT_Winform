namespace QuanLySinhVien.GUI
{
    partial class FormQuanLyChuyenNganh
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
            lblTieuDe = new Label();
            grpThongTin = new GroupBox();
            label1 = new Label();
            txtTenCN = new TextBox();
            label2 = new Label();
            cboKhoa = new ComboBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            dgvCN = new DataGridView();
            lblTong = new Label();
            colId = new DataGridViewTextBoxColumn();
            colTenCN = new DataGridViewTextBoxColumn();
            colKhoa = new DataGridViewTextBoxColumn();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Location = new Point(0, 0);
            lblTieuDe.Size = new Size(884, 61);
            lblTieuDe.Text = "QUẢN LÝ CHUYÊN NGÀNH";
            lblTieuDe.Dock = DockStyle.Top;
            lblTieuDe.BackColor = Color.LightSkyBlue;
            lblTieuDe.ForeColor = Color.DarkBlue;
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpThongTin
            // 
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Location = new Point(0, 61);
            grpThongTin.Size = new Size(230, 382);
            grpThongTin.Text = "Thông tin chuyên ngành";
            grpThongTin.Dock = DockStyle.Left;
            grpThongTin.Controls.Add(label1);
            grpThongTin.Controls.Add(txtTenCN);
            grpThongTin.Controls.Add(label2);
            grpThongTin.Controls.Add(cboKhoa);
            grpThongTin.Controls.Add(btnThem);
            grpThongTin.Controls.Add(btnSua);
            grpThongTin.Controls.Add(btnXoa);
            grpThongTin.Controls.Add(btnLamMoi);
            // 
            // label1
            // 
            label1.Name = "label1";
            label1.Location = new Point(6, 25);
            label1.Size = new Size(120, 15);
            label1.Text = "Tên chuyên ngành:";
            label1.AutoSize = true;
            // 
            // txtTenCN
            // 
            txtTenCN.Name = "txtTenCN";
            txtTenCN.Location = new Point(6, 45);
            txtTenCN.Size = new Size(218, 23);
            // 
            // label2
            // 
            label2.Name = "label2";
            label2.Location = new Point(6, 80);
            label2.Size = new Size(120, 15);
            label2.Text = "Khoa:";
            label2.AutoSize = true;
            // 
            // cboKhoa
            // 
            cboKhoa.Name = "cboKhoa";
            cboKhoa.Location = new Point(6, 100);
            cboKhoa.Size = new Size(218, 23);
            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            // 
            // btnThem
            // 
            btnThem.Name = "btnThem";
            btnThem.Location = new Point(6, 145);
            btnThem.Size = new Size(98, 42);
            btnThem.Text = "Thêm";
            btnThem.BackColor = Color.LimeGreen;
            btnThem.ForeColor = Color.White;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Name = "btnSua";
            btnSua.Location = new Point(126, 145);
            btnSua.Size = new Size(98, 42);
            btnSua.Text = "Sửa";
            btnSua.BackColor = Color.DodgerBlue;
            btnSua.ForeColor = Color.White;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Name = "btnXoa";
            btnXoa.Location = new Point(6, 195);
            btnXoa.Size = new Size(98, 42);
            btnXoa.Text = "Xoá";
            btnXoa.BackColor = Color.Red;
            btnXoa.ForeColor = Color.White;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Location = new Point(126, 195);
            btnLamMoi.Size = new Size(98, 42);
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.BackColor = Color.DarkGray;
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // dgvCN
            // 
            dgvCN.Name = "dgvCN";
            dgvCN.Location = new Point(230, 61);
            dgvCN.Size = new Size(654, 382);
            dgvCN.Dock = DockStyle.Fill;
            dgvCN.AllowUserToAddRows = false;
            dgvCN.ReadOnly = true;
            dgvCN.RowHeadersVisible = false;
            dgvCN.MultiSelect = false;
            dgvCN.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCN.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCN.CellClick += dgvCN_CellClick;
            dgvCN.Columns.AddRange(new DataGridViewColumn[] { colId, colTenCN, colKhoa });
            // 
            // lblTong
            // 
            lblTong.Name = "lblTong";
            lblTong.Location = new Point(0, 443);
            lblTong.Size = new Size(884, 18);
            lblTong.Dock = DockStyle.Bottom;
            lblTong.TextAlign = ContentAlignment.MiddleRight;
            // 
            // colId
            // 
            colId.Name = "colId";
            colId.HeaderText = "Id";
            // 
            // colTenCN
            // 
            colTenCN.Name = "colTenCN";
            colTenCN.HeaderText = "Chuyên ngành";
            // 
            // colKhoa
            // 
            colKhoa.Name = "colKhoa";
            colKhoa.HeaderText = "Khoa";
            // 
            // FormQuanLyChuyenNganh
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 461);
            Controls.Add(dgvCN);
            Controls.Add(grpThongTin);
            Controls.Add(lblTieuDe);
            Controls.Add(lblTong);
            Name = "FormQuanLyChuyenNganh";
            Text = "Quản Lý Chuyên Ngành";
            StartPosition = FormStartPosition.CenterParent;
            Load += FormQuanLyChuyenNganh_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private GroupBox grpThongTin;
        private Label label1;
        private TextBox txtTenCN;
        private Label label2;
        private ComboBox cboKhoa;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private DataGridView dgvCN;
        private Label lblTong;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colTenCN;
        private DataGridViewTextBoxColumn colKhoa;
    }
}
