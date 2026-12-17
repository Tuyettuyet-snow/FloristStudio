namespace QuanLiCuaHangHoa.GUI.TaoDon
{
    public class SanPhamHoaItem
    {
        public string MaSP { get; set; } = "";
        public string TenHoa { get; set; } = "";
        public string LoaiHoa { get; set; } = "";
        public decimal DonGia { get; set; }
        public int TonKho { get; set; }
    }

    public class ChiTietDonTam
    {
        public SanPhamHoaItem SanPham { get; set; } = new SanPhamHoaItem();
        public int SoLuong { get; set; }
        public decimal ThanhTien => SanPham.DonGia * SoLuong;
    }

    public class DonHangHienThiItem
    {
        public string MaDon { get; set; } = "";
        public string KhachHang { get; set; } = "";
        public string DiaChi { get; set; } = "";
        public string TrangThai { get; set; } = "Chờ xử lý";
        public decimal TongTien { get; set; }
    }
}