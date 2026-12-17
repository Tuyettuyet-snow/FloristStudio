namespace QuanLiCuaHangHoa.DAL
{
    // 1. Bảng DanhMuc (MaDM, TenDM)
    public class DanhMucDTO
    {
        public int MaDM { get; set; }
        public string TenDM { get; set; } = string.Empty;
    }

    // 2. Bảng SanPham (MaSP, TenSP, MaDM, GiaBan, GiaNhap, SoLuongTon, HinhAnh, TonToiThieu)
    public class SanPhamDTO
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; } = string.Empty;
        public int MaDM { get; set; }
        public string TenDM { get; set; } = string.Empty; // Dùng để hiển thị tên danh mục
        public decimal GiaBan { get; set; }
        public decimal GiaNhap { get; set; }
        public int SoLuongTon { get; set; }
        public string HinhAnh { get; set; } = string.Empty;
        public int TonToiThieu { get; set; } = 5;
    }

    // 3. Bảng PhieuKho (MaPhieu, Loai, NgayLap, GhiChu)
    public class PhieuKhoDTO
    {
        public int MaPhieu { get; set; }
        public string Loai { get; set; } = "Nhập"; // "Nhập" hoặc "Xuất"
        public DateTime NgayLap { get; set; } = DateTime.Now;
        public string GhiChu { get; set; } = string.Empty;
    }

    // 4. Bảng ChiTietPhieuKho (MaPhieu, MaSP, SoLuong)
    public class ChiTietPhieuKhoDTO
    {
        public int MaPhieu { get; set; }
        public int MaSP { get; set; }
        public string TenSP { get; set; } = string.Empty;
        public int SoLuong { get; set; }
    }

    // Kho dữ liệu dùng chung trên RAM (sau này thay bằng SqlCommand trong DAL)
    public static class KhoDuLieuTam
    {
        public static List<DanhMucDTO> DanhMucs { get; } = new()
        {
            new DanhMucDTO { MaDM = 1, TenDM = "Hoa bó tươi" },
            new DanhMucDTO { MaDM = 2, TenDM = "Hoa giỏ" },
            new DanhMucDTO { MaDM = 3, TenDM = "Hoa nhập khẩu" },
            new DanhMucDTO { MaDM = 4, TenDM = "Hoa tươi lẻ" }
        };

        public static List<SanPhamDTO> SanPhams { get; } = new()
        {
            new SanPhamDTO { MaSP = 1, TenSP = "Bó Hoa Hồng Đỏ", MaDM = 1, TenDM = "Hoa bó tươi", GiaNhap = 140000, GiaBan = 250000, SoLuongTon = 14, TonToiThieu = 5 },
            new SanPhamDTO { MaSP = 2, TenSP = "Bó Hồng Pastel", MaDM = 1, TenDM = "Hoa bó tươi", GiaNhap = 180000, GiaBan = 320000, SoLuongTon = 4, TonToiThieu = 5 },
            new SanPhamDTO { MaSP = 3, TenSP = "Tulip Hà Lan", MaDM = 3, TenDM = "Hoa nhập khẩu", GiaNhap = 290000, GiaBan = 450000, SoLuongTon = 0, TonToiThieu = 5 },
            new SanPhamDTO { MaSP = 4, TenSP = "Giỏ Lan Hồ Điệp", MaDM = 2, TenDM = "Hoa giỏ", GiaNhap = 520000, GiaBan = 850000, SoLuongTon = 9, TonToiThieu = 5 },
            new SanPhamDTO { MaSP = 5, TenSP = "Bó Baby Trắng", MaDM = 1, TenDM = "Hoa bó tươi", GiaNhap = 110000, GiaBan = 210000, SoLuongTon = 22, TonToiThieu = 5 },
            new SanPhamDTO { MaSP = 6, TenSP = "Hoa Hướng Dương", MaDM = 4, TenDM = "Hoa tươi lẻ", GiaNhap = 95000, GiaBan = 180000, SoLuongTon = 3, TonToiThieu = 5 }
        };

        public static List<PhieuKhoDTO> PhieuKhos { get; } = new()
        {
            new PhieuKhoDTO { MaPhieu = 1, Loai = "Nhập", NgayLap = DateTime.Now.AddDays(-2), GhiChu = "Nhập lô hoa Đà Lạt sáng" },
            new PhieuKhoDTO { MaPhieu = 2, Loai = "Xuất", NgayLap = DateTime.Now.AddDays(-1), GhiChu = "Xuất hoa cắm sự kiện" }
        };

        public static List<ChiTietPhieuKhoDTO> ChiTietPhieuKhos { get; } = new()
        {
            new ChiTietPhieuKhoDTO { MaPhieu = 1, MaSP = 1, TenSP = "Bó Hoa Hồng Đỏ", SoLuong = 10 },
            new ChiTietPhieuKhoDTO { MaPhieu = 1, MaSP = 5, TenSP = "Bó Baby Trắng", SoLuong = 15 },
            new ChiTietPhieuKhoDTO { MaPhieu = 2, MaSP = 2, TenSP = "Bó Hồng Pastel", SoLuong = 4 }
        };
    }
}