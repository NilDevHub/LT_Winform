using QuanLySinhVien.BLL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.GUI;

public partial class FormDangKyChuyenNganh : Form
{
    private readonly ChuyenNganhBLL chuyenNganhBLL = new();
    private readonly KhoaBLL khoaBLL = new();
    private readonly SinhVienBLL sinhVienBLL = new();
    private bool dangNapDuLieu;

    public FormDangKyChuyenNganh() => InitializeComponent();

    private void FormDangKyChuyenNganh_Load(object? sender, EventArgs e)
    {
        try
        {
            cboSinhVien.FormattingEnabled = true;
            cboSinhVien.Format += cboSinhVien_Format;
            cboKhoa.DisplayMember = nameof(Khoa.TenKhoa);
            cboKhoa.ValueMember = nameof(Khoa.Id);
            cboKhoa.DataSource = khoaBLL.LayDanhSach();
            NapDanhSachSinhVien();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi tải dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void NapDanhSachSinhVien(int? selectedId = null)
    {
        dangNapDuLieu = true;
        cboSinhVien.DisplayMember = nameof(SinhVien.MaSV);
        cboSinhVien.DataSource = sinhVienBLL.LayDanhSach();
        if (selectedId.HasValue)
            cboSinhVien.SelectedItem = ((IEnumerable<SinhVien>)cboSinhVien.DataSource)
                .FirstOrDefault(sv => sv.Id == selectedId.Value);
        dangNapDuLieu = false;
        CapNhatThongTinSinhVien();
    }

    private void cboSinhVien_Format(object? sender, ListControlConvertEventArgs e)
    {
        if (e.ListItem is SinhVien sinhVien)
            e.Value = $"{sinhVien.MaSV} - {sinhVien.HoTen}";
    }

    private void CapNhatThongTinSinhVien()
    {
        if (cboSinhVien.SelectedItem is not SinhVien sinhVien) return;

        dangNapDuLieu = true;
        if (sinhVien.ChuyenNganh?.KhoaId is int khoaId)
            cboKhoa.SelectedValue = khoaId;
        else if (cboKhoa.Items.Count > 0)
            cboKhoa.SelectedIndex = 0;
        dangNapDuLieu = false;

        lblHienTai.Text = "Chuyên ngành hiện tại: " +
            (sinhVien.ChuyenNganh?.TenChuyenNganh ?? "Chưa đăng ký");
        NapDanhSachChuyenNganh(sinhVien.ChuyenNganh?.Id);
    }

    private void NapDanhSachChuyenNganh(int? selectedId = null)
    {
        if (cboKhoa.SelectedValue is not int khoaId)
        {
            cboChuyenNganh.DataSource = null;
            return;
        }

        var danhSach = chuyenNganhBLL.LayTheoKhoa(khoaId);
        cboChuyenNganh.DisplayMember = nameof(ChuyenNganh.TenChuyenNganh);
        cboChuyenNganh.ValueMember = nameof(ChuyenNganh.Id);
        cboChuyenNganh.DataSource = danhSach;
        if (selectedId.HasValue && danhSach.Any(cn => cn.Id == selectedId.Value))
            cboChuyenNganh.SelectedValue = selectedId.Value;
    }

    private void cboSinhVien_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!dangNapDuLieu) CapNhatThongTinSinhVien();
    }

    private void cboKhoa_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!dangNapDuLieu) NapDanhSachChuyenNganh();
    }

    private void btnDangKy_Click(object? sender, EventArgs e)
    {
        if (cboSinhVien.SelectedItem is not SinhVien sinhVien || cboChuyenNganh.SelectedValue is not int chuyenNganhId)
        {
            MessageBox.Show("Vui lòng chọn sinh viên và chuyên ngành.");
            return;
        }

        try
        {
            sinhVienBLL.DangKy(sinhVien.Id, chuyenNganhId);
            NapDanhSachSinhVien(sinhVien.Id);
            MessageBox.Show("Đăng ký chuyên ngành thành công.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi đăng ký", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnDong_Click(object? sender, EventArgs e) => Close();
}
