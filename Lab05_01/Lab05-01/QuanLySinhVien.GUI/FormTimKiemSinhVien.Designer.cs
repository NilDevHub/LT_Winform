namespace QuanLySinhVien.GUI
{
    partial class FormTimKiemSinhVien
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTieuDe = new Label();
            lblTuKhoa = new Label();
            txtTuKhoa = new TextBox();
            lblDiemTu = new Label();
            nudDiemTu = new NumericUpDown();
            lblDiemDen = new Label();
            nudDiemDen = new NumericUpDown();
            chkChuaCoDiem = new CheckBox();
            btnXoaBoLoc = new Button();
            lblKetQua = new Label();
            dgvKetQua = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)nudDiemTu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudDiemDen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.ForeColor = Color.FromArgb(21, 66, 160);
            lblTieuDe.Location = new Point(20, 12);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(223, 25);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "TRA CỨU SINH VIÊN";
            // 
            // lblTuKhoa
            // 
            lblTuKhoa.AutoSize = true;
            lblTuKhoa.Location = new Point(20, 59);
            lblTuKhoa.Name = "lblTuKhoa";
            lblTuKhoa.Size = new Size(94, 15);
            lblTuKhoa.TabIndex = 0;
            lblTuKhoa.Text = "Mã SV / Họ tên:";
            // 
            // txtTuKhoa
            // 
            txtTuKhoa.Location = new Point(140, 56);
            txtTuKhoa.Name = "txtTuKhoa";
            txtTuKhoa.PlaceholderText = "Nhập Mã SV hoặc Họ tên...";
            txtTuKhoa.Size = new Size(300, 27);
            txtTuKhoa.TabIndex = 1;
            txtTuKhoa.TextChanged += BoLoc_Changed;
            // 
            // lblDiemTu
            // 
            lblDiemTu.AutoSize = true;
            lblDiemTu.Location = new Point(20, 99);
            lblDiemTu.Name = "lblDiemTu";
            lblDiemTu.Size = new Size(66, 15);
            lblDiemTu.TabIndex = 0;
            lblDiemTu.Text = "Điểm TB từ:";
            // 
            // nudDiemTu
            // 
            nudDiemTu.DecimalPlaces = 1;
            nudDiemTu.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            nudDiemTu.Location = new Point(140, 96);
            nudDiemTu.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nudDiemTu.Name = "nudDiemTu";
            nudDiemTu.Size = new Size(80, 27);
            nudDiemTu.TabIndex = 2;
            nudDiemTu.ValueChanged += BoLoc_Changed;
            // 
            // lblDiemDen
            // 
            lblDiemDen.AutoSize = true;
            lblDiemDen.Location = new Point(240, 99);
            lblDiemDen.Name = "lblDiemDen";
            lblDiemDen.Size = new Size(27, 15);
            lblDiemDen.TabIndex = 0;
            lblDiemDen.Text = "đến:";
            // 
            // nudDiemDen
            // 
            nudDiemDen.DecimalPlaces = 1;
            nudDiemDen.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            nudDiemDen.Location = new Point(285, 96);
            nudDiemDen.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nudDiemDen.Name = "nudDiemDen";
            nudDiemDen.Size = new Size(80, 27);
            nudDiemDen.TabIndex = 3;
            nudDiemDen.Value = new decimal(new int[] { 10, 0, 0, 0 });
            nudDiemDen.ValueChanged += BoLoc_Changed;
            // 
            // chkChuaCoDiem
            // 
            chkChuaCoDiem.AutoSize = true;
            chkChuaCoDiem.Checked = true;
            chkChuaCoDiem.CheckState = CheckState.Checked;
            chkChuaCoDiem.Location = new Point(20, 136);
            chkChuaCoDiem.Name = "chkChuaCoDiem";
            chkChuaCoDiem.Size = new Size(172, 19);
            chkChuaCoDiem.TabIndex = 4;
            chkChuaCoDiem.Text = "Bao gồm SV chưa có điểm";
            chkChuaCoDiem.UseVisualStyleBackColor = true;
            chkChuaCoDiem.CheckedChanged += BoLoc_Changed;
            // 
            // btnXoaBoLoc
            // 
            btnXoaBoLoc.Location = new Point(250, 130);
            btnXoaBoLoc.Name = "btnXoaBoLoc";
            btnXoaBoLoc.Size = new Size(120, 32);
            btnXoaBoLoc.TabIndex = 5;
            btnXoaBoLoc.Text = "Xóa bộ lọc";
            btnXoaBoLoc.UseVisualStyleBackColor = true;
            btnXoaBoLoc.Click += btnXoaBoLoc_Click;
            // 
            // lblKetQua
            // 
            lblKetQua.AutoSize = true;
            lblKetQua.ForeColor = Color.FromArgb(21, 66, 160);
            lblKetQua.Location = new Point(20, 178);
            lblKetQua.Name = "lblKetQua";
            lblKetQua.Size = new Size(116, 15);
            lblKetQua.TabIndex = 0;
            lblKetQua.Text = "Tìm thấy: 0 sinh viên";
            // 
            // dgvKetQua
            // 
            dgvKetQua.AllowUserToAddRows = false;
            dgvKetQua.AllowUserToDeleteRows = false;
            dgvKetQua.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvKetQua.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKetQua.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKetQua.Location = new Point(20, 205);
            dgvKetQua.Name = "dgvKetQua";
            dgvKetQua.ReadOnly = true;
            dgvKetQua.RowHeadersWidth = 51;
            dgvKetQua.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKetQua.Size = new Size(760, 245);
            dgvKetQua.TabIndex = 6;
            // 
            // FormTimKiemSinhVien
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 470);
            Controls.Add(dgvKetQua);
            Controls.Add(lblKetQua);
            Controls.Add(btnXoaBoLoc);
            Controls.Add(chkChuaCoDiem);
            Controls.Add(nudDiemDen);
            Controls.Add(lblDiemDen);
            Controls.Add(nudDiemTu);
            Controls.Add(lblDiemTu);
            Controls.Add(txtTuKhoa);
            Controls.Add(lblTuKhoa);
            Controls.Add(lblTieuDe);
            Name = "FormTimKiemSinhVien";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Tra cứu sinh viên";
            Load += FormTimKiemSinhVien_Load;
            ((System.ComponentModel.ISupportInitialize)nudDiemTu).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudDiemDen).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private Label lblTuKhoa;
        private TextBox txtTuKhoa;
        private Label lblDiemTu;
        private NumericUpDown nudDiemTu;
        private Label lblDiemDen;
        private NumericUpDown nudDiemDen;
        private CheckBox chkChuaCoDiem;
        private Button btnXoaBoLoc;
        private Label lblKetQua;
        private DataGridView dgvKetQua;
    }
}