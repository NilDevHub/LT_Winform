namespace Lab02_01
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
            lblSo1 = new Label();
            lblSo2 = new Label();
            txtSo1 = new TextBox();
            txtSo2 = new TextBox();
            btnCong = new Button();
            btnTru = new Button();
            btnNhan = new Button();
            btnChia = new Button();
            lblKetQua = new Label();
            btnXoaLichSu = new Button();
            lblLichSu = new Label();
            lstLichSu = new ListBox();
            SuspendLayout();
            // 
            // lblSo1
            // 
            lblSo1.AutoSize = true;
            lblSo1.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSo1.Location = new Point(40, 16);
            lblSo1.Name = "lblSo1";
            lblSo1.Size = new Size(67, 19);
            lblSo1.TabIndex = 0;
            lblSo1.Text = "Số thứ 1:";
            // 
            // lblSo2
            // 
            lblSo2.AutoSize = true;
            lblSo2.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSo2.Location = new Point(40, 46);
            lblSo2.Name = "lblSo2";
            lblSo2.Size = new Size(67, 19);
            lblSo2.TabIndex = 0;
            lblSo2.Text = "Số thứ 2:";
            // 
            // txtSo1
            // 
            txtSo1.Location = new Point(113, 12);
            txtSo1.Name = "txtSo1";
            txtSo1.Size = new Size(227, 23);
            txtSo1.TabIndex = 1;
            // 
            // txtSo2
            // 
            txtSo2.Location = new Point(113, 42);
            txtSo2.Name = "txtSo2";
            txtSo2.Size = new Size(227, 23);
            txtSo2.TabIndex = 1;
            // 
            // btnCong
            // 
            btnCong.Location = new Point(40, 100);
            btnCong.Name = "btnCong";
            btnCong.Size = new Size(60, 50);
            btnCong.TabIndex = 2;
            btnCong.Text = "+";
            btnCong.UseVisualStyleBackColor = true;
            btnCong.Click += btnCong_Click;
            // 
            // btnTru
            // 
            btnTru.Location = new Point(120, 100);
            btnTru.Name = "btnTru";
            btnTru.Size = new Size(60, 50);
            btnTru.TabIndex = 2;
            btnTru.Text = "-";
            btnTru.UseVisualStyleBackColor = true;
            btnTru.Click += btnTru_Click;
            // 
            // btnNhan
            // 
            btnNhan.Location = new Point(200, 100);
            btnNhan.Name = "btnNhan";
            btnNhan.Size = new Size(60, 50);
            btnNhan.TabIndex = 2;
            btnNhan.Text = "x";
            btnNhan.UseVisualStyleBackColor = true;
            btnNhan.Click += btnNhan_Click;
            // 
            // btnChia
            // 
            btnChia.Location = new Point(280, 100);
            btnChia.Name = "btnChia";
            btnChia.Size = new Size(60, 50);
            btnChia.TabIndex = 2;
            btnChia.Text = "/";
            btnChia.UseVisualStyleBackColor = true;
            btnChia.Click += btnChia_Click;
            // 
            // lblKetQua
            // 
            lblKetQua.AutoSize = true;
            lblKetQua.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblKetQua.ForeColor = SystemColors.Highlight;
            lblKetQua.Location = new Point(40, 170);
            lblKetQua.Name = "lblKetQua";
            lblKetQua.Size = new Size(70, 19);
            lblKetQua.TabIndex = 3;
            lblKetQua.Text = "Kết quả: ";
            // 
            // btnXoaLichSu
            // 
            btnXoaLichSu.Location = new Point(265, 166);
            btnXoaLichSu.Name = "btnXoaLichSu";
            btnXoaLichSu.Size = new Size(75, 23);
            btnXoaLichSu.TabIndex = 4;
            btnXoaLichSu.Text = "Xoá lịch sử";
            btnXoaLichSu.UseVisualStyleBackColor = true;
            btnXoaLichSu.Click += btnXoaLichSu_Click;
            // 
            // lblLichSu
            // 
            lblLichSu.AutoSize = true;
            lblLichSu.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLichSu.Location = new Point(40, 200);
            lblLichSu.Name = "lblLichSu";
            lblLichSu.Size = new Size(126, 19);
            lblLichSu.TabIndex = 0;
            lblLichSu.Text = "Lịch sử tính toán: ";
            // 
            // lstLichSu
            // 
            lstLichSu.FormattingEnabled = true;
            lstLichSu.Location = new Point(40, 222);
            lstLichSu.Name = "lstLichSu";
            lstLichSu.Size = new Size(300, 79);
            lstLichSu.TabIndex = 5;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 331);
            Controls.Add(lstLichSu);
            Controls.Add(btnXoaLichSu);
            Controls.Add(lblKetQua);
            Controls.Add(btnChia);
            Controls.Add(btnNhan);
            Controls.Add(btnTru);
            Controls.Add(btnCong);
            Controls.Add(txtSo2);
            Controls.Add(txtSo1);
            Controls.Add(lblLichSu);
            Controls.Add(lblSo2);
            Controls.Add(lblSo1);
            Name = "MainForm";
            Text = "Máy Tính 4 Phép Tính";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSo1;
        private Label lblSo2;
        private TextBox txtSo1;
        private TextBox txtSo2;
        private Button btnCong;
        private Button btnTru;
        private Button btnNhan;
        private Button btnChia;
        private Label lblKetQua;
        private Button btnXoaLichSu;
        private Label lblLichSu;
        private ListBox lstLichSu;
    }
}
