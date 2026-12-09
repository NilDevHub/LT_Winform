namespace Tuan4
{
    partial class Form1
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
            dgvDiem = new DataGridView();
            MaSV = new DataGridViewTextBoxColumn();
            HoTen = new DataGridViewTextBoxColumn();
            Diem = new DataGridViewTextBoxColumn();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtHo = new TextBox();
            txtTen = new TextBox();
            txtDiem = new TextBox();
            btnSua = new Button();
            btnXoa = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDiem).BeginInit();
            SuspendLayout();
            // 
            // dgvDiem
            // 
            dgvDiem.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDiem.Columns.AddRange(new DataGridViewColumn[] { MaSV, HoTen, Diem });
            dgvDiem.Location = new Point(12, 12);
            dgvDiem.Name = "dgvDiem";
            dgvDiem.RowHeadersVisible = false;
            dgvDiem.Size = new Size(371, 220);
            dgvDiem.TabIndex = 0;
            dgvDiem.CellClick += dgvDiem_CellClick;
            // 
            // MaSV
            // 
            MaSV.HeaderText = "Mã SV";
            MaSV.Name = "MaSV";
            // 
            // HoTen
            // 
            HoTen.HeaderText = "Họ và Tên";
            HoTen.Name = "HoTen";
            // 
            // Diem
            // 
            Diem.HeaderText = "Điểm";
            Diem.Name = "Diem";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(422, 12);
            label1.Name = "label1";
            label1.Size = new Size(43, 15);
            label1.TabIndex = 1;
            label1.Text = "Mã SV:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(422, 48);
            label2.Name = "label2";
            label2.Size = new Size(63, 15);
            label2.TabIndex = 1;
            label2.Text = "Họ và Tên:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(422, 86);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 1;
            label3.Text = "Điểm:";
            // 
            // txtHo
            // 
            txtHo.Location = new Point(507, 4);
            txtHo.Name = "txtHo";
            txtHo.Size = new Size(203, 23);
            txtHo.TabIndex = 2;
            // 
            // txtTen
            // 
            txtTen.Location = new Point(507, 40);
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(203, 23);
            txtTen.TabIndex = 2;
            // 
            // txtDiem
            // 
            txtDiem.Location = new Point(507, 78);
            txtDiem.Name = "txtDiem";
            txtDiem.Size = new Size(203, 23);
            txtDiem.TabIndex = 2;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(477, 209);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(75, 23);
            btnSua.TabIndex = 3;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(635, 209);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(75, 23);
            btnXoa.TabIndex = 3;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(722, 244);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(txtDiem);
            Controls.Add(txtTen);
            Controls.Add(txtHo);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvDiem);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDiem).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvDiem;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtHo;
        private TextBox txtTen;
        private TextBox txtDiem;
        private Button btnSua;
        private Button btnXoa;
        private DataGridViewTextBoxColumn MaSV;
        private DataGridViewTextBoxColumn HoTen;
        private DataGridViewTextBoxColumn Diem;
    }
}