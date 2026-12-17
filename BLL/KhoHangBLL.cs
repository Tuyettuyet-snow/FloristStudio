using QuanLiCuaHangHoa.DAL;

namespace QuanLiCuaHangHoa.BLL
{
    public class KhoHangBLL
    {
        // TV3.6: Lấy danh sách cảnh báo đỏ (SoLuongTon <= TonToiThieu)
        public List<SanPhamDTO> LayDanhSachCanhBao()
        {
            return KhoDuLieuTam.SanPhams
                .Where(sp => sp.SoLuongTon <= sp.TonToiThieu)
                .OrderBy(sp => sp.SoLuongTon)
                .ToList();
        }

        public List<PhieuKhoDTO> LayDanhSachPhieuKho(string loai, DateTime tuNgay, DateTime denNgay)
        {
            var query = KhoDuLieuTam.PhieuKhos
                .Where(p => p.NgayLap.Date >= tuNgay.Date && p.NgayLap.Date <= denNgay.Date);

            if (loai == "Nhập" || loai == "Xuất")
                query = query.Where(p => p.Loai == loai);

            return query.OrderByDescending(p => p.MaPhieu).ToList();
        }

        public List<ChiTietPhieuKhoDTO> LayChiTietPhieu(int maPhieu)
        {
            return KhoDuLieuTam.ChiTietPhieuKhos
                .Where(ct => ct.MaPhieu == maPhieu)
                .ToList();
        }

        // TV3.5: Lập phiếu nhập/xuất kho và tự động cập nhật SoLuongTon
        public string LapPhieuKho(string loaiPhieu, DateTime ngayLap, string ghiChu, List<ChiTietPhieuKhoDTO> dsChiTiet)
        {
            if (dsChiTiet == null || dsChiTiet.Count == 0)
                return "Vui lòng thêm ít nhất 1 sản phẩm vào phiếu!";

            // Kiểm tra tồn kho trước khi xuất
            if (loaiPhieu == "Xuất")
            {
                foreach (var item in dsChiTiet)
                {
                    var sp = KhoDuLieuTam.SanPhams.FirstOrDefault(x => x.MaSP == item.MaSP);
                    if (sp == null) return $"Không tìm thấy sản phẩm mã {item.MaSP}!";
                    if (item.SoLuong > sp.SoLuongTon)
                        return $"Sản phẩm '{sp.TenSP}' chỉ còn {sp.SoLuongTon}, không đủ để xuất {item.SoLuong}!";
                }
            }

            int maPhieuMoi = KhoDuLieuTam.PhieuKhos.Count > 0 ? KhoDuLieuTam.PhieuKhos.Max(x => x.MaPhieu) + 1 : 1;
            KhoDuLieuTam.PhieuKhos.Add(new PhieuKhoDTO
            {
                MaPhieu = maPhieuMoi,
                Loai = loaiPhieu,
                NgayLap = ngayLap,
                GhiChu = ghiChu.Trim()
            });

            foreach (var item in dsChiTiet)
            {
                var sp = KhoDuLieuTam.SanPhams.First(x => x.MaSP == item.MaSP);
                KhoDuLieuTam.ChiTietPhieuKhos.Add(new ChiTietPhieuKhoDTO
                {
                    MaPhieu = maPhieuMoi,
                    MaSP = sp.MaSP,
                    TenSP = sp.TenSP,
                    SoLuong = item.SoLuong
                });

                // Cập nhật số lượng tồn sang bảng SanPham
                if (loaiPhieu == "Nhập") sp.SoLuongTon += item.SoLuong;
                else sp.SoLuongTon -= item.SoLuong;
            }

            return string.Empty;
        }
    }
}