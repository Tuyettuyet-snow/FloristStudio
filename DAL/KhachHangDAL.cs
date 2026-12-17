using System.Collections.Generic;
using QuanLiCuaHangHoa.GUI.KhachHang;

namespace QuanLiCuaHangHoa.DAL
{
    public class KhachHangDAL
    {
        private readonly List<KhachHangItem> _danhSachKhach = new List<KhachHangItem>
        {
            new KhachHangItem
            {
                MaKH = "0001",
                HoTen = "Nguyễn Lan Anh",
                SoDienThoai = "0987654321",
                Hang = "VIP",
                SoDon = 3,
                TongChiTieu = 10000000,
                GhiChuDiaChi = "12 Lý Thường Kiệt, Hoàn Kiếm, Hà Nội",
                QuickNote = "Thích hoa tông pastel, giao buổi chiều",
                LichSuMua = new List<LichSuMuaItem>
                {
                    new LichSuMuaItem { MaDon = "00001", NgayDat = "09/07/2022", SanPhamDaMua = "Bó Hồng Đỏ Ecuador", TongTien = 1300000, TrangThai = "Hoàn thành" },
                    new LichSuMuaItem { MaDon = "00002", NgayDat = "09/07/2022", SanPhamDaMua = "Hộp Hoa Sinh Nhật", TongTien = 1500000, TrangThai = "Đang giao" },
                    new LichSuMuaItem { MaDon = "00003", NgayDat = "09/07/2023", SanPhamDaMua = "Chậu Lan Trắng", TongTien = 1500000, TrangThai = "Hoàn thành" }
                }
            },
            new KhachHangItem
            {
                MaKH = "0002",
                HoTen = "Nguyễn Lan Anh",
                SoDienThoai = "0987654321",
                Hang = "VIP",
                SoDon = 2,
                TongChiTieu = 3000000,
                GhiChuDiaChi = "Ghi chú / Địa chỉ mặc định",
                QuickNote = "Hay đặt kèm thiệp viết tay",
                LichSuMua = new List<LichSuMuaItem>
                {
                    new LichSuMuaItem { MaDon = "00004", NgayDat = "15/08/2023", SanPhamDaMua = "Bó Baby Trắng", TongTien = 1200000, TrangThai = "Hoàn thành" }
                }
            },
            new KhachHangItem
            {
                MaKH = "0003",
                HoTen = "Nguyễn Lan Anh",
                SoDienThoai = "0987654321",
                Hang = "VIP",
                SoDon = 4,
                TongChiTieu = 4000000,
                GhiChuDiaChi = "Ghi chú / Địa chỉ mặc định",
                QuickNote = "Ưu tiên gọi trước khi giao 15 phút",
                LichSuMua = new List<LichSuMuaItem>()
            },
            new KhachHangItem
            {
                MaKH = "0004",
                HoTen = "Trần Minh Thư",
                SoDienThoai = "0912345678",
                Hang = "Thường",
                SoDon = 2,
                TongChiTieu = 3000000,
                GhiChuDiaChi = "45 Nguyễn Trãi, Thanh Xuân, Hà Nội",
                QuickNote = "Khách đặt hoa chúc mừng khai trương",
                LichSuMua = new List<LichSuMuaItem>()
            }
        };

        public List<KhachHangItem> LayTatCaKhachHang()
        {
            // Sau này nối DB: SELECT ... FROM KhachHang
            return _danhSachKhach;
        }

        public void ThemKhachHang(KhachHangItem khMoi)
        {
            // Sau này nối DB: INSERT INTO KhachHang ...
            _danhSachKhach.Add(khMoi);
        }

        public void CapNhatKhachHang(KhachHangItem kh)
        {
            // Sau này nối DB: UPDATE KhachHang SET Hang = ..., QuickNote = ... WHERE MaKH = ...
            var target = _danhSachKhach.Find(x => x.MaKH == kh.MaKH);
            if (target != null)
            {
                target.Hang = kh.Hang;
                target.QuickNote = kh.QuickNote;
                target.GhiChuDiaChi = kh.GhiChuDiaChi;
            }
        }
    }
}