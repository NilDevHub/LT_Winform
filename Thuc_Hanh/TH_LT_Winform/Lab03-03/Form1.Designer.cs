namespace Lab03_03
{
    partial class Form1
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
            pnlMenu = new Panel();
            trackBarDoDay = new TrackBar();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            pnlMauDangChon = new Panel();
            btnChonMau = new Button();
            btnLuuAnh = new Button();
            btnXoaTatCa = new Button();
            btnCucTay = new Button();
            btnHinhTron = new Button();
            btnHinhChuNhat = new Button();
            btnDuongThang = new Button();
            btnButVe = new Button();
            picCanvas = new PictureBox();
            colorDialog1 = new ColorDialog();
            saveFileDialog1 = new SaveFileDialog();
            pnlMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarDoDay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picCanvas).BeginInit();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.Controls.Add(trackBarDoDay);
            pnlMenu.Controls.Add(label3);
            pnlMenu.Controls.Add(label2);
            pnlMenu.Controls.Add(label1);
            pnlMenu.Controls.Add(pnlMauDangChon);
            pnlMenu.Controls.Add(btnChonMau);
            pnlMenu.Controls.Add(btnLuuAnh);
            pnlMenu.Controls.Add(btnXoaTatCa);
            pnlMenu.Controls.Add(btnCucTay);
            pnlMenu.Controls.Add(btnHinhTron);
            pnlMenu.Controls.Add(btnHinhChuNhat);
            pnlMenu.Controls.Add(btnDuongThang);
            pnlMenu.Controls.Add(btnButVe);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(159, 461);
            pnlMenu.TabIndex = 0;
            // 
            // trackBarDoDay
            // 
            trackBarDoDay.Location = new Point(12, 293);
            trackBarDoDay.Maximum = 30;
            trackBarDoDay.Minimum = 1;
            trackBarDoDay.Name = "trackBarDoDay";
            trackBarDoDay.Size = new Size(141, 45);
            trackBarDoDay.TabIndex = 3;
            trackBarDoDay.Value = 3;
            trackBarDoDay.Scroll += trackBarDoDay_Scroll;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 341);
            label3.Name = "label3";
            label3.Size = new Size(56, 15);
            label3.TabIndex = 2;
            label3.Text = "Độ dày: 3";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 275);
            label2.Name = "label2";
            label2.Size = new Size(70, 15);
            label2.TabIndex = 2;
            label2.Text = "Độ dày nét:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 214);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 2;
            label1.Text = "Màu vẽ:";
            // 
            // pnlMauDangChon
            // 
            pnlMauDangChon.Location = new Point(12, 232);
            pnlMauDangChon.Name = "pnlMauDangChon";
            pnlMauDangChon.Size = new Size(50, 40);
            pnlMauDangChon.TabIndex = 1;
            // 
            // btnChonMau
            // 
            btnChonMau.BackColor = Color.White;
            btnChonMau.FlatStyle = FlatStyle.Flat;
            btnChonMau.Location = new Point(68, 232);
            btnChonMau.Name = "btnChonMau";
            btnChonMau.Size = new Size(85, 40);
            btnChonMau.TabIndex = 0;
            btnChonMau.Text = "Chọn Màu";
            btnChonMau.UseVisualStyleBackColor = false;
            btnChonMau.Click += btnChonMau_Click;
            // 
            // btnLuuAnh
            // 
            btnLuuAnh.BackColor = Color.LimeGreen;
            btnLuuAnh.FlatStyle = FlatStyle.Flat;
            btnLuuAnh.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLuuAnh.ForeColor = Color.White;
            btnLuuAnh.Location = new Point(12, 400);
            btnLuuAnh.Name = "btnLuuAnh";
            btnLuuAnh.Size = new Size(141, 35);
            btnLuuAnh.TabIndex = 0;
            btnLuuAnh.Text = "Lưu Ảnh";
            btnLuuAnh.UseVisualStyleBackColor = false;
            btnLuuAnh.Click += btnLuuAnh_Click;
            // 
            // btnXoaTatCa
            // 
            btnXoaTatCa.BackColor = Color.Red;
            btnXoaTatCa.FlatStyle = FlatStyle.Flat;
            btnXoaTatCa.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoaTatCa.ForeColor = Color.White;
            btnXoaTatCa.Location = new Point(12, 359);
            btnXoaTatCa.Name = "btnXoaTatCa";
            btnXoaTatCa.Size = new Size(141, 35);
            btnXoaTatCa.TabIndex = 0;
            btnXoaTatCa.Text = "Xoá Tất Cả";
            btnXoaTatCa.UseVisualStyleBackColor = false;
            btnXoaTatCa.Click += btnXoaTatCa_Click;
            // 
            // btnCucTay
            // 
            btnCucTay.BackColor = Color.White;
            btnCucTay.FlatStyle = FlatStyle.Flat;
            btnCucTay.Location = new Point(12, 176);
            btnCucTay.Name = "btnCucTay";
            btnCucTay.Size = new Size(141, 35);
            btnCucTay.TabIndex = 0;
            btnCucTay.Text = "Cục Tẩy";
            btnCucTay.UseVisualStyleBackColor = false;
            btnCucTay.Click += btnCucTay_Click;
            // 
            // btnHinhTron
            // 
            btnHinhTron.BackColor = Color.White;
            btnHinhTron.FlatStyle = FlatStyle.Flat;
            btnHinhTron.Location = new Point(12, 135);
            btnHinhTron.Name = "btnHinhTron";
            btnHinhTron.Size = new Size(141, 35);
            btnHinhTron.TabIndex = 0;
            btnHinhTron.Text = "Hình Tròn";
            btnHinhTron.UseVisualStyleBackColor = false;
            btnHinhTron.Click += btnHinhTron_Click;
            // 
            // btnHinhChuNhat
            // 
            btnHinhChuNhat.BackColor = Color.White;
            btnHinhChuNhat.FlatStyle = FlatStyle.Flat;
            btnHinhChuNhat.Location = new Point(12, 94);
            btnHinhChuNhat.Name = "btnHinhChuNhat";
            btnHinhChuNhat.Size = new Size(141, 35);
            btnHinhChuNhat.TabIndex = 0;
            btnHinhChuNhat.Text = "Hình Chữ Nhật";
            btnHinhChuNhat.UseVisualStyleBackColor = false;
            btnHinhChuNhat.Click += btnHinhChuNhat_Click;
            // 
            // btnDuongThang
            // 
            btnDuongThang.BackColor = Color.White;
            btnDuongThang.FlatStyle = FlatStyle.Flat;
            btnDuongThang.Location = new Point(12, 53);
            btnDuongThang.Name = "btnDuongThang";
            btnDuongThang.Size = new Size(141, 35);
            btnDuongThang.TabIndex = 0;
            btnDuongThang.Text = "Đường Thẳng";
            btnDuongThang.UseVisualStyleBackColor = false;
            btnDuongThang.Click += btnDuongThang_Click;
            // 
            // btnButVe
            // 
            btnButVe.BackColor = Color.White;
            btnButVe.FlatStyle = FlatStyle.Flat;
            btnButVe.Location = new Point(12, 12);
            btnButVe.Name = "btnButVe";
            btnButVe.Size = new Size(141, 35);
            btnButVe.TabIndex = 0;
            btnButVe.Text = "Bút Vẽ";
            btnButVe.UseVisualStyleBackColor = false;
            btnButVe.Click += btnButVe_Click;
            // 
            // picCanvas
            // 
            picCanvas.BackColor = Color.White;
            picCanvas.Dock = DockStyle.Fill;
            picCanvas.Location = new Point(159, 0);
            picCanvas.Name = "picCanvas";
            picCanvas.Size = new Size(1125, 461);
            picCanvas.TabIndex = 0;
            picCanvas.TabStop = false;
            picCanvas.Paint += picCanvas_Paint;
            picCanvas.MouseDown += picCanvas_MouseDown;
            picCanvas.MouseMove += picCanvas_MouseMove;
            picCanvas.MouseUp += picCanvas_MouseUp;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1284, 461);
            Controls.Add(picCanvas);
            Controls.Add(pnlMenu);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            pnlMenu.ResumeLayout(false);
            pnlMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarDoDay).EndInit();
            ((System.ComponentModel.ISupportInitialize)picCanvas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMenu;
        private PictureBox picCanvas;
        private Button btnCucTay;
        private Button btnHinhTron;
        private Button btnHinhChuNhat;
        private Button btnDuongThang;
        private Button btnButVe;
        private Panel pnlMauDangChon;
        private Label label1;
        private Button btnChonMau;
        private TrackBar trackBarDoDay;
        private Label label2;
        private Label label3;
        private Button btnLuuAnh;
        private Button btnXoaTatCa;
        private ColorDialog colorDialog1;
        private SaveFileDialog saveFileDialog1;
    }
}
