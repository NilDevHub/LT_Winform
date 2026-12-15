namespace Lab03_01
{
    partial class FormQuanLyKhoaHoc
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            lstKhoaHoc = new ListView();
            txtMaKH = new TextBox();
            tztTenKH = new TextBox();
            numTinChi = new NumericUpDown();
            btnThem = new Button();
            ((System.ComponentModel.ISupportInitialize)numTinChi).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 10);
            label1.Name = "label1";
            label1.Size = new Size(79, 15);
            label1.TabIndex = 0;
            label1.Text = "Mã khoá học:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 40);
            label2.Name = "label2";
            label2.Size = new Size(81, 15);
            label2.TabIndex = 0;
            label2.Text = "Tên khoá học:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 70);
            label3.Name = "label3";
            label3.Size = new Size(59, 15);
            label3.TabIndex = 0;
            label3.Text = "Số tín chỉ:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(20, 100);
            label4.Name = "label4";
            label4.Size = new Size(119, 15);
            label4.TabIndex = 0;
            label4.Text = "Danh sách khoá học:";
            // 
            // lstKhoaHoc
            // 
            lstKhoaHoc.Location = new Point(20, 118);
            lstKhoaHoc.Name = "lstKhoaHoc";
            lstKhoaHoc.Size = new Size(352, 281);
            lstKhoaHoc.TabIndex = 1;
            lstKhoaHoc.UseCompatibleStateImageBehavior = false;
            // 
            // txtMaKH
            // 
            txtMaKH.Location = new Point(105, 7);
            txtMaKH.Name = "txtMaKH";
            txtMaKH.Size = new Size(267, 23);
            txtMaKH.TabIndex = 2;
            // 
            // tztTenKH
            // 
            tztTenKH.Location = new Point(105, 37);
            tztTenKH.Name = "tztTenKH";
            tztTenKH.Size = new Size(267, 23);
            tztTenKH.TabIndex = 2;
            // 
            // numTinChi
            // 
            numTinChi.Location = new Point(105, 68);
            numTinChi.Name = "numTinChi";
            numTinChi.Size = new Size(120, 23);
            numTinChi.TabIndex = 3;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.LimeGreen;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(231, 66);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(141, 46);
            btnThem.TabIndex = 4;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            // 
            // FormQuanLyKhoaHoc
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 411);
            Controls.Add(btnThem);
            Controls.Add(numTinChi);
            Controls.Add(tztTenKH);
            Controls.Add(txtMaKH);
            Controls.Add(lstKhoaHoc);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormQuanLyKhoaHoc";
            Text = "FormQuanLyKhoaHoc";
            ((System.ComponentModel.ISupportInitialize)numTinChi).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private ListView lstKhoaHoc;
        private TextBox txtMaKH;
        private TextBox tztTenKH;
        private NumericUpDown numTinChi;
        private Button btnThem;
    }
}