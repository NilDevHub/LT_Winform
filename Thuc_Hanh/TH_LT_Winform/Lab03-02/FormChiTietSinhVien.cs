using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Lab03_02
{
    public partial class FormChiTietSinhVien : Form
    {
        public SinhVien sv;

        public FormChiTietSinhVien(SinhVien? sinhVien = null)
        {
            InitializeComponent();
        }

        public void HienThiSinhVien(SinhVien sinhVien)
        {
            sv = sinhVien;

            txtMaSV.Text = sv.MaSV;
            txtHoTen.Text = sv.HoTen;
            dtpNgaySinh.Value = sv.NgaySinh;
            cboKhoa.Text = sv.Khoa;
            txtDiemTB.Text = sv.DiemTB?.ToString() ?? "";

            if (sv.GioiTinh == "Nam")
                rdoNam.Checked = true;
            else
                rdoNu.Checked = true;

            txtMaSV.ReadOnly = true;
        }

        private void btnLuu_Click(object? sender, EventArgs e)
        {
            if (txtMaSV.Text.Trim() == "" || txtHoTen.Text.Trim() == "")
            {
                MessageBox.Show("Mã SV, Họ và Tên không được để trống");
                return;
            }

            if (!rdoNam.Checked && !rdoNu.Checked)
            {
                MessageBox.Show("Vui lòng chọn giới tính.");
                return;
            }

            double? diemTB = null;

            if (txtDiemTB.Text.Trim() != "")
            {
                if (!double.TryParse(txtDiemTB.Text, out double diem))
                {
                    MessageBox.Show("Điểm TB phải là số.");
                    return;
                }

                diemTB = diem;
            }

            sv = new SinhVien();
            sv.MaSV = txtMaSV.Text.Trim();
            sv.HoTen = txtHoTen.Text.Trim();
            sv.NgaySinh = dtpNgaySinh.Value;
            sv.GioiTinh = rdoNam.Checked ? "Nam" : "Nữ";
            sv.Khoa = cboKhoa.Text;
            sv.DiemTB = diemTB;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnHuy_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}