
#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using QuanLiCuaHangHoa.DAL;
using QuanLiCuaHangHoa.GUI.KhachHang;

namespace QuanLiCuaHangHoa.BLL
{
    public class KhachHangBLL
    {
        private readonly KhachHangDAL _dal = new();

        // =========================================================
        // 1. LẤY DANH SÁCH KHÁCH HÀNG
        // =========================================================

        public List<KhachHangItem> LayTatCaKhachHang()
        {
            return _dal.LayTatCaKhachHang();
        }

        // =========================================================
        // 2. TÌM KHÁCH HÀNG
        // =========================================================

        public KhachHangItem? TimKhachHangTheoSDT(string? sdt)
        {
            string soDienThoai =
                KhachHangDAL.ChuanHoaSoDienThoai(sdt);

            if (string.IsNullOrWhiteSpace(soDienThoai))
                return null;

            return _dal.TimTheoSoDienThoai(soDienThoai);
        }

        public KhachHangItem? TimKhachHangTheoMa(string? maKH)
        {
            if (string.IsNullOrWhiteSpace(maKH))
                return null;

            return _dal.TimTheoMa(maKH.Trim());
        }

        // =========================================================
        // 3. PHÂN LOẠI KHÁCH HÀNG TRONG TRANG QUẢN LÝ
        // =========================================================

        // Khách mới: 0 hoặc 1 đơn.
        // Khách cũ: từ 2 đơn trở lên.

        private static bool LaKhachMoi(KhachHangItem kh)
        {
            return kh.SoDon < 2;
        }

        private static bool LaKhachCu(KhachHangItem kh)
        {
            return kh.SoDon >= 2;
        }

        // =========================================================
        // 4. THỐNG KÊ KHÁCH HÀNG TRONG TRANG QUẢN LÝ
        // =========================================================

        public (int tongKhach, int khachMoi, int khachCu) LayThongKe()
        {
            var ds = _dal.LayTatCaKhachHang();

            int khachMoi = ds.Count(LaKhachMoi);
            int khachCu = ds.Count(LaKhachCu);

            return (
                tongKhach: ds.Count,
                khachMoi: khachMoi,
                khachCu: khachCu
            );
        }

        // =========================================================
        // 5. LỌC VÀ TÌM KIẾM KHÁCH HÀNG
        // =========================================================

        public List<KhachHangItem> LocKhachHang(
            string loaiKhach,
            string tuKhoa)
        {
            string key = (tuKhoa ?? "").Trim();

            string keySDT =
                KhachHangDAL.ChuanHoaSoDienThoai(key);

            return _dal.LayTatCaKhachHang()
                .Where(kh =>
                {
                    bool dungLoai =
                        string.IsNullOrWhiteSpace(loaiKhach) ||
                        loaiKhach == "Tất cả" ||
                        (loaiKhach == "Khách mới" && LaKhachMoi(kh)) ||
                        (loaiKhach == "Khách cũ" && LaKhachCu(kh));

                    bool dungTuKhoa =
                        string.IsNullOrWhiteSpace(key) ||
                        (kh.HoTen ?? "").Contains(
                            key,
                            StringComparison.OrdinalIgnoreCase) ||
                        (kh.MaKH ?? "").Contains(
                            key,
                            StringComparison.OrdinalIgnoreCase) ||
                        (
                            keySDT.Length > 0 &&
                            KhachHangDAL.ChuanHoaSoDienThoai(
                                kh.SoDienThoai).Contains(keySDT)
                        );

                    return dungLoai && dungTuKhoa;
                })
                .ToList();
        }

        // =========================================================
        // 6. TÌM HOẶC TẠO KHÁCH HÀNG
        // =========================================================

        public KhachHangItem TimHoacTaoKhachHang(
            string hoTen,
            string sdt,
            string diaChi)
        {
            string ten = (hoTen ?? "").Trim();

            string so =
                KhachHangDAL.ChuanHoaSoDienThoai(sdt);

            string diaChiMoi = (diaChi ?? "").Trim();

            if (string.IsNullOrWhiteSpace(ten))
                throw new ArgumentException(
                    "Vui lòng nhập tên khách hàng.");

            if (so.Length < 9 || so.Length > 11)
                throw new ArgumentException(
                    "Số điện thoại phải có từ 9 đến 11 chữ số.");

            // Tìm khách hàng theo số điện thoại.
            var khachCu = _dal.TimTheoSoDienThoai(so);

            if (khachCu != null)
            {
                // Dùng lại khách hàng đã tồn tại.
                // Không thay đổi ngày tạo.
                khachCu.HoTen = ten;
                khachCu.SoDienThoai = so;

                if (!string.IsNullOrWhiteSpace(diaChiMoi))
                    khachCu.GhiChuDiaChi = diaChiMoi;

                _dal.CapNhatKhachHang(khachCu);

                return khachCu;
            }

            // Tạo khách hàng mới.
            var khachMoi = new KhachHangItem
            {
                MaKH = _dal.TaoMaKhachHangMoi(),
                HoTen = ten,
                SoDienThoai = so,

                // Ghi nhận chính xác thời điểm tạo khách.
                NgayTao = DateTime.Now,

                SoDon = 0,
                TongChiTieu = 0,
                GhiChuDiaChi = diaChiMoi,
                QuickNote = "",
                LichSuMua = new List<LichSuMuaItem>()
            };

            if (!_dal.ThemKhachHang(khachMoi))
            {
                throw new InvalidOperationException(
                    "Không thể tạo khách hàng mới.");
            }

            return khachMoi;
        }

