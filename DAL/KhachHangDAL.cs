
#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using QuanLiCuaHangHoa.GUI.KhachHang;

namespace QuanLiCuaHangHoa.DAL
{
    public class KhachHangDAL
    {
        // =========================================================
        // 1. DỮ LIỆU KHÁCH HÀNG MẪU
        // =========================================================

        private static readonly List<KhachHangItem> _danhSachKhach = new()
        {
            new KhachHangItem
            {
                MaKH = "0001",
                HoTen = "Nguyễn Lan Anh",
                SoDienThoai = "0987654321",
                NgayTao = DateTime.Today.AddDays(-45),
                SoDon = 3,
                TongChiTieu = 4300000,
                GhiChuDiaChi = "",
                QuickNote = ""
            },

            new KhachHangItem
            {
                MaKH = "0004",
                HoTen = "Trần Minh Thư",
                SoDienThoai = "0912345678",
                NgayTao = DateTime.Today.AddDays(-12),
                SoDon = 2,
                TongChiTieu = 3000000,
                GhiChuDiaChi = "",
                QuickNote = ""
            }
        };

        // =========================================================
        // 2. LẤY DANH SÁCH KHÁCH HÀNG
        // =========================================================

        public List<KhachHangItem> LayTatCaKhachHang()
        {
            return _danhSachKhach;
        }

        // =========================================================
        // 3. TÌM KHÁCH HÀNG
        // =========================================================

        public KhachHangItem? TimTheoSoDienThoai(string? soDienThoai)
        {
            string sdt = ChuanHoaSoDienThoai(soDienThoai);

            if (string.IsNullOrWhiteSpace(sdt))
                return null;

            return _danhSachKhach.FirstOrDefault(
                x => ChuanHoaSoDienThoai(x.SoDienThoai) == sdt);
        }

        public KhachHangItem? TimTheoMa(string? maKH)
        {
            if (string.IsNullOrWhiteSpace(maKH))
                return null;

            return _danhSachKhach.FirstOrDefault(
                x => x.MaKH.Equals(
                    maKH.Trim(),
                    StringComparison.OrdinalIgnoreCase));
        }

        // =========================================================
        // 4. TẠO MÃ KHÁCH HÀNG
        // =========================================================

        public string TaoMaKhachHangMoi()
        {
            int max = _danhSachKhach
                .Select(x => int.TryParse(x.MaKH, out int ma) ? ma : 0)
                .DefaultIfEmpty(0)
                .Max();

            int next = max + 1;
            string maMoi;

            do
            {
                maMoi = next.ToString("D4");
                next++;
            }
            while (TimTheoMa(maMoi) != null);

            return maMoi;
        }

        // =========================================================
        // 5. THÊM KHÁCH HÀNG
        // =========================================================

        public bool ThemKhachHang(KhachHangItem khachHang)
        {
            if (khachHang == null)
                return false;

            string ten = (khachHang.HoTen ?? "").Trim();
            string sdt = ChuanHoaSoDienThoai(khachHang.SoDienThoai);

            if (string.IsNullOrWhiteSpace(ten))
                return false;

            if (sdt.Length < 9 || sdt.Length > 11)
                return false;

            // Không cho phép trùng số điện thoại.
            if (TimTheoSoDienThoai(sdt) != null)
                return false;

            if (string.IsNullOrWhiteSpace(khachHang.MaKH))
                khachHang.MaKH = TaoMaKhachHangMoi();

            if (TimTheoMa(khachHang.MaKH) != null)
                return false;

            khachHang.HoTen = ten;
            khachHang.SoDienThoai = sdt;

            // Chỉ gán ngày hiện tại nếu chưa có ngày tạo.
            if (khachHang.NgayTao == DateTime.MinValue)
                khachHang.NgayTao = DateTime.Now;

            khachHang.LichSuMua ??= new List<LichSuMuaItem>();

            _danhSachKhach.Add(khachHang);

            return true;
        }

        // =========================================================
        // 6. CẬP NHẬT KHÁCH HÀNG
        // =========================================================

        public bool CapNhatKhachHang(KhachHangItem khachHang)
        {
            if (khachHang == null)
                return false;

            var khachCu = TimTheoMa(khachHang.MaKH);

            if (khachCu == null)
                return false;

            string ten = (khachHang.HoTen ?? "").Trim();
            string sdt = ChuanHoaSoDienThoai(khachHang.SoDienThoai);

            if (string.IsNullOrWhiteSpace(ten))
                return false;

            if (sdt.Length < 9 || sdt.Length > 11)
                return false;

            bool trungSDT = _danhSachKhach.Any(x =>
                !x.MaKH.Equals(
                    khachHang.MaKH,
                    StringComparison.OrdinalIgnoreCase) &&
                ChuanHoaSoDienThoai(x.SoDienThoai) == sdt);

            if (trungSDT)
                return false;

            khachCu.HoTen = ten;
            khachCu.SoDienThoai = sdt;
            khachCu.GhiChuDiaChi = khachHang.GhiChuDiaChi;
            khachCu.QuickNote = khachHang.QuickNote;

            // Không thay đổi NgayTao khi cập nhật thông tin khách hàng.
            return true;
        }

        // =========================================================
        // 7. CHUẨN HÓA SỐ ĐIỆN THOẠI
        // =========================================================

        public static string ChuanHoaSoDienThoai(string? soDienThoai)
        {
            if (string.IsNullOrWhiteSpace(soDienThoai))
                return "";

            return new string(
                soDienThoai.Where(char.IsDigit).ToArray());
        }
    }
}
