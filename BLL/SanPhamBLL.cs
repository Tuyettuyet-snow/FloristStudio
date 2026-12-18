
using System;
using System.Collections.Generic;
using System.Linq;
using QuanLiCuaHangHoa.DAL;

namespace QuanLiCuaHangHoa.BLL
{
    public class SanPhamBLL
    {
        // ================= DANH MỤC =================

        public List<DanhMucDTO> LayTatCaDanhMuc()
        {
            return KhoDuLieuTam.DanhMucs
                .OrderBy(x => x.MaDM)
                .ToList();
        }

        public string ThemDanhMuc(string tenDM)
        {
            tenDM = (tenDM ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(tenDM))
                return "Tên danh mục không được để trống!";

            if (KhoDuLieuTam.DanhMucs.Any(x =>
                x.TenDM.Equals(tenDM, StringComparison.OrdinalIgnoreCase)))
                return "Tên danh mục này đã tồn tại!";

            int nextId = KhoDuLieuTam.DanhMucs.Count == 0
                ? 1
                : KhoDuLieuTam.DanhMucs.Max(x => x.MaDM) + 1;

            KhoDuLieuTam.DanhMucs.Add(new DanhMucDTO
            {
                MaDM = nextId,
                TenDM = tenDM
            });

            return string.Empty;
        }

        public string SuaDanhMuc(int maDM, string tenDM)
        {
            tenDM = (tenDM ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(tenDM))
                return "Tên danh mục không được để trống!";

            var danhMuc = KhoDuLieuTam.DanhMucs
                .FirstOrDefault(x => x.MaDM == maDM);

            if (danhMuc == null)
                return "Không tìm thấy danh mục!";

            if (KhoDuLieuTam.DanhMucs.Any(x =>
                x.MaDM != maDM &&
                x.TenDM.Equals(tenDM, StringComparison.OrdinalIgnoreCase)))
                return "Tên danh mục này đã tồn tại!";

            danhMuc.TenDM = tenDM;

            foreach (var sp in KhoDuLieuTam.SanPhams.Where(x => x.MaDM == maDM))
                sp.TenDM = tenDM;

            return string.Empty;
        }

        public string XoaDanhMuc(int maDM)
        {
            if (KhoDuLieuTam.SanPhams.Any(x => x.MaDM == maDM))
                return "Danh mục đang có sản phẩm, không thể xóa!";

            var danhMuc = KhoDuLieuTam.DanhMucs
                .FirstOrDefault(x => x.MaDM == maDM);

            if (danhMuc == null)
                return "Không tìm thấy danh mục!";

            KhoDuLieuTam.DanhMucs.Remove(danhMuc);
            return string.Empty;
        }

        // ================= TÌM KIẾM / LỌC =================

        public List<SanPhamDTO> TimKiemVaLoc(
            string tuKhoa,
            int maDM,
            string trangThaiTon)
        {
            IEnumerable<SanPhamDTO> query = KhoDuLieuTam.SanPhams;

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                string key = tuKhoa.Trim();

                query = query.Where(sp =>
                    sp.TenSP.Contains(key, StringComparison.OrdinalIgnoreCase) ||
                    $"SP{sp.MaSP:D2}".Contains(key, StringComparison.OrdinalIgnoreCase) ||
                    sp.MaSP.ToString() == key);
            }

            if (maDM > 0)
                query = query.Where(sp => sp.MaDM == maDM);

            if (trangThaiTon == "Còn hàng")
                query = query.Where(sp => sp.SoLuongTon > sp.TonToiThieu);
            else if (trangThaiTon == "Sắp hết hàng")
                query = query.Where(sp =>
                    sp.SoLuongTon > 0 && sp.SoLuongTon <= sp.TonToiThieu);
            else if (trangThaiTon == "Hết hàng")
                query = query.Where(sp => sp.SoLuongTon == 0);

            return query.OrderBy(sp => sp.MaSP).ToList();
        }

        // ================= THÊM / SỬA SẢN PHẨM =================

        public string LuuSanPham(SanPhamDTO sp, bool laThemMoi)
        {
            if (sp == null)
                return "Thông tin sản phẩm không hợp lệ!";

            sp.TenSP = (sp.TenSP ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(sp.TenSP))
                return "Vui lòng nhập tên hoa / sản phẩm!";

            if (sp.MaDM <= 0)
                return "Vui lòng chọn danh mục!";

            if (sp.GiaNhap < 0)
                return "Giá nhập không được âm!";

            if (sp.GiaBan <= 0)
                return "Giá bán phải lớn hơn 0!";

            if (sp.TonToiThieu < 0)
                return "Tồn tối thiểu không được âm!";

            var danhMuc = KhoDuLieuTam.DanhMucs
                .FirstOrDefault(x => x.MaDM == sp.MaDM);

            if (danhMuc == null)
                return "Danh mục được chọn không tồn tại!";

            if (laThemMoi)
            {
                int nextId = KhoDuLieuTam.SanPhams.Count == 0
                    ? 1
                    : KhoDuLieuTam.SanPhams.Max(x => x.MaSP) + 1;

                if (KhoDuLieuTam.SanPhams.Any(x =>
                    x.TenSP.Equals(sp.TenSP, StringComparison.OrdinalIgnoreCase)))
                    return "Tên sản phẩm đã tồn tại!";

                KhoDuLieuTam.SanPhams.Add(new SanPhamDTO
                {
                    MaSP = nextId,
                    TenSP = sp.TenSP,
                    MaDM = sp.MaDM,
                    TenDM = danhMuc.TenDM,
                    GiaNhap = sp.GiaNhap,
                    GiaBan = sp.GiaBan,
                    SoLuongTon = 0,
                    TonToiThieu = sp.TonToiThieu,
                    HinhAnh = sp.HinhAnh ?? string.Empty
                });

                return string.Empty;
            }

            var sanPhamCu = KhoDuLieuTam.SanPhams
                .FirstOrDefault(x => x.MaSP == sp.MaSP);

            if (sanPhamCu == null)
                return "Không tìm thấy sản phẩm cần sửa!";

            if (KhoDuLieuTam.SanPhams.Any(x =>
                x.MaSP != sp.MaSP &&
                x.TenSP.Equals(sp.TenSP, StringComparison.OrdinalIgnoreCase)))
                return "Tên sản phẩm đã tồn tại!";

            sanPhamCu.TenSP = sp.TenSP;
            sanPhamCu.MaDM = sp.MaDM;
            sanPhamCu.TenDM = danhMuc.TenDM;
            sanPhamCu.GiaNhap = sp.GiaNhap;
            sanPhamCu.GiaBan = sp.GiaBan;
            sanPhamCu.TonToiThieu = sp.TonToiThieu;
            sanPhamCu.HinhAnh = sp.HinhAnh ?? string.Empty;

            // Không ghi đè SoLuongTon khi sửa thông tin sản phẩm.
            // Tồn kho được thay đổi qua chức năng nhập / xuất kho và bán hàng.

            return string.Empty;
        }

        // ================= XÓA SẢN PHẨM =================

        public string XoaSanPham(int maSP)
        {
            if (KhoDuLieuTam.ChiTietPhieuKhos.Any(x => x.MaSP == maSP))
                return "Sản phẩm đã phát sinh phiếu kho, không thể xóa!";

            var sanPham = KhoDuLieuTam.SanPhams
                .FirstOrDefault(x => x.MaSP == maSP);

            if (sanPham == null)
                return "Không tìm thấy sản phẩm!";

            KhoDuLieuTam.SanPhams.Remove(sanPham);
            return string.Empty;
        }
    }
}
