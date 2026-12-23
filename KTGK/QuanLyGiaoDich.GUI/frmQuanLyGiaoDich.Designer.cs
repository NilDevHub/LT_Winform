namespace QuanLyGiaoDich.GUI
{
    partial class frmQuanLyGiaoDich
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
            menuStrip1 = new MenuStrip();
            mnuChucNang = new ToolStripMenuItem();
            mnuGiaoDichGuiTien = new ToolStripMenuItem();
            mnuSoDuCuoiKy = new ToolStripMenuItem();
            mnuXuatBaoCao = new ToolStripMenuItem();
            label1 = new Label();
            grpThongTinGiaoDich = new GroupBox();
            btnThem = new Button();
            txtNoiDung = new TextBox();
            txtSoTien = new TextBox();
            cboGD = new ComboBox();
            cboSTK = new ComboBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            dgvGiaoDich = new DataGridView();
            ColID = new DataGridViewTextBoxColumn();
            ColLoaiGD = new DataGridViewTextBoxColumn();
            ColSoTien = new DataGridViewTextBoxColumn();
            ColNoiDung = new DataGridViewTextBoxColumn();
            menuStrip1.SuspendLayout();
            grpThongTinGiaoDich.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGiaoDich).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuChucNang });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(784, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuChucNang
            // 
            mnuChucNang.DropDownItems.AddRange(new ToolStripItem[] { mnuGiaoDichGuiTien, mnuSoDuCuoiKy, mnuXuatBaoCao });
            mnuChucNang.Name = "mnuChucNang";
            mnuChucNang.Size = new Size(77, 20);
            mnuChucNang.Text = "Chức năng";
            // 
            // mnuGiaoDichGuiTien
            // 
            mnuGiaoDichGuiTien.Name = "mnuGiaoDichGuiTien";
            mnuGiaoDichGuiTien.ShortcutKeys = Keys.F1;
            mnuGiaoDichGuiTien.Size = new Size(212, 22);
            mnuGiaoDichGuiTien.Text = "Các giao dịch Gửi Tiền";
            mnuGiaoDichGuiTien.Click += mnuGiaoDichGuiTien_Click;
            // 
            // mnuSoDuCuoiKy
            // 
            mnuSoDuCuoiKy.Name = "mnuSoDuCuoiKy";
            mnuSoDuCuoiKy.ShortcutKeys = Keys.F2;
            mnuSoDuCuoiKy.Size = new Size(212, 22);
            mnuSoDuCuoiKy.Text = "Số Dư Cuối Kỳ";
            mnuSoDuCuoiKy.Click += mnuSoDuCuoiKy_Click;
            // 
            // mnuXuatBaoCao
            // 
            mnuXuatBaoCao.Name = "mnuXuatBaoCao";
            mnuXuatBaoCao.ShortcutKeys = Keys.Control | Keys.R;
            mnuXuatBaoCao.Size = new Size(212, 22);
            mnuXuatBaoCao.Text = "Xuất Báo Cáo";
            mnuXuatBaoCao.Click += mnuXuatBaoCao_Click;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Blue;
            label1.Location = new Point(0, 24);
            label1.Name = "label1";
            label1.Size = new Size(784, 50);
            label1.TabIndex = 1;
            label1.Text = "Thông tin giao dịch";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpThongTinGiaoDich
            // 
            grpThongTinGiaoDich.Controls.Add(btnThem);
            grpThongTinGiaoDich.Controls.Add(txtNoiDung);
            grpThongTinGiaoDich.Controls.Add(txtSoTien);
            grpThongTinGiaoDich.Controls.Add(cboGD);
            grpThongTinGiaoDich.Controls.Add(cboSTK);
            grpThongTinGiaoDich.Controls.Add(label5);
            grpThongTinGiaoDich.Controls.Add(label4);
            grpThongTinGiaoDich.Controls.Add(label3);
            grpThongTinGiaoDich.Controls.Add(label2);
            grpThongTinGiaoDich.Dock = DockStyle.Left;
            grpThongTinGiaoDich.Location = new Point(0, 74);
            grpThongTinGiaoDich.Name = "grpThongTinGiaoDich";
            grpThongTinGiaoDich.Size = new Size(250, 287);
            grpThongTinGiaoDich.TabIndex = 2;
            grpThongTinGiaoDich.TabStop = false;
            grpThongTinGiaoDich.Text = "Thông tin giao dịch";
            // 
            // btnThem
            // 
            btnThem.Location = new Point(79, 237);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(75, 23);
            btnThem.TabIndex = 3;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // txtNoiDung
            // 
            txtNoiDung.Location = new Point(79, 106);
            txtNoiDung.Multiline = true;
            txtNoiDung.Name = "txtNoiDung";
            txtNoiDung.Size = new Size(165, 125);
            txtNoiDung.TabIndex = 2;
            // 
            // txtSoTien
            // 
            txtSoTien.Location = new Point(79, 76);
            txtSoTien.Name = "txtSoTien";
            txtSoTien.Size = new Size(165, 23);
            txtSoTien.TabIndex = 2;
            // 
            // cboGD
            // 
            cboGD.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGD.FormattingEnabled = true;
            cboGD.Location = new Point(79, 49);
            cboGD.Name = "cboGD";
            cboGD.Size = new Size(165, 23);
            cboGD.TabIndex = 1;
            // 
            // cboSTK
            // 
            cboSTK.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSTK.FormattingEnabled = true;
            cboSTK.Location = new Point(79, 16);
            cboSTK.Name = "cboSTK";
            cboSTK.Size = new Size(165, 23);
            cboSTK.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 109);
            label5.Name = "label5";
            label5.Size = new Size(61, 15);
            label5.TabIndex = 0;
            label5.Text = "Nội Dung:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 79);
            label4.Name = "label4";
            label4.Size = new Size(49, 15);
            label4.TabIndex = 0;
            label4.Text = "Số Tiền:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 49);
            label3.Name = "label3";
            label3.Size = new Size(26, 15);
            label3.TabIndex = 0;
            label3.Text = "GD:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 19);
            label2.Name = "label2";
            label2.Size = new Size(40, 15);
            label2.TabIndex = 0;
            label2.Text = "Số TK:";
            // 
            // dgvGiaoDich
            // 
            dgvGiaoDich.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGiaoDich.Columns.AddRange(new DataGridViewColumn[] { ColID, ColLoaiGD, ColSoTien, ColNoiDung });
            dgvGiaoDich.Dock = DockStyle.Fill;
            dgvGiaoDich.EnableHeadersVisualStyles = false;
            dgvGiaoDich.Location = new Point(250, 74);
            dgvGiaoDich.Name = "dgvGiaoDich";
            dgvGiaoDich.ReadOnly = true;
            dgvGiaoDich.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGiaoDich.Size = new Size(534, 287);
            dgvGiaoDich.TabIndex = 3;
            dgvGiaoDich.CellClick += dgvGiaoDich_CellClick;
            // 
            // ColID
            // 
            ColID.DataPropertyName = "Id";
            ColID.HeaderText = "ID";
            ColID.Name = "ColID";
            ColID.ReadOnly = true;
            ColID.Width = 50;
            // 
            // ColLoaiGD
            // 
            ColLoaiGD.DataPropertyName = "LoaiGD";
            ColLoaiGD.HeaderText = "Loại GD";
            ColLoaiGD.Name = "ColLoaiGD";
            ColLoaiGD.ReadOnly = true;
            ColLoaiGD.Width = 150;
            // 
            // ColSoTien
            // 
            ColSoTien.DataPropertyName = "SoTien";
            ColSoTien.HeaderText = "Số Tiền";
            ColSoTien.Name = "ColSoTien";
            ColSoTien.ReadOnly = true;
            // 
            // ColNoiDung
            // 
            ColNoiDung.DataPropertyName = "NoiDung";
            ColNoiDung.HeaderText = "Nội Dung";
            ColNoiDung.Name = "ColNoiDung";
            ColNoiDung.ReadOnly = true;
            ColNoiDung.Width = 200;
            // 
            // frmQuanLyGiaoDich
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 361);
            Controls.Add(dgvGiaoDich);
            Controls.Add(grpThongTinGiaoDich);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "frmQuanLyGiaoDich";
            Text = "Quản lý giao dịch";
            Load += frmQuanLyGiaoDich_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            grpThongTinGiaoDich.ResumeLayout(false);
            grpThongTinGiaoDich.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGiaoDich).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuChucNang;
        private Label label1;
        private GroupBox grpThongTinGiaoDich;
        private DataGridView dgvGiaoDich;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button btnThem;
        private TextBox txtNoiDung;
        private TextBox txtSoTien;
        private ComboBox cboGD;
        private ComboBox cboSTK;
        private ToolStripMenuItem mnuGiaoDichGuiTien;
        private ToolStripMenuItem mnuSoDuCuoiKy;
        private ToolStripMenuItem mnuXuatBaoCao;
        private DataGridViewTextBoxColumn ColID;
        private DataGridViewTextBoxColumn ColLoaiGD;
        private DataGridViewTextBoxColumn ColSoTien;
        private DataGridViewTextBoxColumn ColNoiDung;
    }
}
