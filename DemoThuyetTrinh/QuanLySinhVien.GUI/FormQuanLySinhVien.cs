using QuanLySinhVien.BLL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.GUI;

public partial class FormQuanLySinhVien : Form
{
    private readonly SinhVienBLL sinhVienBLL = new();
    private List<SinhVien> danhSach = new();
    private int? idDangSua;

    public FormQuanLySinhVien()
    {
        InitializeComponent();
    }

    // Tải danh sách từ BLL và hiển thị trên bảng.
    private void TaiSinhVien()
    {
        try
        {
            danhSach = sinhVienBLL.LayDanhSach();
            dgvSinhVien.Rows.Clear();
            foreach (var sv in danhSach)
                dgvSinhVien.Rows.Add(sv.MaSV, sv.HoTen, sv.NgaySinh.ToString("dd/MM/yyyy"),
                    sv.GioiTinh, sv.DiemTB?.ToString() ?? "");
            lblTongSV.Text = "Tổng số sinh viên: " + danhSach.Count;
            LamMoi();
        }
        catch (Exception ex) { BaoLoi(ex); }
    }

    // Xóa dữ liệu nhập và bỏ trạng thái đang sửa.
    private void LamMoi()
    {
        idDangSua = null;
        txtMaSV.Clear();
        txtMaSV.Enabled = true;
        txtHoTen.Clear();
        txtDiemTB.Clear();
        dtpNgaySinh.Value = new DateTime(2000, 1, 1);
        rdoNam.Checked = true;
        dgvSinhVien.ClearSelection();
    }

    // Bảng không cho sắp xếp để chỉ số dòng khớp với danh sách.
    private SinhVien? SinhVienDuocChon()
    {
        if (dgvSinhVien.SelectedRows.Count == 0) return null;
        int index = dgvSinhVien.SelectedRows[0].Index;
        return index >= 0 && index < danhSach.Count ? danhSach[index] : null;
    }

    // Đưa thông tin sinh viên được chọn vào các ô nhập.
    private void ChonSinhVien()
    {
        var sv = SinhVienDuocChon();
        if (sv == null) return;
        idDangSua = sv.Id;
        txtMaSV.Text = sv.MaSV;
        txtMaSV.Enabled = false;
        txtHoTen.Text = sv.HoTen;
        dtpNgaySinh.Value = sv.NgaySinh;
        rdoNam.Checked = sv.GioiTinh == "Nam";
        rdoNu.Checked = sv.GioiTinh != "Nam";
        txtDiemTB.Text = sv.DiemTB?.ToString() ?? "";
    }

    // Id bằng 0 khi thêm mới, còn lại là cập nhật.
    private void Luu(int id)
    {
        try
        {
            sinhVienBLL.Luu(id, txtMaSV.Text, txtHoTen.Text, dtpNgaySinh.Value,
                rdoNam.Checked ? "Nam" : "Nữ", txtDiemTB.Text);
            TaiSinhVien();
        }
        catch (Exception ex) { BaoLoi(ex); }
    }

    private void Sua()
    {
        if (idDangSua is int id) Luu(id);
        else MessageBox.Show("Vui lòng chọn sinh viên.");
    }

    private void Xoa()
    {
        if (idDangSua is not int id)
        {
            MessageBox.Show("Vui lòng chọn sinh viên.");
            return;
        }
        if (MessageBox.Show("Xóa sinh viên này?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        try
        {
            sinhVienBLL.Xoa(id);
            TaiSinhVien();
        }
        catch (Exception ex) { BaoLoi(ex); }
    }

    // Mở thông tin và mã QR của sinh viên đang chọn.
    private void MoQR()
    {
        var sv = SinhVienDuocChon();
        if (sv == null)
        {
            MessageBox.Show("Vui lòng chọn sinh viên.");
            return;
        }
        using var form = new FormThongTinSinhVien(sv);
        form.ShowDialog(this);
    }

    private static void BaoLoi(Exception ex) =>
        MessageBox.Show(ex.GetBaseException().Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

    private void FormQuanLySinhVien_Load(object? sender, EventArgs e)
    {
        if (DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
            return;

        TaiSinhVien();
    }
    private void btnThem_Click(object? sender, EventArgs e) => Luu(0);
    private void btnSua_Click(object? sender, EventArgs e) => Sua();
    private void btnXoa_Click(object? sender, EventArgs e) => Xoa();
    private void btnLamMoi_Click(object? sender, EventArgs e) => LamMoi();
    private void btnXemQR_Click(object? sender, EventArgs e) => MoQR();

    private void dgvSinhVien_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) ChonSinhVien();
    }

    private void dgvSinhVien_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) MoQR();
    }

    private void dgvSinhVien_KeyUp(object? sender, KeyEventArgs e) => ChonSinhVien();
}
