using Lab01_03;
using System.Linq;

Console.OutputEncoding = System.Text.Encoding.UTF8;

List<Person> ds = new List<Person>();
bool tiepTuc = true;

while (tiepTuc)
{
    Console.WriteLine("===CHUONG TRINH QUAN LY SINH VIEN===");
    Console.WriteLine("1 - Them sinh vien");
    Console.WriteLine("2 - Them giao vien");
    Console.WriteLine("3 - Xuat danh sach sinh vien");
    Console.WriteLine("4 - Xuat danh sach giao vien");
    Console.WriteLine("5 - So luong tung danh sach");
    Console.WriteLine("6 - Xuat danh sach sinh vien thuoc khoa \"CNTT\"");
    Console.WriteLine("7 - Xuat danh sach giao vien co chuyen mon \"Lap trinh\" ");
    Console.WriteLine("8 - Xuat danh sach sinh vien co diem trung binh cao nhat khoa CNTT");
    Console.WriteLine("9 - Thong ke so luong theo tung xep loai hoc luc");
    Console.WriteLine("0 - Thoat chuong trinh");
    Console.Write("Nhap lua chon cua ban: ");
    string? luaChon = Console.ReadLine();

    switch (luaChon)
    {
        case "1":
            ThemSinhVien(ds);
            break;
        case "2":
            ThemGiaoVien(ds);
            break;
        case "3":
            XuatDanhSachSinhVien(ds.OfType<Student>());
            break;
        case "4":
            XuatDanhSachGiaoVien(ds.OfType<Teacher>());
            break;
        case "5":
            SoLuongTungDanhSach(ds);
            break;
        case "6":
            XuatDanhSachSinhVienCNTT(ds.OfType<Student>());
            break;
        case "7":
            XuatDanhSachGiaoVienLapTrinh(ds.OfType<Teacher>());
            break;
        case "8":
            XuatDanhSachSinhVienDiemCaoCNTT(ds.OfType<Student>());
            break;
        case "9":
            ThongKeSoLuongTheoXepLoaiHocLuc(ds.OfType<Student>());
            break;
        case "0":
            tiepTuc = false;
            break;
        default:
            Console.WriteLine("Lua chon khong hop le. Vui long chon lai.");
            break;
    }
    if (tiepTuc)
    {
        Console.WriteLine("Nhan phim bat ky de tiep tuc...");
        Console.ReadKey();
        Console.Clear();
    }
}

void ThemSinhVien(List<Person> ds)
{
    Console.WriteLine("===THEM SINH VIEN===");
    string maSo = NhapChuoi("Nhap ma so: ");
    string hoTen = NhapChuoi("Nhap ho ten: ");
    string khoa = NhapChuoi("Nhap khoa: ");
    Console.Write("Nhap diem trung binh: ");
    double diemTB = NhapSoThuc("Diem trung binh (0-10): ", 0, 10);
    Console.Write("Nhap so dien thoai (co the de trong): ");
    string sdtInput = Console.ReadLine();
    string? soDienThoai = string.IsNullOrWhiteSpace(sdtInput) ? null : sdtInput;

    ds.Add(new Student(maSo, hoTen, khoa, diemTB, soDienThoai));
    Console.WriteLine("Da them sinh vien thanh cong.");
}

void ThemGiaoVien(List<Person> ds)
{
    Console.WriteLine("===THEM GIAO VIEN===");
    string maSo = NhapChuoi("Nhap ma so: ");
    string hoTen = NhapChuoi("Nhap ho ten: ");
    string khoa = NhapChuoi("Nhap khoa: ");
    string chuyenMon = NhapChuoi("Nhap chuyen mon: ");
    ds.Add(new Teacher(maSo, hoTen, khoa, chuyenMon));
    Console.WriteLine("Da them giao vien thanh cong.");
}

