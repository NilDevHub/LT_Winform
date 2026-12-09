namespace Lab03_01
{
    partial class Form2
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
            lblMaNV = new Label();
            lblTenNV = new Label();
            lblLuongCB = new Label();
            txtMaNV = new TextBox();
            txtTenNV = new TextBox();
            txtLuongCB = new TextBox();
            btnOK = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblMaNV
            // 
            lblMaNV.AutoSize = true;
            lblMaNV.Location = new Point(12, 10);
            lblMaNV.Name = "lblMaNV";
            lblMaNV.Size = new Size(46, 15);
            lblMaNV.TabIndex = 0;
            lblMaNV.Text = "Mã NV:";
            // 
            // lblTenNV
            // 
            lblTenNV.AutoSize = true;
            lblTenNV.Location = new Point(12, 40);
            lblTenNV.Name = "lblTenNV";
            lblTenNV.Size = new Size(87, 15);
            lblTenNV.TabIndex = 0;
            lblTenNV.Text = "Tên Nhân Viên:";
            // 
            // lblLuongCB
            // 
            lblLuongCB.AutoSize = true;
            lblLuongCB.Location = new Point(12, 70);
            lblLuongCB.Name = "lblLuongCB";
            lblLuongCB.Size = new Size(83, 15);
            lblLuongCB.TabIndex = 0;
            lblLuongCB.Text = "Lương cơ bản:";
            // 
            // txtMaNV
            // 
            txtMaNV.Location = new Point(101, 2);
            txtMaNV.Name = "txtMaNV";
            txtMaNV.Size = new Size(171, 23);
            txtMaNV.TabIndex = 1;
            // 
            // txtTenNV
            // 
            txtTenNV.Location = new Point(101, 32);
            txtTenNV.Name = "txtTenNV";
            txtTenNV.Size = new Size(171, 23);
            txtTenNV.TabIndex = 1;
            // 
            // txtLuongCB
            // 
            txtLuongCB.Location = new Point(101, 62);
            txtLuongCB.Name = "txtLuongCB";
            txtLuongCB.Size = new Size(171, 23);
            txtLuongCB.TabIndex = 1;
            // 
            // btnOK
            // 
            btnOK.DialogResult = DialogResult.OK;
            btnOK.Location = new Point(101, 100);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(75, 23);
            btnOK.TabIndex = 2;
            btnOK.Text = "Đồng ý";
            btnOK.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(197, 100);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "Bỏ qua";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(284, 136);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(txtLuongCB);
            Controls.Add(txtTenNV);
            Controls.Add(txtMaNV);
            Controls.Add(lblLuongCB);
            Controls.Add(lblTenNV);
            Controls.Add(lblMaNV);
            Name = "Form2";
            Text = "Form2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMaNV;
        private Label lblTenNV;
        private Label lblLuongCB;
        private Button btnOK;
        private Button btnCancel;
        public TextBox txtMaNV;
        public TextBox txtTenNV;
        public TextBox txtLuongCB;
    }
}