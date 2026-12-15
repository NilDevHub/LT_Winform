
namespace Lab03_02
{
    partial class FormChiTietSinhVien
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
            lblDiemTB = new Label();
            lblGioiTinh = new Label();
            txtHoTen = new TextBox();
            lblHoTen = new Label();
            txtDiemTB = new TextBox();
            cboKhoa = new ComboBox();
            lblKhoa = new Label();
            dtpNgaySinh = new DateTimePicker();
            lblNgaySinh = new Label();
            txtMaSV = new TextBox();
            lblMaSV = new Label();
            rdoNam = new RadioButton();
            rdoNu = new RadioButton();
            btnLuu = new Button();
            btnHuy = new Button();
            SuspendLayout();
            // 
            // lblDiemTB
            // 
            lblDiemTB.AutoSize = true;
            lblDiemTB.Font = new Font("Segoe UI", 9F);
            lblDiemTB.Location = new Point(20, 240);
            lblDiemTB.Name = "lblDiemTB";
            lblDiemTB.Size = new Size(55, 15);
            lblDiemTB.TabIndex = 12;
            lblDiemTB.Text = "Điểm TB:";
            // 
            // lblGioiTinh
            // 
            lblGioiTinh.AutoSize = true;
            lblGioiTinh.Font = new Font("Segoe UI", 9F);
            lblGioiTinh.Location = new Point(20, 160);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Size = new Size(55, 15);
            lblGioiTinh.TabIndex = 11;
            lblGioiTinh.Text = "Giới tính:";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(89, 72);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(233, 23);
            txtHoTen.TabIndex = 10;
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Font = new Font("Segoe UI", 9F);
            lblHoTen.Location = new Point(20, 80);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(63, 15);
            lblHoTen.TabIndex = 9;
            lblHoTen.Text = "Họ và Tên:";
            // 
            // txtDiemTB
            // 
            txtDiemTB.Location = new Point(89, 232);
            txtDiemTB.Name = "txtDiemTB";
            txtDiemTB.Size = new Size(233, 23);
            txtDiemTB.TabIndex = 8;
            // 
            // cboKhoa
            // 
            cboKhoa.FormattingEnabled = true;
            cboKhoa.Items.AddRange(new object[] { "Công nghệ thông tin", "Quản trị kinh doanh", "Kỹ thuật Công trình", "Ngôn ngữ Anh", "Dược" });
            cboKhoa.Location = new Point(89, 192);
            cboKhoa.Name = "cboKhoa";
            cboKhoa.Size = new Size(233, 23);
            cboKhoa.TabIndex = 7;
            cboKhoa.Text = "Công nghệ thông tin";
            // 
            // lblKhoa
            // 
            lblKhoa.AutoSize = true;
            lblKhoa.Font = new Font("Segoe UI", 9F);
            lblKhoa.Location = new Point(20, 200);
            lblKhoa.Name = "lblKhoa";
            lblKhoa.Size = new Size(37, 15);
            lblKhoa.TabIndex = 6;
            lblKhoa.Text = "Khoa:";
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(89, 112);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(233, 23);
            dtpNgaySinh.TabIndex = 5;
            // 
            // lblNgaySinh
            // 
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Font = new Font("Segoe UI", 9F);
            lblNgaySinh.Location = new Point(20, 120);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(63, 15);
            lblNgaySinh.TabIndex = 4;
            lblNgaySinh.Text = "Ngày sinh:";
            // 
            // txtMaSV
            // 
            txtMaSV.Location = new Point(89, 32);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(233, 23);
            txtMaSV.TabIndex = 3;
            // 
            // lblMaSV
            // 
            lblMaSV.AutoSize = true;
            lblMaSV.Font = new Font("Segoe UI", 9F);
            lblMaSV.Location = new Point(20, 40);
            lblMaSV.Name = "lblMaSV";
            lblMaSV.Size = new Size(43, 15);
            lblMaSV.TabIndex = 2;
            lblMaSV.Text = "Mã SV:";
            // 
            // rdoNam
            // 
            rdoNam.AutoSize = true;
            rdoNam.Location = new Point(89, 156);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(51, 19);
            rdoNam.TabIndex = 1;
            rdoNam.Text = "Nam";
            // 
            // rdoNu
            // 
            rdoNu.AutoSize = true;
            rdoNu.Location = new Point(175, 156);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(41, 19);
            rdoNu.TabIndex = 0;
            rdoNu.Text = "Nữ";
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.LimeGreen;
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLuu.ForeColor = Color.White;
            btnLuu.Location = new Point(89, 261);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(90, 40);
            btnLuu.TabIndex = 13;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.LimeGreen;
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHuy.ForeColor = Color.White;
            btnHuy.Location = new Point(232, 261);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(90, 40);
            btnHuy.TabIndex = 13;
            btnHuy.Text = "Huỷ";
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += btnHuy_Click;
            // 
            // FormChiTietSinhVien
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(334, 308);
            Controls.Add(btnHuy);
            Controls.Add(btnLuu);
            Controls.Add(rdoNu);
            Controls.Add(rdoNam);
            Controls.Add(lblMaSV);
            Controls.Add(txtMaSV);
            Controls.Add(lblNgaySinh);
            Controls.Add(dtpNgaySinh);
            Controls.Add(lblKhoa);
            Controls.Add(cboKhoa);
            Controls.Add(txtDiemTB);
            Controls.Add(lblHoTen);
            Controls.Add(txtHoTen);
            Controls.Add(lblGioiTinh);
            Controls.Add(lblDiemTB);
            Name = "FormChiTietSinhVien";
            Text = "FormChiTietSinhVien";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDiemTB;
        private Label lblGioiTinh;
        private TextBox txtHoTen;
        private Label lblHoTen;
        private TextBox txtDiemTB;
        private ComboBox cboKhoa;
        private Label lblKhoa;
        private DateTimePicker dtpNgaySinh;
        private Label lblNgaySinh;
        private TextBox txtMaSV;
        private Label lblMaSV;
        private RadioButton rdoNam;
        private RadioButton rdoNu;
        private Button btnLuu;
        private Button btnHuy;
    }
}