void XuatDanhSachSinhVien(IEnumerable<Student> ds)
{
    Console.WriteLine("===DANH SACH SINH VIEN===");
    if (!ds.Any())
    {
        Console.WriteLine("Danh sach rong.");
    }
    else
    {
        foreach (var sv in ds)
        {
            Console.WriteLine(sv);
        }
    }
}

void XuatDanhSachGiaoVien(IEnumerable<Teacher> ds)
{
    Console.WriteLine("===DANH SACH GIAO VIEN===");
    if (!ds.Any())
    {
        Console.WriteLine("Danh sach rong.");
    }
    else
    {
        foreach (var gv in ds)
        {
            Console.WriteLine(gv);
        }
    }
}

void SoLuongTungDanhSach(IEnumerable<Person> ds)
{
    int soLuongSinhVien = ds.OfType<Student>().Count();
    int soLuongGiaoVien = ds.OfType<Teacher>().Count();
    Console.WriteLine($"So luong sinh vien: {soLuongSinhVien}");
    Console.WriteLine($"So luong giao vien: {soLuongGiaoVien}");
}

void XuatDanhSachSinhVienCNTT(IEnumerable<Student> ds)
{
    Console.WriteLine("===DANH SACH SINH VIEN KHOA CNTT===");
    var ketQua = ds.Where(sv => sv.Khoa.Equals("CNTT", StringComparison.OrdinalIgnoreCase)).ToList();
    XuatDanhSachSinhVien(ketQua);
}

void XuatDanhSachGiaoVienLapTrinh(IEnumerable<Teacher> ds)
{
    Console.WriteLine("===DANH SACH GIAO VIEN CHUYEN MON LAP TRINH===");
    var ketQua = ds.Where(gv => gv.ChuyenMon.Equals("Lap trinh", StringComparison.OrdinalIgnoreCase)).ToList();
    XuatDanhSachGiaoVien(ketQua);
}

void XuatDanhSachSinhVienDiemCaoCNTT(IEnumerable<Student> ds)
{
    Console.WriteLine("===DANH SACH SINH VIEN CO DIEM TRUNG BINH CAO NHAT KHOA CNTT===");
    var sinhVienCNTT = ds.Where(sv => sv.Khoa.Equals("CNTT", StringComparison.OrdinalIgnoreCase)).ToList();
    if (!sinhVienCNTT.Any())
    {
        Console.WriteLine("Khong co sinh vien thuoc khoa CNTT.");
        return;
    }
    double diemCaoNhat = sinhVienCNTT.Max(sv => sv.DiemTB);
    var ketQua = sinhVienCNTT.Where(sv => sv.DiemTB == diemCaoNhat).ToList();
    XuatDanhSachSinhVien(ketQua);
}

void ThongKeSoLuongTheoXepLoaiHocLuc(IEnumerable<Student> ds)
{
    Console.WriteLine("===THONG KE SO LUONG SINH VIEN THEO XEP LOAI HOC LUC===");
    if (!ds.Any())
    {
        Console.WriteLine("Danh sach rong.");
        return;
    }
    var thongKe = ds.GroupBy(sv =>
        sv.DiemTB >= 8 ? "Gioi" :
        sv.DiemTB >= 6.5 ? "Kha" :
        sv.DiemTB >= 5 ? "Trung binh" : "Yeu");

    foreach (var item in thongKe)
    {
        Console.WriteLine($"Xep loai: {item.Key}, So luong: {item.Count()}");
    }
}

double NhapSoThuc(string thongBao, double min, double max)
{
    double gTri;
    while (true)
    {
        Console.Write(thongBao);
        string? input = Console.ReadLine();
        if (double.TryParse(input, out gTri) && gTri >= min && gTri <= max)
        {
            return gTri;
        }
        Console.WriteLine($"Vui long nhap mot so thuc trong khoang {min} den {max}.");
    }
}

string NhapChuoi(string thongBao)
{
    string? input;
    do
    {
        Console.Write(thongBao);
        input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("Vui long nhap mot chuoi khong rong.");
        }
    } while (string.IsNullOrWhiteSpace(input));
    return input;
}