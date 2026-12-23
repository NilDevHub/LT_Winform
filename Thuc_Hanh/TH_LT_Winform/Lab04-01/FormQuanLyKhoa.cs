using Lab04_01.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Lab04_01
{
    public partial class FormQuanLyKhoa : Form
    {
        private int? idDangSua = null;
        private const string ChuaCo = "Chưa có";

        public FormQuanLyKhoa()
        {
            InitializeComponent();
        }

        private void FormQuanLyKhoa_Load(object sender, EventArgs e)
        {
            LoadKhoa();
            LamMoiForm();
        }

        private void chkNamChuaRo_CheckedChanged(object sender, EventArgs e)
        {
            numNamThanhLap.Enabled = !chkNamChuaRo.Checked;
        }

        private void chkTongGVChuaRo_CheckedChanged(object sender, EventArgs e)
        {
            numTongGV.Enabled = !chkTongGVChuaRo.Checked;
        }

        private void LoadKhoa()
        {
            using var db = new QuanLySinhVienDbContext();
            var ds = db.Khoas.ToList();

            dgvKhoa.Rows.Clear();
            foreach (var k in ds)
            {
                dgvKhoa.Rows.Add(
                    k.Id,
                    k.TenKhoa,
                    k.NamThanhLap?.ToString() ?? ChuaCo,
                    k.TongSoGiangVien?.ToString() ?? ChuaCo);
            }
            lblTongKhoa.Text = "Tổng số Khoa: " + ds.Count;
        }

        private void LamMoiForm()
        {
            txtTenKhoa.Clear();
            numNamThanhLap.Value = 1900;
            chkNamChuaRo.Checked = true;
            numTongGV.Value = 0;
            chkTongGVChuaRo.Checked = true;
            idDangSua = null;
            dgvKhoa.ClearSelection();
        }

        private bool KiemTraNhap(out int? namTL, out int? tongGV)
        {
            namTL = chkNamChuaRo.Checked ? null : (int)numNamThanhLap.Value;
            tongGV = chkTongGVChuaRo.Checked ? null : (int)numTongGV.Value;

            if (txtTenKhoa.Text.Trim() == "")
            {
                MessageBox.Show("Nhập tên khoa!");
                return false;
            }
            return true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraNhap(out int? namTL, out int? tongGV)) return;

            using var db = new QuanLySinhVienDbContext();
            if (db.Khoas.Any(k => k.TenKhoa == txtTenKhoa.Text.Trim()))
            {
                MessageBox.Show("Khoa đã tồn tại!");
                return;
            }

            db.Khoas.Add(new Khoa
            {
                TenKhoa = txtTenKhoa.Text.Trim(),
                NamThanhLap = namTL,
                TongSoGiangVien = tongGV
            });
            db.SaveChanges();

            LoadKhoa();
            LamMoiForm();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (idDangSua == null) { MessageBox.Show("Chọn một khoa trước!"); return; }
            if (!KiemTraNhap(out int? namTL, out int? tongGV)) return;

            using var db = new QuanLySinhVienDbContext();
            var k = db.Khoas.Find(idDangSua.Value);
            k.TenKhoa = txtTenKhoa.Text.Trim();
            k.NamThanhLap = namTL;
            k.TongSoGiangVien = tongGV;
            db.SaveChanges();

            LoadKhoa();
            LamMoiForm();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (idDangSua == null) { MessageBox.Show("Chọn một khoa trước!"); return; }
            if (MessageBox.Show("Xóa khoa này?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            using var db = new QuanLySinhVienDbContext();
            if (db.SinhViens.Any(sv => sv.KhoaId == idDangSua.Value))
            {
                MessageBox.Show("Khoa này còn sinh viên, không thể xóa!");
                return;
            }

            db.Khoas.Remove(db.Khoas.Find(idDangSua.Value));
            db.SaveChanges();

            LoadKhoa();
            LamMoiForm();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void dgvKhoa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvKhoa.Rows[e.RowIndex];
            idDangSua = (int)row.Cells[0].Value;
            txtTenKhoa.Text = row.Cells[1].Value?.ToString() ?? "";

            string nam = row.Cells[2].Value?.ToString() ?? ChuaCo;
            chkNamChuaRo.Checked = nam == ChuaCo;
            if (nam != ChuaCo) numNamThanhLap.Value = int.Parse(nam);

            string gv = row.Cells[3].Value?.ToString() ?? ChuaCo;
            chkTongGVChuaRo.Checked = gv == ChuaCo;
            if (gv != ChuaCo) numTongGV.Value = int.Parse(gv);
        }
    }
}
