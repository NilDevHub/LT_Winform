namespace QRCoder.GUI
{
    partial class FormSinhVien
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
            grpThongTin = new GroupBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtMaSV = new TextBox();
            txtLop = new TextBox();
            cboNganh = new ComboBox();
            menuStrip1 = new MenuStrip();
            traCứuSinhViênToolStripMenuItem = new ToolStripMenuItem();
            label4 = new Label();
            label5 = new Label();
            comboBox1 = new ComboBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            dgvSinhVien = new DataGridView();
            grpThongTin.SuspendLayout();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();
            // 
            // grpThongTin
            // 
            grpThongTin.Controls.Add(btnXoa);
            grpThongTin.Controls.Add(btnSua);
            grpThongTin.Controls.Add(btnThem);
            grpThongTin.Controls.Add(comboBox1);
            grpThongTin.Controls.Add(label5);
            grpThongTin.Controls.Add(cboNganh);
            grpThongTin.Controls.Add(txtLop);
            grpThongTin.Controls.Add(txtMaSV);
            grpThongTin.Controls.Add(label3);
            grpThongTin.Controls.Add(label2);
            grpThongTin.Controls.Add(label1);
            grpThongTin.Dock = DockStyle.Left;
            grpThongTin.Location = new Point(0, 74);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(250, 376);
            grpThongTin.TabIndex = 0;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông Tin Sinh Viên";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 50);
            label1.Name = "label1";
            label1.Size = new Size(43, 15);
            label1.TabIndex = 0;
            label1.Text = "Mã SV:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 100);
            label2.Name = "label2";
            label2.Size = new Size(30, 15);
            label2.TabIndex = 0;
            label2.Text = "Lớp:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 150);
            label3.Name = "label3";
            label3.Size = new Size(46, 15);
            label3.TabIndex = 0;
            label3.Text = "Ngành:";
            // 
            // txtMaSV
            // 
            txtMaSV.Location = new Point(80, 47);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(164, 23);
            txtMaSV.TabIndex = 1;
            // 
            // txtLop
            // 
            txtLop.Location = new Point(80, 97);
            txtLop.Name = "txtLop";
            txtLop.Size = new Size(164, 23);
            txtLop.TabIndex = 1;
            // 
            // cboNganh
            // 
            cboNganh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNganh.FormattingEnabled = true;
            cboNganh.Location = new Point(80, 147);
            cboNganh.Name = "cboNganh";
            cboNganh.Size = new Size(164, 23);
            cboNganh.TabIndex = 2;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { traCứuSinhViênToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // traCứuSinhViênToolStripMenuItem
            // 
            traCứuSinhViênToolStripMenuItem.Name = "traCứuSinhViênToolStripMenuItem";
            traCứuSinhViênToolStripMenuItem.Size = new Size(112, 20);
            traCứuSinhViênToolStripMenuItem.Text = "Tra Cứu Sinh Viên";
            // 
            // label4
            // 
            label4.BackColor = Color.RoyalBlue;
            label4.Dock = DockStyle.Top;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(0, 24);
            label4.Name = "label4";
            label4.Size = new Size(800, 50);
            label4.TabIndex = 2;
            label4.Text = "Danh Sách Sinh Viên";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 200);
            label5.Name = "label5";
            label5.Size = new Size(62, 15);
            label5.TabIndex = 3;
            label5.Text = "Khoá Học:";
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(80, 197);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(164, 23);
            comboBox1.TabIndex = 4;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(40, 164, 40);
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(12, 250);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(232, 30);
            btnThem.TabIndex = 5;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.DodgerBlue;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(12, 286);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(232, 30);
            btnSua.TabIndex = 5;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.Firebrick;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(12, 322);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(232, 30);
            btnXoa.TabIndex = 5;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = false;
            // 
            // dgvSinhVien
            // 
            dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSinhVien.Dock = DockStyle.Fill;
            dgvSinhVien.Location = new Point(250, 74);
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.Size = new Size(550, 376);
            dgvSinhVien.TabIndex = 3;
            // 
            // FormSinhVien
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvSinhVien);
            Controls.Add(grpThongTin);
            Controls.Add(label4);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FormSinhVien";
            Text = "Danh Sách Sinh Viên";
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpThongTin;
        private Label label2;
        private Label label1;
        private Label label3;
        private TextBox txtLop;
        private TextBox txtMaSV;
        private ComboBox cboNganh;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem traCứuSinhViênToolStripMenuItem;
        private Label label4;
        private Label label5;
        private Button btnThem;
        private ComboBox comboBox1;
        private Button btnSua;
        private Button btnXoa;
        private DataGridView dgvSinhVien;
    }
}
