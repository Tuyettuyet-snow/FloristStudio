
#nullable enable

using System;
using System.Collections.Generic;

namespace QuanLiCuaHangHoa.GUI.KhachHang
{
    public class LichSuMuaItem
    {
        public string MaDon { get; set; } = "";
        public string NgayDat { get; set; } = "";
        public string SanPhamDaMua { get; set; } = "";
        public decimal TongTien { get; set; }
        public string TrangThai { get; set; } = "Chờ xử lý";
    }

    public class KhachHangItem
    {
        public string MaKH { get; set; } = "";
        public string HoTen { get; set; } = "";
        public string SoDienThoai { get; set; } = "";

        // Ngày tạo khách hàng trong hệ thống.
        // Chỉ gán ngày khi khách hàng thực sự được thêm.
        public DateTime NgayTao { get; set; } = DateTime.MinValue;

        public int SoDon { get; set; }
        public decimal TongChiTieu { get; set; }

        public string GhiChuDiaChi { get; set; } = "";
        public string QuickNote { get; set; } = "";

        public List<LichSuMuaItem> LichSuMua { get; set; }
            = new List<LichSuMuaItem>();
    }
}
