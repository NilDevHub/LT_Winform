using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Tuan4
{
    public partial class Form1 : Form
    {
        List<Student> students = new List<Student>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            students = new List<Student>
            {
                new Student { MaSV = "SV001", HoTen = "Nguyen Van A", Diem = 5.0 },
                new Student { MaSV = "SV002", HoTen = "Tran Van B", Diem = 8.0 }
            };

            for (int i = 0; i < students.Count; i++)
                {
                    dgvDiem.Rows.Add(
                        students[i].MaSV,
                        students[i].HoTen,
                        students[i].Diem
                    );
                }
        }

        private void dgvDiem_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            txtHo.Text = dgvDiem.Rows[e.RowIndex].Cells[0].Value.ToString();
            txtTen.Text = dgvDiem.Rows[e.RowIndex].Cells[1].Value.ToString();
            txtDiem.Text = dgvDiem.Rows[e.RowIndex].Cells[2].Value.ToString();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvDiem.CurrentRow == null) return;

            int index = dgvDiem.CurrentRow.Index;

            double diem;
            if (!double.TryParse(txtDiem.Text, out diem))
            {
                MessageBox.Show("Điểm không hợp lệ!");
                return;
            }

            students[index].MaSV = txtHo.Text;
            students[index].HoTen = txtTen.Text;
            students[index].Diem = diem;

            dgvDiem.Rows[index].Cells[0].Value = txtHo.Text;
            dgvDiem.Rows[index].Cells[1].Value = txtTen.Text;
            dgvDiem.Rows[index].Cells[2].Value = diem;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvDiem.CurrentRow == null) return;

            int index = dgvDiem.CurrentRow.Index;

            students.RemoveAt(index);
            dgvDiem.Rows.RemoveAt(index);

            txtHo.Clear();
            txtTen.Clear();
            txtDiem.Clear();
        }
    }
}
