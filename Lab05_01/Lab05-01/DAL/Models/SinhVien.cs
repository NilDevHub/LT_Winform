using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Models
{
    internal class SinhVien
    {
        public List<SinhVien> LayDanhSach()
        {
            using var db = new QuanLySinhVienDbContext();
            // Gợi ý: cần Include Khoa không? Sắp xếp theo gì cho dễ nhìn? 
            return /* ... */;
        }

        public SinhVien? LayTheoId(int id)
        {
            using var db = new QuanLySinhVienDbContext();
            // Gợi ý: FirstOrDefault theo Id, đừng quên Include 
            return /* ... */;
        }

        public bool KiemTraTrungMa(string maSV)
        {
            using var db = new QuanLySinhVienDbContext();
            // Gợi ý: dùng Any(), không dùng Where().Count() > 0 (thừa) 
            return /* ... */;
        }

        public void ThemMoi(SinhVien sv)
        {
            using var db = new QuanLySinhVienDbContext();
            // Gợi ý: Add() rồi đừng quên bước ghi thật xuống database 
        }

        public void CapNhat(SinhVien sv)
        {
            using var db = new QuanLySinhVienDbContext();

            // Bước 1: Tìm lại bản ghi GỐC trong database theo sv.Id 
            // (không dùng trực tiếp object "sv" truyền vào để Update, 
            //  vì nó KHÔNG được DbContext này theo dõi — EF Core sẽ không biết đường nào 
            mà lưu) 
        SinhVien? svTrongDb = /* ... */;

            if (svTrongDb == null)
            {
                // Gợi ý: nên làm gì nếu không tìm thấy? Trả về im lặng hay báo lỗi? 
            }

            // Bước 2: Gán lại từng thuộc tính từ "sv" (dữ liệu mới) vào "svTrongDb" (bản 
            ghi gốc) 
        // Gợi ý: KHÔNG gán Id và KHÔNG gán MaSV (vì sao?) 


            // Bước 3: Lưu thay đổi 
    }

        public void Xoa(int id)
        {
            using var db = new QuanLySinhVienDbContext();
            // Gợi ý: Tìm trước, kiểm tra null, rồi mới Remove + Save 
        }

        public List<SinhVien> TimKiem(string? tuKhoaVanBan, int? khoaId,
            double diemTu, double diemDen, bool baoGomChuaCoDiem)
        {
            using var db = new QuanLySinhVienDbContext();

            // Bước 1: Bắt đầu truy vấn với Include, dùng AsQueryable() để có thể "xếp 
            chồng" thêm Where() 
            var truyVan = /* ... */;

            // Bước 2: Nếu có nhập từ khóa -> lọc theo MaSV hoặc HoTen (Contains, không 
            phân biệt hoa / thường) 


        // Bước 3: Nếu có chọn Khoa -> lọc thêm theo KhoaId 


            // Bước 4: Khoảng Điểm TB — đây là phần khó nhất. 
            // Câu hỏi: Vì sao không thể viết thẳng 
            //     truyVan.Where(sv => sv.DiemTB >= diemTu && sv.DiemTB <= diemDen) 
            // mà phải .ToList() ra bộ nhớ trước rồi mới .Where() tiếp? 
            // Gợi ý: nghĩ về sinh viên CHƯA CÓ điểm (DiemTB = null) — họ có nên xuất hiện 
            // trong kết quả hay không, tùy vào "baoGomChuaCoDiem"? 

        return /* ... */;
        }
    }
}
}
