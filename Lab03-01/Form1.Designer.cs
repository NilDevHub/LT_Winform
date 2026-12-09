namespace Lab03_01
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
            dgvNV = new DataGridView();
            MaNV = new DataGridViewTextBoxColumn();
            TenNV = new DataGridViewTextBoxColumn();
            LuongCB = new DataGridViewTextBoxColumn();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnDong = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvNV).BeginInit();
            SuspendLayout();
            // 
            // dgvNV
            // 
            dgvNV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNV.Columns.AddRange(new DataGridViewColumn[] { MaNV, TenNV, LuongCB });
            dgvNV.Location = new Point(12, 12);
            dgvNV.Name = "dgvNV";
            dgvNV.RowHeadersVisible = false;
            dgvNV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNV.Size = new Size(400, 200);
            dgvNV.TabIndex = 0;
            // 
            // MaNV
            // 
            MaNV.HeaderText = "Mã NV";
            MaNV.Name = "MaNV";
            // 
            // TenNV
            // 
            TenNV.HeaderText = "Tên NV";
            TenNV.Name = "TenNV";
            TenNV.Width = 150;
            // 
            // LuongCB
            // 
            LuongCB.HeaderText = "Lương CB";
            LuongCB.Name = "LuongCB";
            LuongCB.Width = 150;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(418, 12);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(154, 23);
            btnThem.TabIndex = 1;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(418, 41);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(154, 23);
            btnSua.TabIndex = 1;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(418, 70);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(154, 23);
            btnXoa.TabIndex = 1;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnDong
            // 
            btnDong.Location = new Point(418, 99);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(154, 23);
            btnDong.TabIndex = 1;
            btnDong.Text = "Đóng";
            btnDong.UseVisualStyleBackColor = true;
            btnDong.Click += btnDong_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 261);
            Controls.Add(btnDong);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(dgvNV);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvNV).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvNV;
        private DataGridViewTextBoxColumn MaNV;
        private DataGridViewTextBoxColumn TenNV;
        private DataGridViewTextBoxColumn LuongCB;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnDong;
    }
}
