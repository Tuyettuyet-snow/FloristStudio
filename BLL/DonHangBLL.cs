#nullable enable

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using QuanLiCuaHangHoa.DAL;
using QuanLiCuaHangHoa.GUI.TaoDon;

namespace QuanLiCuaHangHoa.BLL
{
    public class DonHangBLL
    {
        private readonly DonHangDAL _dal = new();
        private readonly KhachHangBLL _khachHangBLL = new();

        public List<SanPhamHoaItem> TimKiemSanPham(
            string loai,
            string tuKhoa)
        {
            string key = (tuKhoa ?? "").Trim();

            return _dal.LayDanhSachSanPham()
                .Where(sp =>
                    (string.IsNullOrWhiteSpace(loai) ||
                     loai == "Tất cả" ||
                     sp.LoaiHoa.Equals(
                         loai, StringComparison.OrdinalIgnoreCase)) &&
                    (string.IsNullOrWhiteSpace(key) ||
                     sp.TenHoa.Contains(
                         key, StringComparison.OrdinalIgnoreCase) ||
                     sp.MaSP.Contains(
                         key, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        public List<DonHangHienThiItem> LocDonHang(string trangThai)
        {
            return _dal.LayDanhSachDonHang()
                .Where(d =>
                    string.IsNullOrWhiteSpace(trangThai) ||
                    trangThai == "Tất cả" ||
                    d.TrangThai == trangThai)
                .ToList();
        }

        public decimal TinhTongThanhToan(
            IEnumerable<ChiTietDonTam> gioHang,
            bool isGiaoHang,
            string phiShipText)
        {
            if (gioHang == null)
                return 0;

            decimal tienHang = gioHang.Sum(x => x.ThanhTien);
            decimal phiShip = 0;

            if (isGiaoHang)
            {
                if (!decimal.TryParse(
                    (phiShipText ?? "").Trim(),
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out phiShip) || phiShip < 0)
                {
                    phiShip = 0;
                }
            }

            return tienHang + phiShip;
        }

        public (bool ok, string message, DonHangHienThiItem? donMoi)
            TaoDonHang(
                List<ChiTietDonTam> gioHang,
                string tenNguoiNhan,
                string sdtNguoiNhan,
                bool isGiaoHang,
                string diaChiGiao,
                string phiShipText)
        {
            // 1. Kiểm tra giỏ hàng.
            if (gioHang == null || gioHang.Count == 0)
                return (false, "Hãy chọn ít nhất 1 sản phẩm vào giỏ hàng.", null);

            if (gioHang.Any(x => x == null || x.SanPham == null))
                return (false, "Thông tin sản phẩm trong giỏ hàng không hợp lệ.", null);

            if (string.IsNullOrWhiteSpace(tenNguoiNhan))
                return (false, "Vui lòng nhập tên người nhận.", null);

            // 2. Chuẩn hóa và kiểm tra số điện thoại.
            string sdt = KhachHangDAL.ChuanHoaSoDienThoai(sdtNguoiNhan);

            if (sdt.Length < 9 || sdt.Length > 11)
                return (false, "Số điện thoại phải có từ 9 đến 11 chữ số.", null);

            if (isGiaoHang && string.IsNullOrWhiteSpace(diaChiGiao))
                return (false, "Vui lòng nhập địa chỉ giao hàng.", null);

            if (gioHang.Any(x => x.SoLuong <= 0))
                return (false, "Số lượng sản phẩm phải lớn hơn 0.", null);

            // 3. Kiểm tra phí vận chuyển.
            decimal phiShip = 0;

            if (isGiaoHang)
            {
                if (!decimal.TryParse(
                    (phiShipText ?? "").Trim(),
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out phiShip) || phiShip < 0)
                {
                    return (false, "Phí vận chuyển không hợp lệ.", null);
                }
            }

            // 4. Kiểm tra tồn kho.
            var dsKho = _dal.LayDanhSachSanPham();

            foreach (var item in gioHang)
            {
                var spKho = dsKho.FirstOrDefault(
                    x => x.MaSP == item.SanPham.MaSP);

                if (spKho == null)
                {
                    return (
                        false,
                        $"Không tìm thấy sản phẩm {item.SanPham.TenHoa}.",
                        null);
                }

                if (item.SoLuong > spKho.TonKho)
                {
                    return (
                        false,
                        $"Sản phẩm \"{spKho.TenHoa}\" không đủ tồn kho. Hiện còn {spKho.TonKho}.",
                        null);
                }
            }

            // 5. Tính tổng tiền.
            decimal tienHang = gioHang.Sum(x => x.ThanhTien);
            decimal tongTien = tienHang + (isGiaoHang ? phiShip : 0);

            // 6. Tạo mã đơn và thông tin đơn.
            string maMoi = _dal.TaoMaDonHangMoi();
            DateTime ngayDat = DateTime.Now;

            string diaChi = isGiaoHang
                ? diaChiGiao.Trim()
                : "Nhận tại quầy";

            string sanPhamDaMua = string.Join(
                "; ",
                gioHang.Select(x =>
                    $"{x.SanPham.TenHoa} x{x.SoLuong}"));

            var donMoi = new DonHangHienThiItem
            {
                MaDon = maMoi,
                KhachHang = tenNguoiNhan.Trim(),
                SoDienThoai = sdt,
                NgayDat = ngayDat,
                SanPhamDaMua = sanPhamDaMua,
                DiaChi = diaChi,
                TrangThai = "Chờ xử lý",
                TongTien = tongTien
            };

            // 7. Lưu đơn hàng trước.
            // DAL chỉ trừ tồn kho khi lưu đơn thành công.
            bool themThanhCong = _dal.ThemDonHang(donMoi, gioHang);

            if (!themThanhCong)
            {
                return (
                    false,
                    "Không thể tạo đơn. Vui lòng kiểm tra lại sản phẩm và tồn kho.",
                    null);
            }

            // 8. Tìm khách cũ hoặc tự tạo khách mới bằng số điện thoại.
            string diaChiKhach = isGiaoHang
                ? diaChiGiao.Trim()
                : "";

            var khachHang = _khachHangBLL.TimHoacTaoKhachHang(
                tenNguoiNhan,
                sdt,
                diaChiKhach);

            // 9. Liên kết đơn hàng với mã khách hàng.
            donMoi.MaKH = khachHang.MaKH;

            // 10. Ghi lịch sử mua hàng và cộng tổng chi tiêu.
            bool ghiNhanThanhCong = _khachHangBLL.GhiNhanDonHang(
                khachHang.MaKH,
                maMoi,
                ngayDat,
                sanPhamDaMua,
                tongTien,
                "Chờ xử lý");

            if (!ghiNhanThanhCong)
            {
                return (
                    true,
                    $"Đơn #{maMoi} đã được tạo, nhưng chưa ghi nhận được lịch sử khách hàng.",
                    donMoi);
            }

            return (
                true,
                $"Đã tạo đơn #{maMoi}. Đã cập nhật thông tin khách hàng.",
                donMoi);
        }

        public string ChuyenTrangThaiTiepTheo(
            string maDon,
            string trangThaiHienTai)
        {
            string trangThaiMoi = trangThaiHienTai switch
            {
                "Chờ xử lý" => "Đang giao",
                "Đang giao" => "Hoàn thành",
                "Hoàn thành" => "Hoàn thành",
                _ => "Chờ xử lý"
            };

            // Chỉ đồng bộ khi đơn hàng thực sự tồn tại.
            var don = _dal.TimDonTheoMa(maDon);

            if (don == null)
                return trangThaiHienTai;

            _dal.CapNhatTrangThaiDon(maDon, trangThaiMoi);

            // Cập nhật trạng thái trong lịch sử mua hàng của khách.
            _khachHangBLL.CapNhatTrangThaiDon(maDon, trangThaiMoi);

            return trangThaiMoi;
        }
    }
}