        // =========================================================
        // 7. THÊM KHÁCH HÀNG
        // =========================================================

        public bool ThemKhachHang(KhachHangItem khachHang)
        {
            if (khachHang == null)
                return false;

            string sdt =
                KhachHangDAL.ChuanHoaSoDienThoai(
                    khachHang.SoDienThoai);

            if (sdt.Length < 9 || sdt.Length > 11)
                return false;

            // Không cho phép trùng số điện thoại.
            var khachTrung = _dal.TimTheoSoDienThoai(sdt);

            if (khachTrung != null)
                return false;

            khachHang.SoDienThoai = sdt;

            // Nếu chưa có ngày tạo thì lấy thời điểm hiện tại.
            if (khachHang.NgayTao == DateTime.MinValue)
                khachHang.NgayTao = DateTime.Now;

            return _dal.ThemKhachHang(khachHang);
        }

        // =========================================================
        // 8. CẬP NHẬT KHÁCH HÀNG
        // =========================================================

        public bool CapNhatKhachHang(KhachHangItem khachHang)
        {
            if (khachHang == null ||
                string.IsNullOrWhiteSpace(khachHang.MaKH))
            {
                return false;
            }

            string sdt =
                KhachHangDAL.ChuanHoaSoDienThoai(
                    khachHang.SoDienThoai);

            if (sdt.Length < 9 || sdt.Length > 11)
                return false;

            var khachTrung = _dal.TimTheoSoDienThoai(sdt);

            if (khachTrung != null &&
                !string.Equals(
                    khachTrung.MaKH,
                    khachHang.MaKH,
                    StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            khachHang.SoDienThoai = sdt;

            return _dal.CapNhatKhachHang(khachHang);
        }

        // =========================================================
        // 9. GHI NHẬN ĐƠN HÀNG CHO KHÁCH HÀNG
        // =========================================================

        public bool GhiNhanDonHang(
            string maKH,
            string maDon,
            DateTime ngayDat,
            string sanPhamDaMua,
            decimal tongTien,
            string trangThai)
        {
            if (string.IsNullOrWhiteSpace(maKH) ||
                string.IsNullOrWhiteSpace(maDon) ||
                tongTien < 0)
            {
                return false;
            }

            var kh = _dal.TimTheoMa(maKH);

            if (kh == null)
                return false;

            kh.LichSuMua ??= new List<LichSuMuaItem>();

            // Không ghi nhận trùng mã đơn.
            if (kh.LichSuMua.Any(x =>
                x.MaDon.Equals(
                    maDon,
                    StringComparison.OrdinalIgnoreCase)))
            {
                return false;
            }

            kh.LichSuMua.Add(new LichSuMuaItem
            {
                MaDon = maDon.Trim(),
                NgayDat = ngayDat.ToString("dd/MM/yyyy HH:mm"),
                SanPhamDaMua = sanPhamDaMua ?? "",
                TongTien = tongTien,
                TrangThai = trangThai ?? "Chờ xử lý"
            });

            // Cập nhật số đơn và tổng chi tiêu.
            kh.SoDon = kh.LichSuMua.Count;
            kh.TongChiTieu += tongTien;

            // Không thay đổi NgayTao khi khách phát sinh đơn mới.
            return _dal.CapNhatKhachHang(kh);
        }

        // =========================================================
        // 10. CẬP NHẬT TRẠNG THÁI ĐƠN HÀNG
        // =========================================================

        public bool CapNhatTrangThaiDon(
            string maDon,
            string trangThaiMoi)
        {
            if (string.IsNullOrWhiteSpace(maDon) ||
                string.IsNullOrWhiteSpace(trangThaiMoi))
            {
                return false;
            }

            foreach (var kh in _dal.LayTatCaKhachHang())
            {
                kh.LichSuMua ??= new List<LichSuMuaItem>();

                var lichSu = kh.LichSuMua.FirstOrDefault(x =>
                    x.MaDon.Equals(
                        maDon,
                        StringComparison.OrdinalIgnoreCase));

                if (lichSu == null)
                    continue;

                lichSu.TrangThai = trangThaiMoi.Trim();

                return _dal.CapNhatKhachHang(kh);
            }

            return false;
        }

        // =========================================================
        // 11. LƯU GHI CHÚ NHANH
        // =========================================================

        public bool LuuQuickNote(
            string maKH,
            string noiDung)
        {
            if (string.IsNullOrWhiteSpace(maKH))
                return false;

            var kh = _dal.TimTheoMa(maKH);

            if (kh == null)
                return false;

            kh.QuickNote = noiDung ?? "";

            return _dal.CapNhatKhachHang(kh);
        }
    }
}
