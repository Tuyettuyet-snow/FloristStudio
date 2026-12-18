#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using QuanLiCuaHangHoa.GUI.TaoDon;

namespace QuanLiCuaHangHoa.DAL
{
    public class DonHangDAL
    {
        private static readonly List<DonHangHienThiItem> _danhSachDon = new()
        {
            new DonHangHienThiItem
            {
                MaDon = "20001001",
                KhachHang = "Hoài Anh",
                DiaChi = "Nhận tại quầy",
                TrangThai = "Chờ xử lý",
                TongTien = 480000,
                NgayDat = DateTime.Now
            },
            new DonHangHienThiItem
            {
                MaDon = "20001002",
                KhachHang = "Khách lẻ",
                DiaChi = "Giao hàng",
                TrangThai = "Đang giao",
                TongTien = 250000,
                NgayDat = DateTime.Now
            }
        };

        public List<SanPhamHoaItem> LayDanhSachSanPham()
        {
            return KhoDuLieuTam.SanPhams
                .OrderBy(x => x.MaSP)
                .Select(sp => new SanPhamHoaItem
                {
                    MaSP = $"SP{sp.MaSP:D2}",
                    TenHoa = sp.TenSP,
                    LoaiHoa = sp.TenDM,
                    DonGia = sp.GiaBan,
                    TonKho = sp.SoLuongTon,
                    HinhAnh = sp.HinhAnh
                })
                .ToList();
        }

        public List<DonHangHienThiItem> LayDanhSachDonHang()
        {
            return _danhSachDon
                .Select(SaoChepDonHang)
                .OrderByDescending(x => x.MaDon)
                .ToList();
        }

        private static DonHangHienThiItem SaoChepDonHang(
            DonHangHienThiItem don)
        {
            return new DonHangHienThiItem
            {
                MaDon = don.MaDon,
                MaKH = don.MaKH,
                KhachHang = don.KhachHang,
                SoDienThoai = don.SoDienThoai,
                NgayDat = don.NgayDat,
                SanPhamDaMua = don.SanPhamDaMua,
                DiaChi = don.DiaChi,
                TrangThai = don.TrangThai,
                TongTien = don.TongTien
            };
        }

        public string TaoMaDonHangMoi()
        {
            int max = _danhSachDon
                .Select(x =>
                {
                    string digits = new string(
                        (x.MaDon ?? "").Where(char.IsDigit).ToArray());

                    return int.TryParse(digits, out int number)
                        ? number
                        : 20001000;
                })
                .DefaultIfEmpty(20001000)
                .Max();

            return (max + 1).ToString();
        }

        public bool ThemDonHang(
            DonHangHienThiItem donMoi,
            List<ChiTietDonTam> chiTiet)
        {
            if (donMoi == null || chiTiet == null || chiTiet.Count == 0)
                return false;

            if (string.IsNullOrWhiteSpace(donMoi.MaDon))
                return false;

            if (_danhSachDon.Any(x => x.MaDon == donMoi.MaDon))
                return false;

            // Kiểm tra toàn bộ sản phẩm trước khi trừ kho.
            foreach (var item in chiTiet)
            {
                if (item?.SanPham == null || item.SoLuong <= 0)
                    return false;

                string maSPText = (item.SanPham.MaSP ?? "")
                    .Replace("SP", "", StringComparison.OrdinalIgnoreCase);

                if (!int.TryParse(maSPText, out int maSP))
                    return false;

                var sanPham = KhoDuLieuTam.SanPhams
                    .FirstOrDefault(x => x.MaSP == maSP);

                if (sanPham == null || sanPham.SoLuongTon < item.SoLuong)
                    return false;
            }

            // Chỉ trừ kho sau khi tất cả sản phẩm đều hợp lệ.
            foreach (var item in chiTiet)
            {
                string maSPText = item.SanPham.MaSP
                    .Replace("SP", "", StringComparison.OrdinalIgnoreCase);

                int maSP = int.Parse(maSPText);

                var sanPham = KhoDuLieuTam.SanPhams
                    .First(x => x.MaSP == maSP);

                sanPham.SoLuongTon -= item.SoLuong;
            }

            _danhSachDon.Insert(0, donMoi);
            return true;
        }

        public void CapNhatTrangThaiDon(
            string maDon,
            string trangThaiMoi)
        {
            var don = _danhSachDon.FirstOrDefault(
                x => x.MaDon == maDon);

            if (don != null)
                don.TrangThai = trangThaiMoi;
        }

        public DonHangHienThiItem? TimDonTheoMa(string maDon)
        {
            var don = _danhSachDon.FirstOrDefault(
                x => x.MaDon == maDon);

            return don == null ? null : SaoChepDonHang(don);
        }
    }
}