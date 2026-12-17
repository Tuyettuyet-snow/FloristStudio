using System;
using System.Collections.Generic;
using System.Linq;
using QuanLiCuaHangHoa.DAL;
using QuanLiCuaHangHoa.GUI.TaoDon;

namespace QuanLiCuaHangHoa.BLL
{
    public class DonHangBLL
    {
        private readonly DonHangDAL _dal = new DonHangDAL();

        public List<SanPhamHoaItem> TimKiemSanPham(string loai, string tuKhoa)
        {
            string key = (tuKhoa ?? "").Trim().ToLower();
            return _dal.LayDanhSachSanPham()
                .Where(sp =>
                    (string.IsNullOrEmpty(loai) || loai == "Tất cả" || sp.LoaiHoa == loai) &&
                    (string.IsNullOrEmpty(key) ||
                     sp.TenHoa.ToLower().Contains(key) ||
                     sp.MaSP.ToLower().Contains(key)))
                .ToList();
        }

        public List<DonHangHienThiItem> LocDonHang(string trangThai)
        {
            return _dal.LayDanhSachDonHang()
                .Where(d => string.IsNullOrEmpty(trangThai) || trangThai == "Tất cả" || d.TrangThai == trangThai)
                .ToList();
        }

        public decimal TinhTongThanhToan(IEnumerable<ChiTietDonTam> gioHang, bool isGiaoHang, string phiShipText)
        {
            decimal tienHang = gioHang.Sum(x => x.ThanhTien);
            decimal phiShip = 0;
            if (isGiaoHang && decimal.TryParse((phiShipText ?? "").Trim(), out decimal p) && p >= 0)
            {
                phiShip = p;
            }
            return tienHang + phiShip;
        }

        public (bool ok, string message, DonHangHienThiItem? donMoi) TaoDonHang(
            List<ChiTietDonTam> gioHang,
            string tenNguoiNhan,
            string sdtNguoiNhan,
            bool isGiaoHang,
            string diaChiGiao,
            string phiShipText)
        {
            if (gioHang == null || gioHang.Count == 0)
                return (false, "Hãy chọn ít nhất 1 sản phẩm hoa vào giỏ.", null);

            if (string.IsNullOrWhiteSpace(tenNguoiNhan) || string.IsNullOrWhiteSpace(sdtNguoiNhan))
                return (false, "Vui lòng nhập tên và SĐT người nhận.", null);

            if (isGiaoHang && string.IsNullOrWhiteSpace(diaChiGiao))
                return (false, "Vui lòng nhập địa chỉ giao hàng.", null);

            var dsKho = _dal.LayDanhSachSanPham();
            foreach (var item in gioHang)
            {
                var spKho = dsKho.FirstOrDefault(x => x.MaSP == item.SanPham.MaSP);
                if (spKho == null || item.SoLuong > spKho.TonKho)
                    return (false, $"Sản phẩm \"{item.SanPham.TenHoa}\" không đủ tồn kho.", null);
            }

            decimal tong = TinhTongThanhToan(gioHang, isGiaoHang, phiShipText);
            int nextIndex = _dal.LayDanhSachDonHang().Count + 1;
            string maMoi = (20001000 + nextIndex).ToString();

            var donMoi = new DonHangHienThiItem
            {
                MaDon = maMoi,
                KhachHang = tenNguoiNhan.Trim(),
                DiaChi = isGiaoHang ? diaChiGiao.Trim() : "Nhận tại quầy",
                TrangThai = "Chờ xử lý",
                TongTien = tong
            };

            _dal.ThemDonHang(donMoi, gioHang);
            return (true, $"Đã tạo đơn #{maMoi}.", donMoi);
        }

        public string ChuyenTrangThaiTiepTheo(string maDon, string trangThaiHienTai)
        {
            string trangThaiMoi = trangThaiHienTai switch
            {
                "Chờ xử lý" => "Đang giao",
                "Đang giao" => "Hoàn thành",
                _ => "Chờ xử lý"
            };
            _dal.CapNhatTrangThaiDon(maDon, trangThaiMoi);
            return trangThaiMoi;
        }
    }
}