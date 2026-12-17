using System.Collections.Generic;
using QuanLiCuaHangHoa.GUI.TaoDon;

namespace QuanLiCuaHangHoa.DAL
{
    public class DonHangDAL
    {
        private readonly List<SanPhamHoaItem> _khoHoa = new List<SanPhamHoaItem>
        {
            new SanPhamHoaItem { MaSP = "SP01", TenHoa = "Mưa Thu", LoaiHoa = "Hoa lẻ", DonGia = 250000, TonKho = 15 },
            new SanPhamHoaItem { MaSP = "SP02", TenHoa = "Hồng Đỏ", LoaiHoa = "Hoa bó", DonGia = 250000, TonKho = 12 },
            new SanPhamHoaItem { MaSP = "SP03", TenHoa = "Cẩm Chướng", LoaiHoa = "Hoa bó", DonGia = 230000, TonKho = 18 },
            new SanPhamHoaItem { MaSP = "SP04", TenHoa = "Hướng Dương", LoaiHoa = "Lẵng hoa", DonGia = 480000, TonKho = 8 },
            new SanPhamHoaItem { MaSP = "SP05", TenHoa = "Lan Trắng", LoaiHoa = "Chậu hoa", DonGia = 950000, TonKho = 6 },
            new SanPhamHoaItem { MaSP = "SP06", TenHoa = "Baby Pastel", LoaiHoa = "Hoa lẻ", DonGia = 180000, TonKho = 20 },
            new SanPhamHoaItem { MaSP = "SP07", TenHoa = "Hộp Hồng Kem", LoaiHoa = "Hộp hoa", DonGia = 520000, TonKho = 9 },
            new SanPhamHoaItem { MaSP = "SP08", TenHoa = "Kệ Khai Trương", LoaiHoa = "Kệ hoa", DonGia = 1450000, TonKho = 4 }
        };

        private readonly List<DonHangHienThiItem> _danhSachDon = new List<DonHangHienThiItem>
        {
            new DonHangHienThiItem { MaDon = "20001001", KhachHang = "Hoài Anh", DiaChi = "70.25 Nhin, khe, Vận Hoa", TrangThai = "Chờ xử lý", TongTien = 480000 },
            new DonHangHienThiItem { MaDon = "20001002", KhachHang = "Khách lẻ", DiaChi = "70.36 Nhin, khe, Vận Hoa", TrangThai = "Đang giao", TongTien = 250000 }
        };

        public List<SanPhamHoaItem> LayDanhSachSanPham()
        {
            // Sau này nối DB: SELECT ... FROM SanPham
            return new List<SanPhamHoaItem>(_khoHoa);
        }

        public List<DonHangHienThiItem> LayDanhSachDonHang()
        {
            // Sau này nối DB: SELECT ... FROM DonHang
            return new List<DonHangHienThiItem>(_danhSachDon);
        }

        public void ThemDonHang(DonHangHienThiItem donMoi, List<ChiTietDonTam> chiTiet)
        {
            // Sau này nối DB: INSERT DonHang, INSERT ChiTietDonHang, UPDATE TonKho
            _danhSachDon.Insert(0, donMoi);
            foreach (var item in chiTiet)
            {
                var sp = _khoHoa.Find(x => x.MaSP == item.SanPham.MaSP);
                if (sp != null && sp.TonKho >= item.SoLuong)
                {
                    sp.TonKho -= item.SoLuong;
                }
            }
        }

        public void CapNhatTrangThaiDon(string maDon, string trangThaiMoi)
        {
            // Sau này nối DB: UPDATE DonHang SET TrangThai = @TrangThai WHERE MaDon = @MaDon
            var don = _danhSachDon.Find(x => x.MaDon == maDon);
            if (don != null)
            {
                don.TrangThai = trangThaiMoi;
            }
        }
    }
}