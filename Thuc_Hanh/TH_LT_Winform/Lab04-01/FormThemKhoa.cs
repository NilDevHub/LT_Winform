using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Lab04_01
{
    public partial class FormThemKhoa : Form
    {
        public string TenKhoaMoi { get; private set; } = "";

        public FormThemKhoa()
        {
            InitializeComponent();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtTenKhoa.Text.Trim() == "")
            {
                MessageBox.Show("Nhập tên khoa!");
                return;
            }
            TenKhoaMoi = txtTenKhoa.Text.Trim();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
