
using System;
using System.Collections.Generic;

namespace QuanLiCuaHangHoa.DAL
{
    public class DanhMucDTO
    {
        public int MaDM { get; set; }
        public string TenDM { get; set; } = string.Empty;
    }

    public class SanPhamDTO
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; } = string.Empty;
        public int MaDM { get; set; }
        public string TenDM { get; set; } = string.Empty;
        public decimal GiaBan { get; set; }
        public decimal GiaNhap { get; set; }
        public int SoLuongTon { get; set; }
        public string HinhAnh { get; set; } = string.Empty;
        public int TonToiThieu { get; set; } = 5;
    }

    public class PhieuKhoDTO
    {
        public int MaPhieu { get; set; }
        public string Loai { get; set; } = "Nhập";
        public DateTime NgayLap { get; set; } = DateTime.Now;
        public string GhiChu { get; set; } = string.Empty;
    }

    public class ChiTietPhieuKhoDTO
    {
        public int MaPhieu { get; set; }
        public int MaSP { get; set; }
        public string TenSP { get; set; } = string.Empty;
        public int SoLuong { get; set; }
    }

    // NGUỒN DỮ LIỆU DUY NHẤT DÙNG CHUNG TOÀN ỨNG DỤNG.
    // Không tạo danh sách sản phẩm riêng trong DonHangDAL.
    public static class KhoDuLieuTam
    {
        public static List<DanhMucDTO> DanhMucs { get; } = new()
        {
            new() { MaDM = 1, TenDM = "Hoa bó tươi" },
            new() { MaDM = 2, TenDM = "Hoa giỏ" },
            new() { MaDM = 3, TenDM = "Hoa nhập khẩu" },
            new() { MaDM = 4, TenDM = "Hoa tươi lẻ" }
        };

        public static List<SanPhamDTO> SanPhams { get; } = new()
        {
            new()
            {
                MaSP = 1, TenSP = "Bó Hoa Hồng Đỏ",
                MaDM = 1, TenDM = "Hoa bó tươi",
                GiaNhap = 140000, GiaBan = 250000,
                SoLuongTon = 14, TonToiThieu = 5
            },
            new()
            {
                MaSP = 2, TenSP = "Bó Hồng Pastel",
                MaDM = 1, TenDM = "Hoa bó tươi",
                GiaNhap = 180000, GiaBan = 320000,
                SoLuongTon = 4, TonToiThieu = 5
            },
            new()
            {
                MaSP = 3, TenSP = "Tulip Hà Lan",
                MaDM = 3, TenDM = "Hoa nhập khẩu",
                GiaNhap = 290000, GiaBan = 450000,
                SoLuongTon = 0, TonToiThieu = 5
            },
            new()
            {
                MaSP = 4, TenSP = "Giỏ Lan Hồ Điệp",
                MaDM = 2, TenDM = "Hoa giỏ",
                GiaNhap = 520000, GiaBan = 850000,
                SoLuongTon = 9, TonToiThieu = 5
            },
            new()
            {
                MaSP = 5, TenSP = "Bó Baby Trắng",
                MaDM = 1, TenDM = "Hoa bó tươi",
                GiaNhap = 110000, GiaBan = 210000,
                SoLuongTon = 22, TonToiThieu = 5
            },
            new()
            {
                MaSP = 6, TenSP = "Hoa Hướng Dương",
                MaDM = 4, TenDM = "Hoa tươi lẻ",
                GiaNhap = 95000, GiaBan = 180000,
                SoLuongTon = 3, TonToiThieu = 5
            }
        };

        public static List<PhieuKhoDTO> PhieuKhos { get; } = new()
        {
            new()
            {
                MaPhieu = 1,
                Loai = "Nhập",
                NgayLap = DateTime.Now.AddDays(-2),
                GhiChu = "Nhập lô hoa Đà Lạt sáng"
            },
            new()
            {
                MaPhieu = 2,
                Loai = "Xuất",
                NgayLap = DateTime.Now.AddDays(-1),
                GhiChu = "Xuất hoa cắm sự kiện"
            }
        };

        public static List<ChiTietPhieuKhoDTO> ChiTietPhieuKhos { get; } = new()
        {
            new() { MaPhieu = 1, MaSP = 1, TenSP = "Bó Hoa Hồng Đỏ", SoLuong = 10 },
            new() { MaPhieu = 1, MaSP = 5, TenSP = "Bó Baby Trắng", SoLuong = 15 },
            new() { MaPhieu = 2, MaSP = 2, TenSP = "Bó Hồng Pastel", SoLuong = 4 }
        };
    }
}
