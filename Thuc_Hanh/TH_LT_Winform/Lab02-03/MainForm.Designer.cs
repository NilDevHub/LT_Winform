namespace Lab02_03
{
    partial class MainForm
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
            lblTenPhim = new Label();
            cboPhim = new ComboBox();
            label1 = new Label();
            lblGheDaChon = new Label();
            label2 = new Label();
            lblTongTien = new Label();
            pnlSoDoGhe = new Panel();
            lblColor = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            btnXacNhan = new Button();
            btnHuy = new Button();
            SuspendLayout();
            // 
            // lblTenPhim
            // 
            lblTenPhim.AutoSize = true;
            lblTenPhim.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTenPhim.Location = new Point(12, 27);
            lblTenPhim.Name = "lblTenPhim";
            lblTenPhim.Size = new Size(38, 15);
            lblTenPhim.TabIndex = 2;
            lblTenPhim.Text = "Phim:";
            // 
            // cboPhim
            // 
            cboPhim.FormattingEnabled = true;
            cboPhim.Items.AddRange(new object[] { "Avatar: Dòng Chảy Của Cát", "Người Nhện: Đa Vũ Trụ", "Elio", "Lật Mặt 8" });
            cboPhim.Location = new Point(56, 19);
            cboPhim.Name = "cboPhim";
            cboPhim.Size = new Size(306, 23);
            cboPhim.TabIndex = 3;
            cboPhim.Text = "Avatar: Dòng Chảy Của Cát";
            cboPhim.SelectedIndexChanged += cboPhim_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(485, 48);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 2;
            label1.Text = "Phim:";
            // 
            // lblGheDaChon
            // 
            lblGheDaChon.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGheDaChon.Location = new Point(485, 64);
            lblGheDaChon.Name = "lblGheDaChon";
            lblGheDaChon.Size = new Size(187, 55);
            lblGheDaChon.TabIndex = 2;
            lblGheDaChon.Text = "(chưa chọn ghế nào)";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(485, 119);
            label2.Name = "label2";
            label2.Size = new Size(63, 15);
            label2.TabIndex = 2;
            label2.Text = "Tổng tiền:";
            // 
            // lblTongTien
            // 
            lblTongTien.AutoSize = true;
            lblTongTien.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTongTien.ForeColor = Color.Red;
            lblTongTien.Location = new Point(485, 150);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(38, 30);
            lblTongTien.TabIndex = 2;
            lblTongTien.Text = "0đ";
            // 
            // pnlSoDoGhe
            // 
            pnlSoDoGhe.Location = new Point(12, 64);
            pnlSoDoGhe.Name = "pnlSoDoGhe";
            pnlSoDoGhe.Size = new Size(450, 250);
            pnlSoDoGhe.TabIndex = 4;
            // 
            // lblColor
            // 
            lblColor.BackColor = Color.Red;
            lblColor.BorderStyle = BorderStyle.FixedSingle;
            lblColor.Location = new Point(240, 372);
            lblColor.Name = "lblColor";
            lblColor.Size = new Size(30, 30);
            lblColor.TabIndex = 5;
            // 
            // label3
            // 
            label3.BackColor = Color.Yellow;
            label3.BorderStyle = BorderStyle.FixedSingle;
            label3.Location = new Point(128, 372);
            label3.Name = "label3";
            label3.Size = new Size(30, 30);
            label3.TabIndex = 5;
            // 
            // label4
            // 
            label4.BackColor = Color.White;
            label4.BorderStyle = BorderStyle.FixedSingle;
            label4.Location = new Point(16, 372);
            label4.Name = "label4";
            label4.Size = new Size(30, 30);
            label4.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(52, 379);
            label5.Name = "label5";
            label5.Size = new Size(38, 15);
            label5.TabIndex = 2;
            label5.Text = "Trống";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(164, 379);
            label6.Name = "label6";
            label6.Size = new Size(65, 15);
            label6.TabIndex = 2;
            label6.Text = "Đang chọn";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(276, 379);
            label7.Name = "label7";
            label7.Size = new Size(44, 15);
            label7.TabIndex = 2;
            label7.Text = "Đã bán";
            // 
            // btnXacNhan
            // 
            btnXacNhan.BackColor = Color.LimeGreen;
            btnXacNhan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXacNhan.ForeColor = Color.White;
            btnXacNhan.Location = new Point(485, 211);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Size = new Size(187, 47);
            btnXacNhan.TabIndex = 6;
            btnXacNhan.Text = "Xác nhận đặt vé";
            btnXacNhan.UseVisualStyleBackColor = false;
            btnXacNhan.Click += btnXacNhan_Click;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.DarkGray;
            btnHuy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHuy.ForeColor = Color.White;
            btnHuy.Location = new Point(485, 264);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(187, 47);
            btnHuy.TabIndex = 6;
            btnHuy.Text = "Huỷ chọn ghế";
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += btnHuy_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 411);
            Controls.Add(btnHuy);
            Controls.Add(btnXacNhan);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(lblColor);
            Controls.Add(pnlSoDoGhe);
            Controls.Add(cboPhim);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(lblGheDaChon);
            Controls.Add(lblTongTien);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblTenPhim);
            Margin = new Padding(2, 1, 2, 1);
            Name = "MainForm";
            Text = "Đặt Vé Xem Phim";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblTenPhim;
        private ComboBox cboPhim;
        private Label label1;
        private Label lblGheDaChon;
        private Label label2;
        private Label lblTongTien;
        private Panel pnlSoDoGhe;
        private Label lblColor;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Button btnXacNhan;
        private Button btnHuy;
    }
}
