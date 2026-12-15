using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Lab03_01
{
    public partial class FormQuanLySinhVien : Form
    {
        public FormQuanLySinhVien()
        {
            InitializeComponent();
            dgvSinhVien.DataSource = ds;
        }

        BindingList<SinhVien> ds = new BindingList<SinhVien>();

        private bool DaChonGioiTinh()
        {
            return rdoNam.Checked || rdoNu.Checked;
        }

        private bool ValidateSinhVien()
        {
            if (txtMaSV.Text.Trim() == "" || txtHoTen.Text.Trim() == "")
            {
                MessageBox.Show("Mã SV, Họ và Tên không được để trống");
                return false;
            }

            if (!DaChonGioiTinh())
            {
                MessageBox.Show("Vui lòng chọn giới tính.");
                return false;
            }

            if (txtDiemTB.Text.Trim() != "" && !double.TryParse(txtDiemTB.Text, out double diem))
            {
                MessageBox.Show("Điểm TB phải là số.");
                return false;
            }

            return true;
        }

        private bool TrungMaSV(string maSV)
        {
            foreach (SinhVien sv in ds)
            {
                if (sv.MaSV == maSV)
                {
                    return true;
                }
            }
            return false;
        }

        private void LamMoi()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();
            cboKhoa.SelectedIndex = -1;
            rdoNam.Checked = false;
            rdoNu.Checked = false;
            dtpNgaySinh.Value = DateTime.Now;
            txtMaSV.ReadOnly = false;
            txtMaSV.Focus();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!ValidateSinhVien())
            {
                return;
            }

            if (TrungMaSV(txtMaSV.Text.Trim()))
            {
                MessageBox.Show("Mã sinh viên đã tồn tại");
                return;
            }

            SinhVien sv = new SinhVien();
            sv.MaSV = txtMaSV.Text.Trim();
            sv.HoTen = txtHoTen.Text.Trim();
            sv.NgaySinh = dtpNgaySinh.Value;
            sv.GioiTinh = rdoNam.Checked ? "Nam" : "Nữ";
            sv.Khoa = cboKhoa.Text;
            sv.DiemTB = txtDiemTB.Text.Trim() == "" ? null : double.Parse(txtDiemTB.Text.Trim());

            ds.Add(sv);
            MessageBox.Show("Thêm sinh viên thành công");
            lblTongSV.Text = "Tổng số sinh viên: " + ds.Count;
            LamMoi();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (!ValidateSinhVien())
            {
                return;
            }

            foreach (SinhVien sv in ds)
            {
                if (sv.MaSV == txtMaSV.Text.Trim())
                {
                    sv.HoTen = txtHoTen.Text.Trim();
                    sv.NgaySinh = dtpNgaySinh.Value;
                    sv.GioiTinh = rdoNam.Checked ? "Nam" : "Nữ";
                    sv.Khoa = cboKhoa.Text;
                    sv.DiemTB = txtDiemTB.Text.Trim() == "" ? null : double.Parse(txtDiemTB.Text.Trim());
                }
            }

            dgvSinhVien.Refresh();
            LamMoi();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            foreach (SinhVien sv in ds)
            {
                if (sv.MaSV == txtMaSV.Text.Trim())
                {
                    ds.Remove(sv);
                    lblTongSV.Text = "Tổng số sinh viên: " + ds.Count;
                    LamMoi();
                    return;
                }
            }

            MessageBox.Show("Vui lòng chọn sinh viên cần xóa");
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            SinhVien sv = ds[e.RowIndex];

            txtMaSV.Text = sv.MaSV;
            txtHoTen.Text = sv.HoTen;
            dtpNgaySinh.Value = sv.NgaySinh;
            cboKhoa.Text = sv.Khoa;
            txtDiemTB.Text = sv.DiemTB.ToString();

            if (sv.GioiTinh == "Nam")
                rdoNam.Checked = true;
            else
                rdoNu.Checked = true;

            txtMaSV.ReadOnly = true;
        }
    }
}
