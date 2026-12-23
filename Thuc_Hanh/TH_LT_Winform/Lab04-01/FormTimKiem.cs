using Lab04_01.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Lab04_01
{
    public partial class FormTimKiem : Form
    {
        public FormTimKiem()
        {
            InitializeComponent();
        }

        private void FormTimKiem_Load(object sender, EventArgs e)
        {
            using var db = new QuanLySinhVienDbContext();

            var ds = new List<Khoa> { new Khoa { Id = 0, TenKhoa = "-- Tất cả Khoa --" } };
            ds.AddRange(db.Khoas.ToList());

            cboKhoa.DataSource = ds;
            cboKhoa.DisplayMember = "TenKhoa";
            cboKhoa.ValueMember = "Id";
            cboKhoa.SelectedIndex = 0;

            TimKiem();
        }

        private void TimKiem()
        {
            if (cboKhoa.SelectedItem is not Khoa khoaChon) return;

            using var db = new QuanLySinhVienDbContext();
            var query = db.SinhViens.Include(sv => sv.Khoa).AsQueryable();

            string tu = txtTuKhoa.Text.Trim();
            if (tu != "")
            {
                query = query.Where(sv => sv.MaSV.Contains(tu) || sv.HoTen.Contains(tu));
            }

            int khoaId = khoaChon.Id;
            if (khoaId != 0)
            {
                query = query.Where(sv => sv.KhoaId == khoaId);
            }

            double tuDiem = (double)numDiemTu.Value;
            double denDiem = (double)numDiemDen.Value;
            if (chkChuaCoDiem.Checked)
            {
                query = query.Where(sv => sv.DiemTB == null || (sv.DiemTB >= tuDiem && sv.DiemTB <= denDiem));
            }
            else
            {
                query = query.Where(sv => sv.DiemTB != null && sv.DiemTB >= tuDiem && sv.DiemTB <= denDiem);
            }

            var ketQua = query.ToList();

            dgvKetQua.Rows.Clear();
            foreach (var sv in ketQua)
            {
                dgvKetQua.Rows.Add(
                    sv.Id,
                    sv.MaSV,
                    sv.HoTen,
                    sv.NgaySinh.ToString("dd/MM/yyyy"),
                    sv.GioiTinh,
                    sv.DiemTB?.ToString() ?? "",
                    sv.Khoa?.TenKhoa);
            }
            lblKetQua.Text = "Tìm thấy: " + ketQua.Count + " sinh viên";
        }

        private void txtTuKhoa_TextChanged(object sender, EventArgs e) => TimKiem();

        private void cboKhoa_SelectedIndexChanged(object sender, EventArgs e) => TimKiem();

        private void numDiemTu_ValueChanged(object sender, EventArgs e) => TimKiem();

        private void numDiemDen_ValueChanged(object sender, EventArgs e) => TimKiem();

        private void chkChuaCoDiem_CheckedChanged(object sender, EventArgs e) => TimKiem();

        private void btnXoaBoLoc_Click(object sender, EventArgs e)
        {
            txtTuKhoa.Clear();
            cboKhoa.SelectedIndex = 0;
            numDiemTu.Value = 0;
            numDiemDen.Value = 10;
            chkChuaCoDiem.Checked = true;
        }
    }
}