using QuanLiCuaHangHoa.DAL;

namespace QuanLiCuaHangHoa.BLL
{
    public class SanPhamBLL
    {
        public List<DanhMucDTO> LayTatCaDanhMuc() => KhoDuLieuTam.DanhMucs.ToList();

        public string ThemDanhMuc(string tenDM)
        {
            tenDM = tenDM.Trim();
            if (string.IsNullOrEmpty(tenDM)) return "Tên danh mục không được để trống!";
            if (KhoDuLieuTam.DanhMucs.Any(x => x.TenDM.Equals(tenDM, StringComparison.OrdinalIgnoreCase)))
                return "Tên danh mục này đã tồn tại!";

            int nextId = KhoDuLieuTam.DanhMucs.Count > 0 ? KhoDuLieuTam.DanhMucs.Max(x => x.MaDM) + 1 : 1;
            KhoDuLieuTam.DanhMucs.Add(new DanhMucDTO { MaDM = nextId, TenDM = tenDM });
            return string.Empty;
        }

        public string SuaDanhMuc(int maDM, string tenDM)
        {
            tenDM = tenDM.Trim();
            if (string.IsNullOrEmpty(tenDM)) return "Tên danh mục không được để trống!";
            if (KhoDuLieuTam.DanhMucs.Any(x => x.MaDM != maDM && x.TenDM.Equals(tenDM, StringComparison.OrdinalIgnoreCase)))
                return "Tên danh mục này đã tồn tại!";

            var dm = KhoDuLieuTam.DanhMucs.FirstOrDefault(x => x.MaDM == maDM);
            if (dm == null) return "Không tìm thấy danh mục!";

            dm.TenDM = tenDM;
            foreach (var sp in KhoDuLieuTam.SanPhams.Where(s => s.MaDM == maDM))
                sp.TenDM = tenDM;

            return string.Empty;
        }

        public string XoaDanhMuc(int maDM)
        {
            if (KhoDuLieuTam.SanPhams.Any(s => s.MaDM == maDM))
                return "Danh mục này đang có sản phẩm, không thể xóa!";

            var dm = KhoDuLieuTam.DanhMucs.FirstOrDefault(x => x.MaDM == maDM);
            if (dm != null) KhoDuLieuTam.DanhMucs.Remove(dm);
            return string.Empty;
        }

        // TV3.2: Tìm kiếm và lọc hoa
        public List<SanPhamDTO> TimKiemVaLoc(string tuKhoa, int maDM, string trangThaiTon)
        {
            var query = KhoDuLieuTam.SanPhams.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                string kw = tuKhoa.Trim().ToLower();
                query = query.Where(sp =>
                    sp.TenSP.ToLower().Contains(kw) ||
                    $"sp{sp.MaSP:D2}".Contains(kw) ||
                    sp.MaSP.ToString() == kw);
            }

            if (maDM > 0)
                query = query.Where(sp => sp.MaDM == maDM);

            if (trangThaiTon == "Còn hàng")
                query = query.Where(sp => sp.SoLuongTon > sp.TonToiThieu);
            else if (trangThaiTon == "Sắp hết hàng")
                query = query.Where(sp => sp.SoLuongTon > 0 && sp.SoLuongTon <= sp.TonToiThieu);
            else if (trangThaiTon == "Hết hàng")
                query = query.Where(sp => sp.SoLuongTon == 0);

            return query.OrderBy(sp => sp.MaSP).ToList();
        }

        // TV3.3: Thêm hoặc cập nhật sản phẩm
        public string LuuSanPham(SanPhamDTO sp, bool laThemMoi)
        {
            if (string.IsNullOrWhiteSpace(sp.TenSP)) return "Vui lòng nhập tên hoa / sản phẩm!";
            if (sp.MaDM <= 0) return "Vui lòng chọn danh mục!";
            if (sp.GiaNhap < 0) return "Giá nhập phải lớn hơn hoặc bằng 0!";
            if (sp.GiaBan <= 0) return "Giá bán phải lớn hơn 0!";

            var dm = KhoDuLieuTam.DanhMucs.FirstOrDefault(x => x.MaDM == sp.MaDM);
            sp.TenDM = dm?.TenDM ?? "";

            if (laThemMoi)
            {
                sp.MaSP = KhoDuLieuTam.SanPhams.Count > 0 ? KhoDuLieuTam.SanPhams.Max(x => x.MaSP) + 1 : 1;
                sp.SoLuongTon = 0; // Mặc định 0, sẽ tăng khi lập phiếu nhập kho
                KhoDuLieuTam.SanPhams.Add(sp);
            }
            else
            {
                var cu = KhoDuLieuTam.SanPhams.FirstOrDefault(x => x.MaSP == sp.MaSP);
                if (cu == null) return "Không tìm thấy sản phẩm cần sửa!";

                cu.TenSP = sp.TenSP.Trim();
                cu.MaDM = sp.MaDM;
                cu.TenDM = sp.TenDM;
                cu.GiaNhap = sp.GiaNhap;
                cu.GiaBan = sp.GiaBan;
                cu.TonToiThieu = sp.TonToiThieu;
                cu.HinhAnh = sp.HinhAnh;
            }
            return string.Empty;
        }

        // TV3.3: Xóa an toàn
        public string XoaSanPham(int maSP)
        {
            if (KhoDuLieuTam.ChiTietPhieuKhos.Any(ct => ct.MaSP == maSP))
                return "Sản phẩm này đã phát sinh phiếu nhập/xuất kho, không thể xóa!";

            var sp = KhoDuLieuTam.SanPhams.FirstOrDefault(x => x.MaSP == maSP);
            if (sp != null) KhoDuLieuTam.SanPhams.Remove(sp);
            return string.Empty;
        }
    }
}