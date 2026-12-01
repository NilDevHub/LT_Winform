using Lab01_02;
using System.Linq;

Console.OutputEncoding = System.Text.Encoding.UTF8;

List<Student> ds = new List<Student>();
bool tiepTuc = true;

while (tiepTuc)
{
    Console.WriteLine("===CHUONG TRINH QUAN LY SINH VIEN===");
    Console.WriteLine("1 - Them sinh vien");
    Console.WriteLine("2 - Xuat danh sach sinh vien");
    Console.WriteLine("3 - Tim sinh vien theo ho ten");
    Console.WriteLine("4 - Loc sinh vien theo khoa");
    Console.WriteLine("5 - Sap xep sinh vien theo diem trung binh (giam dan");
    Console.WriteLine("6 - Thong ke so luong va diem trung binh theo tung khoa");
    Console.WriteLine("0 - Thoat chuong trinh");
    Console.Write("Nhap lua chon cua ban: ");
    string? luaChon = Console.ReadLine();
    switch (luaChon)
    {
        case "1":
            ThemSinhVien(ds);
            break;
        case "2":
            XuatDanhSachSinhVien(ds);
            break;
        case "3":
            TimSinhVienTheoHoTen(ds);
            break;
        case "4":
            LocSinhVienTheoKhoa(ds);
            break;
        case "5":
            SapXepSinhVienTheoDiemTB(ds);
            break;
        case "6":
            ThongKeSoLuongVaDiemTBTheoKhoa(ds);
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

void ThemSinhVien(List<Student> students)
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

void TimSinhVienTheoHoTen(List<Student> ds)
{
    Console.WriteLine("===TIM SINH VIEN THEO HO TEN===");
    Console.Write("Nhap ho ten can tim: ");
    string tuKhoa = Console.ReadLine() ?? "";
    var ketQua = ds.Where(sv => sv.HoTen.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase)).ToList();
    XuatDanhSachSinhVien(ketQua);
}

void LocSinhVienTheoKhoa(List<Student> ds)
{
    Console.WriteLine("===LOC SINH VIEN THEO KHOA===");
    Console.Write("Nhap khoa can loc: ");
    string khoa = Console.ReadLine() ?? "";
    var ketQua = ds.Where(sv => sv.Khoa.Equals(khoa, StringComparison.OrdinalIgnoreCase)).ToList();
    XuatDanhSachSinhVien(ketQua);
}

void SapXepSinhVienTheoDiemTB(List<Student> ds)
{
    Console.WriteLine("===SAP XEP SINH VIEN THEO DIEM TRUNG BINH (GIAM DAN)===");
    var ketQua = ds.OrderByDescending(sv => sv.DiemTB).ToList();
    XuatDanhSachSinhVien(ketQua);
}

void ThongKeSoLuongVaDiemTBTheoKhoa(List<Student> ds)
{
    Console.WriteLine("===THONG KE SO LUONG VA DIEM TRUNG BINH THEO TUNG KHOA===");

    if (!ds.Any())
    {
        Console.WriteLine("Danh sach rong.");
        return;
    }

    var thongKe = ds.GroupBy(sv => sv.Khoa)
                   .Select(g => new
                   {
                       Khoa = g.Key,
                       SoLuong = g.Count(),
                       DiemTB = g.Average(sv => sv.DiemTB)
                   })
                   .OrderByDescending(x => x.SoLuong);
    foreach (var item in thongKe)
    {
        Console.WriteLine($"Khoa: {item.Khoa}, So luong: {item.SoLuong}, Diem trung binh: {item.DiemTB:F2}");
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