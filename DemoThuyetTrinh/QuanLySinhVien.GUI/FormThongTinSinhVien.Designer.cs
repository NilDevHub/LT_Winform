namespace QuanLySinhVien.GUI
{
    partial class FormThongTinSinhVien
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
            lblTitleMaSV = new Label();
            lblTitleHoTen = new Label();
            lblTitleNgaySinh = new Label();
            lblTitleGioiTinh = new Label();
            lblTitleDiemTB = new Label();
            lblTitleChuyenNganh = new Label();
            lblTitleKhoa = new Label();
            lblMaSV = new Label();
            lblHoTen = new Label();
            lblNgaySinh = new Label();
            lblGioiTinh = new Label();
            lblDiemTB = new Label();
            lblChuyenNganh = new Label();
            lblKhoa = new Label();
            lblTitleQR = new Label();
            picQRCode = new PictureBox();
            btnDong = new Button();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picQRCode).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.BackColor = Color.LightSkyBlue;
            lblTieuDe.Dock = DockStyle.Top;
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.ForeColor = Color.DarkBlue;
            lblTieuDe.Location = new Point(0, 0);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(680, 61);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "THÔNG TIN SINH VIÊN";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpThongTin
            // 
            grpThongTin.Controls.Add(lblKhoa);
            grpThongTin.Controls.Add(lblTitleKhoa);
            grpThongTin.Controls.Add(lblChuyenNganh);
            grpThongTin.Controls.Add(lblTitleChuyenNganh);
            grpThongTin.Controls.Add(lblDiemTB);
            grpThongTin.Controls.Add(lblTitleDiemTB);
            grpThongTin.Controls.Add(lblGioiTinh);
            grpThongTin.Controls.Add(lblTitleGioiTinh);
            grpThongTin.Controls.Add(lblNgaySinh);
            grpThongTin.Controls.Add(lblTitleNgaySinh);
            grpThongTin.Controls.Add(lblHoTen);
            grpThongTin.Controls.Add(lblTitleHoTen);
            grpThongTin.Controls.Add(lblMaSV);
            grpThongTin.Controls.Add(lblTitleMaSV);
            grpThongTin.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            grpThongTin.Location = new Point(20, 80);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(375, 290);
            grpThongTin.TabIndex = 1;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Chi tiết sinh viên";
            // 
            // lblTitleMaSV
            // 
            lblTitleMaSV.AutoSize = true;
            lblTitleMaSV.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitleMaSV.Location = new Point(18, 35);
            lblTitleMaSV.Name = "lblTitleMaSV";
            lblTitleMaSV.Size = new Size(55, 19);
            lblTitleMaSV.TabIndex = 0;
            lblTitleMaSV.Text = "Mã SV:";
            // 
            // lblMaSV
            // 
            lblMaSV.AutoSize = true;
            lblMaSV.Font = new Font("Segoe UI", 10F);
            lblMaSV.Location = new Point(125, 35);
            lblMaSV.Name = "lblMaSV";
            lblMaSV.Size = new Size(34, 19);
            lblMaSV.TabIndex = 1;
            lblMaSV.Text = "...";
            // 
            // lblTitleHoTen
            // 
            lblTitleHoTen.AutoSize = true;
            lblTitleHoTen.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitleHoTen.Location = new Point(18, 70);
            lblTitleHoTen.Name = "lblTitleHoTen";
            lblTitleHoTen.Size = new Size(57, 19);
            lblTitleHoTen.TabIndex = 2;
            lblTitleHoTen.Text = "Họ tên:";
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Font = new Font("Segoe UI", 10F);
            lblHoTen.Location = new Point(125, 70);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(34, 19);
            lblHoTen.TabIndex = 3;
            lblHoTen.Text = "...";
            // 
            // lblTitleNgaySinh
            // 
            lblTitleNgaySinh.AutoSize = true;
            lblTitleNgaySinh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitleNgaySinh.Location = new Point(18, 105);
            lblTitleNgaySinh.Name = "lblTitleNgaySinh";
            lblTitleNgaySinh.Size = new Size(78, 19);
            lblTitleNgaySinh.TabIndex = 4;
            lblTitleNgaySinh.Text = "Ngày sinh:";
            // 
            // lblNgaySinh
            // 
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Font = new Font("Segoe UI", 10F);
            lblNgaySinh.Location = new Point(125, 105);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(34, 19);
            lblNgaySinh.TabIndex = 5;
            lblNgaySinh.Text = "...";
            // 
            // lblTitleGioiTinh
            // 
            lblTitleGioiTinh.AutoSize = true;
            lblTitleGioiTinh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitleGioiTinh.Location = new Point(18, 140);
            lblTitleGioiTinh.Name = "lblTitleGioiTinh";
            lblTitleGioiTinh.Size = new Size(69, 19);
            lblTitleGioiTinh.TabIndex = 6;
            lblTitleGioiTinh.Text = "Giới tính:";
            // 
            // lblGioiTinh
            // 
            lblGioiTinh.AutoSize = true;
            lblGioiTinh.Font = new Font("Segoe UI", 10F);
            lblGioiTinh.Location = new Point(125, 140);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Size = new Size(34, 19);
            lblGioiTinh.TabIndex = 7;
            lblGioiTinh.Text = "...";
            // 
            // lblTitleDiemTB
            // 
            lblTitleDiemTB.AutoSize = true;
            lblTitleDiemTB.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitleDiemTB.Location = new Point(18, 175);
            lblTitleDiemTB.Name = "lblTitleDiemTB";
            lblTitleDiemTB.Size = new Size(67, 19);
            lblTitleDiemTB.TabIndex = 8;
            lblTitleDiemTB.Text = "Điểm TB:";
            // 
            // lblDiemTB
            // 
            lblDiemTB.AutoSize = true;
            lblDiemTB.Font = new Font("Segoe UI", 10F);
            lblDiemTB.Location = new Point(125, 175);
            lblDiemTB.Name = "lblDiemTB";
            lblDiemTB.Size = new Size(34, 19);
            lblDiemTB.TabIndex = 9;
            lblDiemTB.Text = "...";
            // 
            // lblTitleChuyenNganh
            // 
            lblTitleChuyenNganh.AutoSize = true;
            lblTitleChuyenNganh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitleChuyenNganh.Location = new Point(18, 210);
            lblTitleChuyenNganh.Name = "lblTitleChuyenNganh";
            lblTitleChuyenNganh.Size = new Size(85, 19);
            lblTitleChuyenNganh.TabIndex = 10;
            lblTitleChuyenNganh.Text = "Ngành học:";
            // 
            // lblChuyenNganh
            // 
            lblChuyenNganh.AutoSize = true;
            lblChuyenNganh.Font = new Font("Segoe UI", 10F);
            lblChuyenNganh.Location = new Point(125, 210);
            lblChuyenNganh.Name = "lblChuyenNganh";
            lblChuyenNganh.Size = new Size(34, 19);
            lblChuyenNganh.TabIndex = 11;
            lblChuyenNganh.Text = "...";
            // 
            // lblTitleKhoa
            // 
            lblTitleKhoa.AutoSize = true;
            lblTitleKhoa.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitleKhoa.Location = new Point(18, 245);
            lblTitleKhoa.Name = "lblTitleKhoa";
            lblTitleKhoa.Size = new Size(47, 19);
            lblTitleKhoa.TabIndex = 12;
            lblTitleKhoa.Text = "Khoa:";
            // 
            // lblKhoa
            // 
            lblKhoa.AutoSize = true;
            lblKhoa.Font = new Font("Segoe UI", 10F);
            lblKhoa.Location = new Point(125, 245);
            lblKhoa.Name = "lblKhoa";
            lblKhoa.Size = new Size(34, 19);
            lblKhoa.TabIndex = 13;
            lblKhoa.Text = "...";
            // 
            // lblTitleQR
            // 
            lblTitleQR.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitleQR.ForeColor = Color.DarkBlue;
            lblTitleQR.Location = new Point(415, 165);
            lblTitleQR.Name = "lblTitleQR";
            lblTitleQR.Size = new Size(240, 23);
            lblTitleQR.TabIndex = 2;
            lblTitleQR.Text = "Mã QR Sinh Viên";
            lblTitleQR.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // picQRCode
            // 
            picQRCode.BorderStyle = BorderStyle.FixedSingle;
            picQRCode.Location = new Point(415, 192);
            picQRCode.Name = "picQRCode";
            picQRCode.Size = new Size(240, 240);
            picQRCode.SizeMode = PictureBoxSizeMode.Zoom;
            picQRCode.TabIndex = 3;
            picQRCode.TabStop = false;
            // 
            // btnDong
            // 
            btnDong.BackColor = Color.DarkGray;
            btnDong.FlatStyle = FlatStyle.Flat;
            btnDong.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDong.ForeColor = Color.White;
            btnDong.Location = new Point(20, 390);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(110, 42);
            btnDong.TabIndex = 4;
            btnDong.Text = "Đóng";
            btnDong.UseVisualStyleBackColor = false;
            btnDong.Click += btnDong_Click;
            // 
            // FormThongTinSinhVien
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnDong;
            ClientSize = new Size(680, 455);
            Controls.Add(btnDong);
            Controls.Add(picQRCode);
            Controls.Add(lblTitleQR);
            Controls.Add(grpThongTin);
            Controls.Add(lblTieuDe);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormThongTinSinhVien";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thông Tin Sinh Viên";
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picQRCode).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private GroupBox grpThongTin;
        private Label lblTitleMaSV;
        private Label lblTitleHoTen;
        private Label lblTitleNgaySinh;
        private Label lblTitleGioiTinh;
        private Label lblTitleDiemTB;
        private Label lblTitleChuyenNganh;
        private Label lblTitleKhoa;
        private Label lblMaSV;
        private Label lblHoTen;
        private Label lblNgaySinh;
        private Label lblGioiTinh;
        private Label lblDiemTB;
        private Label lblChuyenNganh;
        private Label lblKhoa;
        private Label lblTitleQR;
        private PictureBox picQRCode;
        private Button btnDong;
    }
}