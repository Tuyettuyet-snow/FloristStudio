using System.Collections.Generic;
using System.Linq;
using QuanLiCuaHangHoa.DAL;
using QuanLiCuaHangHoa.GUI.KhachHang;

namespace QuanLiCuaHangHoa.BLL
{
    public class KhachHangBLL
    {
        private readonly KhachHangDAL _dal = new KhachHangDAL();

        public (int tongKhach, int khachVip) LayThongKe()
        {
            var ds = _dal.LayTatCaKhachHang();
            int tong = 124 + ds.Count;
            int vip = 31 + ds.Count(x => x.Hang == "VIP");
            return (tong, vip);
        }

        public List<KhachHangItem> LocKhachHang(string hang, string tuKhoa)
        {
            string key = (tuKhoa ?? "").Trim().ToLower();
            return _dal.LayTatCaKhachHang()
                .Where(kh =>
                    (string.IsNullOrEmpty(hang) || hang == "Tất cả" || kh.Hang == hang) &&
                    (string.IsNullOrEmpty(key) ||
                     kh.SoDienThoai.ToLower().Contains(key) ||
                     kh.HoTen.ToLower().Contains(key) ||
                     kh.MaKH.ToLower().Contains(key)))
                .ToList();
        }

        public KhachHangItem ThemKhachHangNhanh()
        {
            var ds = _dal.LayTatCaKhachHang();
            string maMoi = (ds.Count + 1).ToString("D4");
            var khMoi = new KhachHangItem
            {
                MaKH = maMoi,
                HoTen = $"Khách hàng {maMoi}",
                SoDienThoai = "0900000" + maMoi,
                Hang = "Thường",
                SoDon = 0,
                TongChiTieu = 0,
                GhiChuDiaChi = "Chưa có địa chỉ mặc định",
                QuickNote = ""
            };
            _dal.ThemKhachHang(khMoi);
            return khMoi;
        }

        public string DoiHangKhach(KhachHangItem kh)
        {
            kh.Hang = kh.Hang == "VIP" ? "Thường" : "VIP";
            _dal.CapNhatKhachHang(kh);
            return kh.Hang;
        }

        public void LuuQuickNote(KhachHangItem kh, string noteMoi)
        {
            kh.QuickNote = noteMoi;
            _dal.CapNhatKhachHang(kh);
        }
    }
}