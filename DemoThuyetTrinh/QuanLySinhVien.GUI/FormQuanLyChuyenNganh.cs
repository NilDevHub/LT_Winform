using QuanLySinhVien.BLL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.GUI;

public partial class FormQuanLyChuyenNganh : Form
{
    private readonly ChuyenNganhBLL bll = new();
    private readonly KhoaBLL khoaBLL = new();
    private List<ChuyenNganh> ds = new();
    private int id;

    public FormQuanLyChuyenNganh() => InitializeComponent();

    private void FormQuanLyChuyenNganh_Load(object? sender, EventArgs e)
    {
        try
        {
            cboKhoa.DisplayMember = nameof(Khoa.TenKhoa);
            cboKhoa.ValueMember = nameof(Khoa.Id);
            cboKhoa.DataSource = khoaBLL.LayDanhSach();
            TaiDuLieu();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi tải dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void TaiDuLieu()
    {
        ds = bll.LayDanhSach();
        dgvCN.Rows.Clear();
        foreach (var c in ds) dgvCN.Rows.Add(c.Id, c.TenChuyenNganh, c.Khoa?.TenKhoa ?? "");
        lblTong.Text = $"Tổng số chuyên ngành: {ds.Count}";
        LamMoi();
    }

    private void LamMoi()
    {
        id = 0;
        txtTenCN.Clear();
        dgvCN.ClearSelection();
    }

    private void Luu(int cnId)
    {
        try
        {
            bll.Luu(cnId, txtTenCN.Text, cboKhoa.SelectedValue is int khoaId ? khoaId : 0);
            TaiDuLieu();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi lưu chuyên ngành", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnThem_Click(object? sender, EventArgs e) => Luu(0);

    private void btnSua_Click(object? sender, EventArgs e)
    {
        if (id != 0) Luu(id);
    }

    private void btnXoa_Click(object? sender, EventArgs e)
    {
        if (id == 0 || MessageBox.Show("Xóa chuyên ngành này?", "Xác nhận", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            bll.Xoa(id);
            TaiDuLieu();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi xóa chuyên ngành", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnLamMoi_Click(object? sender, EventArgs e) => LamMoi();

    private void dgvCN_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var c = ds.First(x => x.Id == (int)dgvCN.Rows[e.RowIndex].Cells[0].Value!);
        id = c.Id;
        txtTenCN.Text = c.TenChuyenNganh;
        cboKhoa.SelectedValue = c.KhoaId ?? 0;
    }
}
