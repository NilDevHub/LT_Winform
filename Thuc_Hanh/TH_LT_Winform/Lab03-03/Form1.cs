using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab03_03
{
    public partial class Form1 : Form
    {
        private enum CongCu { ButVe, DuongThang, HinhChuNhat, HinhTron, CucTay }

        private CongCu cc = CongCu.ButVe;
        private Bitmap canvas;
        private Color mau = Color.Black;
        private bool dangVe = false;
        private Point p1, p2;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            canvas = new Bitmap(picCanvas.Width, picCanvas.Height);
            using (Graphics g = Graphics.FromImage(canvas)) g.Clear(Color.White);
            picCanvas.Image = canvas;
            pnlMauDangChon.BackColor = mau;
            ChonCongCu(CongCu.ButVe);
        }

        private void ChonCongCu(CongCu x)
        {
            cc = x;
            btnButVe.BackColor = x == CongCu.ButVe ? Color.LightBlue : Color.White;
            btnDuongThang.BackColor = x == CongCu.DuongThang ? Color.LightBlue : Color.White;
            btnHinhChuNhat.BackColor = x == CongCu.HinhChuNhat ? Color.LightBlue : Color.White;
            btnHinhTron.BackColor = x == CongCu.HinhTron ? Color.LightBlue : Color.White;
            btnCucTay.BackColor = x == CongCu.CucTay ? Color.LightBlue : Color.White;
        }

        private Pen TaoBut()
        {
            if (cc == CongCu.CucTay) return new Pen(Color.White, trackBarDoDay.Value * 3);
            return new Pen(mau, trackBarDoDay.Value);
        }

        private void VeHinh(Graphics g, Pen b)
        {
            Rectangle r = new Rectangle(Math.Min(p1.X, p2.X), Math.Min(p1.Y, p2.Y), Math.Abs(p2.X - p1.X), Math.Abs(p2.Y - p1.Y));
            if (cc == CongCu.DuongThang) g.DrawLine(b, p1, p2);
            else if (cc == CongCu.HinhChuNhat) g.DrawRectangle(b, r);
            else if (cc == CongCu.HinhTron) g.DrawEllipse(b, r);
        }

        private void btnChonMau_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = mau;
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                mau = colorDialog1.Color;
                pnlMauDangChon.BackColor = mau;
            }
        }

        private void trackBarDoDay_Scroll(object sender, EventArgs e)
        {
            label3.Text = "Độ dày: " + trackBarDoDay.Value;
        }

        private void picCanvas_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            dangVe = true;
            p1 = e.Location;
            p2 = e.Location;
        }

        private void picCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (!dangVe) return;

            if (cc == CongCu.ButVe || cc == CongCu.CucTay)
            {
                using (Graphics g = Graphics.FromImage(canvas))
                using (Pen b = TaoBut())
                {
                    g.DrawLine(b, p2, e.Location);
                }
            }

            p2 = e.Location;
            picCanvas.Invalidate();
        }

        private void picCanvas_MouseUp(object sender, MouseEventArgs e)
        {
            if (!dangVe) return;
            dangVe = false;
            p2 = e.Location;

            if (cc == CongCu.DuongThang || cc == CongCu.HinhChuNhat || cc == CongCu.HinhTron)
            {
                using (Graphics g = Graphics.FromImage(canvas))
                using (Pen b = TaoBut())
                {
                    VeHinh(g, b);
                }
            }

            picCanvas.Invalidate();
        }

        private void picCanvas_Paint(object sender, PaintEventArgs e)
        {
            if (dangVe && (cc == CongCu.DuongThang || cc == CongCu.HinhChuNhat || cc == CongCu.HinhTron))
            {
                using (Pen b = TaoBut())
                {
                    VeHinh(e.Graphics, b);
                }
            }
        }

        private void btnButVe_Click(object sender, EventArgs e) 
        { 
            ChonCongCu(CongCu.ButVe);
        }
        private void btnDuongThang_Click(object sender, EventArgs e)
        {
            ChonCongCu(CongCu.DuongThang);
        }
        private void btnHinhChuNhat_Click(object sender, EventArgs e)
        {
            ChonCongCu(CongCu.HinhChuNhat);
        }
        private void btnHinhTron_Click(object sender, EventArgs e)
        {
            ChonCongCu(CongCu.HinhTron);
        }
        private void btnCucTay_Click(object sender, EventArgs e) { ChonCongCu(CongCu.CucTay); }

        private void btnXoaTatCa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn xóa toàn bộ bức vẽ?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (Graphics g = Graphics.FromImage(canvas)) g.Clear(Color.White);
                picCanvas.Invalidate();
            }
        }

        private void btnLuuAnh_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "PNG (*.png)|*.png";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                canvas.Save(saveFileDialog1.FileName, System.Drawing.Imaging.ImageFormat.Png);
                MessageBox.Show("Lưu ảnh thành công!");
            }
        }
    }
}