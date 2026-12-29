namespace QuanLySinhVien.GUI
{
    partial class FormDangKyChuyenNganh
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
            label1 = new Label();
            cboSinhVien = new ComboBox();
            label2 = new Label();
            cboKhoa = new ComboBox();
            label3 = new Label();
            cboChuyenNganh = new ComboBox();
            lblHienTai = new Label();
            btnDangKy = new Button();
            btnDong = new Button();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Location = new Point(0, 0);
            lblTieuDe.Size = new Size(484, 61);
            lblTieuDe.Text = "ĐĂNG KÝ CHUYÊN NGÀNH";
            lblTieuDe.Dock = DockStyle.Top;
            lblTieuDe.BackColor = Color.LightSkyBlue;
            lblTieuDe.ForeColor = Color.DarkBlue;
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.Name = "label1";
            label1.Location = new Point(30, 80);
            label1.Size = new Size(120, 15);
            label1.Text = "Chọn sinh viên:";
            label1.AutoSize = true;
            // 
            // cboSinhVien
            // 
            cboSinhVien.Name = "cboSinhVien";
            cboSinhVien.Location = new Point(30, 100);
            cboSinhVien.Size = new Size(424, 23);
            cboSinhVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSinhVien.SelectedIndexChanged += cboSinhVien_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.Name = "label2";
            label2.Location = new Point(30, 135);
            label2.Size = new Size(120, 15);
            label2.Text = "Khoa:";
            label2.AutoSize = true;
            // 
            // cboKhoa
            // 
            cboKhoa.Name = "cboKhoa";
            cboKhoa.Location = new Point(30, 155);
            cboKhoa.Size = new Size(424, 23);
            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhoa.SelectedIndexChanged += cboKhoa_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.Name = "label3";
            label3.Location = new Point(30, 190);
            label3.Size = new Size(120, 15);
            label3.Text = "Chuyên ngành:";
            label3.AutoSize = true;
            // 
            // cboChuyenNganh
            // 
            cboChuyenNganh.Name = "cboChuyenNganh";
            cboChuyenNganh.Location = new Point(30, 210);
            cboChuyenNganh.Size = new Size(424, 23);
            cboChuyenNganh.DropDownStyle = ComboBoxStyle.DropDownList;
            // 
            // lblHienTai
            // 
            lblHienTai.Name = "lblHienTai";
            lblHienTai.Location = new Point(30, 250);
            lblHienTai.Size = new Size(120, 15);
            lblHienTai.Text = "Chuyên ngành hiện tại:";
            lblHienTai.AutoSize = true;
            // 
            // btnDangKy
            // 
            btnDangKy.Name = "btnDangKy";
            btnDangKy.Location = new Point(130, 290);
            btnDangKy.Size = new Size(110, 42);
            btnDangKy.Text = "Đăng ký";
            btnDangKy.BackColor = Color.LimeGreen;
            btnDangKy.ForeColor = Color.White;
            btnDangKy.FlatStyle = FlatStyle.Flat;
            btnDangKy.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnDangKy.UseVisualStyleBackColor = false;
            btnDangKy.Click += btnDangKy_Click;
            // 
            // btnDong
            // 
            btnDong.Name = "btnDong";
            btnDong.Location = new Point(250, 290);
            btnDong.Size = new Size(110, 42);
            btnDong.Text = "Đóng";
            btnDong.BackColor = Color.DarkGray;
            btnDong.ForeColor = Color.White;
            btnDong.FlatStyle = FlatStyle.Flat;
            btnDong.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnDong.UseVisualStyleBackColor = false;
            btnDong.Click += btnDong_Click;
            // 
            // FormDangKyChuyenNganh
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 361);
            Controls.Add(lblTieuDe);
            Controls.Add(label1);
            Controls.Add(cboSinhVien);
            Controls.Add(label2);
            Controls.Add(cboKhoa);
            Controls.Add(label3);
            Controls.Add(cboChuyenNganh);
            Controls.Add(lblHienTai);
            Controls.Add(btnDangKy);
            Controls.Add(btnDong);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormDangKyChuyenNganh";
            Text = "Đăng Ký Chuyên Ngành";
            StartPosition = FormStartPosition.CenterParent;
            Load += FormDangKyChuyenNganh_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private Label label1;
        private ComboBox cboSinhVien;
        private Label label2;
        private ComboBox cboKhoa;
        private Label label3;
        private ComboBox cboChuyenNganh;
        private Label lblHienTai;
        private Button btnDangKy;
        private Button btnDong;
    }
}