
#nullable enable

using System;

namespace QuanLiCuaHangHoa.GUI.TaoDon
{
    public class SanPhamHoaItem
    {
        public string MaSP { get; set; } = "";
        public string TenHoa { get; set; } = "";
        public string LoaiHoa { get; set; } = "";

        public decimal DonGia { get; set; }

        // Giá nhập tại thời điểm lấy sản phẩm.
        // Dùng làm giá vốn khi tạo đơn.
        public decimal GiaVon { get; set; }

        public int TonKho { get; set; }
        public string HinhAnh { get; set; } = "";
    }

    public class ChiTietDonTam
    {
        public SanPhamHoaItem SanPham { get; set; } = new();

        public int SoLuong { get; set; }

        public decimal ThanhTien => SanPham.DonGia * SoLuong;

        // Chụp giá vốn tại thời điểm tạo đơn.
        public decimal GiaVonTaiThoiDiemBan => SanPham.GiaVon;
    }

    public class DonHangHienThiItem
    {
        public string MaDon { get; set; } = "";

        // Thông tin khách hàng
        public string MaKH { get; set; } = "";
        public string KhachHang { get; set; } = "";
        public string SoDienThoai { get; set; } = "";

        // Thông tin đơn hàng
        public DateTime NgayDat { get; set; } = DateTime.Now;
        public string SanPhamDaMua { get; set; } = "";
        public string DiaChi { get; set; } = "";
        public string TrangThai { get; set; } = "Chờ xử lý";
        public decimal TongTien { get; set; }
    }
}
