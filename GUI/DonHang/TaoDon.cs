
#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using FloristStudio.SharedUI.Design;
using QuanLiCuaHangHoa.BLL;

namespace QuanLiCuaHangHoa.GUI.TaoDon
{
    public partial class UcTaoDon : BasePage
    {
        // =====================================================
        // 1. KHAI BÁO
        // =====================================================

        private readonly DonHangBLL _bll = new();
        private readonly SanPhamBLL _sanPhamBLL = new();

        private readonly List<ChiTietDonTam> _gioHang = new();

        private List<SanPhamHoaItem> _danhSachSanPham = new();

        private string _locLoai = "Tất cả";
        private string _locTrangThai = "Tất cả";

        private bool _giaoHang;
        private bool _dangNapDanhMuc;

        // =====================================================
        // 2. KHỞI TẠO
        // =====================================================

        public UcTaoDon()
        {
            InitializeComponent();

            Dock = DockStyle.Fill;

            TaoGiaoDien();

            Load += UcTaoDon_Load;
            SizeChanged += UcTaoDon_SizeChanged;
        }

        private void UcTaoDon_Load(object? sender, EventArgs e)
        {
            NapDanhMuc();

            TaiDanhSachSanPham();
            TaiDanhSachDonHang();

            CapNhatGioHang();
            ChonHinhThuc(false);
            CapNhatTongTien();
        }

        private void UcTaoDon_SizeChanged(object? sender, EventArgs e)
        {
            CapNhatKichThuocTheSanPham();
            CapNhatKichThuocDongGioHang();
        }

        // =====================================================
        // 3. NẠP DANH MỤC
        // =====================================================

        private void NapDanhMuc()
        {
            _dangNapDanhMuc = true;

            try
            {
                _cboDanhMuc.BeginUpdate();
                _cboDanhMuc.Items.Clear();

                _cboDanhMuc.Items.Add("Tất cả");

                var danhMuc = _sanPhamBLL.LayTatCaDanhMuc();

                if (danhMuc != null)
                {
                    foreach (var item in danhMuc)
                    {
                        string ten = item.TenDM?.Trim() ?? "";

                        if (string.IsNullOrWhiteSpace(ten))
                            continue;

                        if (ten.Equals(
                            "Tất cả",
                            StringComparison.OrdinalIgnoreCase))
                            continue;

                        if (!_cboDanhMuc.Items.Contains(ten))
                            _cboDanhMuc.Items.Add(ten);
                    }
                }

                _cboDanhMuc.SelectedIndex = 0;
                _locLoai = "Tất cả";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải danh mục sản phẩm.\n" + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                _cboDanhMuc.Items.Clear();
                _cboDanhMuc.Items.Add("Tất cả");
                _cboDanhMuc.SelectedIndex = 0;
                _locLoai = "Tất cả";
            }
            finally
            {
                _cboDanhMuc.EndUpdate();
                _dangNapDanhMuc = false;
            }
        }

        // =====================================================
        // 4. TẢI VÀ TÌM KIẾM SẢN PHẨM
        // =====================================================

        private void TaiDanhSachSanPham()
        {
            if (_flowSanPham == null || _flowSanPham.IsDisposed)
                return;

            _flowSanPham.SuspendLayout();
            _flowSanPham.Controls.Clear();

            try
            {
                _danhSachSanPham = _bll.TimKiemSanPham(
                    _locLoai,
                    _txtTimSanPham.Text.Trim());

                if (_danhSachSanPham == null ||
                    _danhSachSanPham.Count == 0)
                {
                    _flowSanPham.Controls.Add(
                        TaoThongBao("Không tìm thấy sản phẩm phù hợp."));
                }
                else
                {
                    foreach (SanPhamHoaItem sp in _danhSachSanPham)
                    {
                        _flowSanPham.Controls.Add(TaoTheSanPham(sp));
                    }
                }
            }
            catch (Exception ex)
            {
                _flowSanPham.Controls.Add(
                    TaoThongBao(
                        "Không thể tải sản phẩm.\n" + ex.Message));
            }
            finally
            {
                _flowSanPham.ResumeLayout(true);
                CapNhatKichThuocTheSanPham();
            }
        }

        private void TimKiemSanPham_Changed(object? sender, EventArgs e)
        {
            TaiDanhSachSanPham();
        }

        // =====================================================
        // 5. THÊM SẢN PHẨM VÀO GIỎ
        // =====================================================

        private void ThemVaoGio(SanPhamHoaItem sp)
        {
            if (sp.TonKho <= 0)
            {
                MessageBox.Show(
                    "Sản phẩm đã hết hàng.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            ChiTietDonTam? item = _gioHang.FirstOrDefault(
                x => x.SanPham.MaSP == sp.MaSP);

            if (item != null)
            {
                if (item.SoLuong >= sp.TonKho)
                {
                    MessageBox.Show(
                        "Số lượng trong giỏ đã đạt giới hạn tồn kho.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                item.SoLuong++;
            }
            else
            {
                _gioHang.Add(new ChiTietDonTam
                {
                    SanPham = sp,
                    SoLuong = 1
                });
            }

            CapNhatGioHang();
            CapNhatTongTien();
        }

        // =====================================================
        // 6. CẬP NHẬT GIỎ HÀNG
        // =====================================================

        private void CapNhatGioHang()
        {
            if (_flowGioHang == null || _flowGioHang.IsDisposed)
                return;

            _flowGioHang.SuspendLayout();
            _flowGioHang.Controls.Clear();

            if (_gioHang.Count == 0)
            {
                _flowGioHang.Controls.Add(
                    TaoThongBao(
                        "Chưa có sản phẩm trong giỏ hàng.\n" +
                        "Nhấn nút + để thêm sản phẩm."));
            }
            else
            {
                foreach (ChiTietDonTam item in _gioHang)
                {
                    _flowGioHang.Controls.Add(TaoDongGioHang(item));
                }
            }

            int tongSoLuong = _gioHang.Sum(x => x.SoLuong);
            _lblSoLuongGio.Text = tongSoLuong + " sản phẩm";

            _flowGioHang.ResumeLayout(true);
            CapNhatKichThuocDongGioHang();
        }

        private void GiamSoLuong(ChiTietDonTam item)
        {
            if (item.SoLuong > 1)
                item.SoLuong--;
            else
                _gioHang.Remove(item);

            CapNhatGioHang();
            CapNhatTongTien();
        }

        private void TangSoLuong(ChiTietDonTam item)
        {
            if (item.SoLuong >= item.SanPham.TonKho)
            {
                MessageBox.Show(
                    "Số lượng vượt quá tồn kho.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            item.SoLuong++;

            CapNhatGioHang();
            CapNhatTongTien();
        }

        // =====================================================
        // 7. HÌNH THỨC NHẬN HÀNG
        // =====================================================


        private void ChonHinhThuc(bool giaoHang)
        {
            _giaoHang = giaoHang;

            _btnTaiQuay.BackColor = giaoHang
                ? System.Drawing.Color.White
                : System.Drawing.Color.FromArgb(205, 145, 48);

            _btnTaiQuay.ForeColor = giaoHang
                ? System.Drawing.Color.FromArgb(55, 48, 39)
                : System.Drawing.Color.White;

            _btnGiaoHang.BackColor = giaoHang
                ? System.Drawing.Color.FromArgb(205, 145, 48)
                : System.Drawing.Color.White;

            _btnGiaoHang.ForeColor = giaoHang
                ? System.Drawing.Color.White
                : System.Drawing.Color.FromArgb(55, 48, 39);

            // Luôn cho phép nhập 3 trường giao vận.
            _txtDiaChi.Enabled = true;
            _txtThoiGianGiao.Enabled = true;
            _txtPhiShip.Enabled = true;

            _txtDiaChi.ReadOnly = false;
            _txtThoiGianGiao.ReadOnly = false;
            _txtPhiShip.ReadOnly = false;

            _txtDiaChi.BackColor = System.Drawing.Color.White;
            _txtThoiGianGiao.BackColor = System.Drawing.Color.White;
            _txtPhiShip.BackColor = System.Drawing.Color.White;

            _txtDiaChi.TabStop = true;
            _txtThoiGianGiao.TabStop = true;
            _txtPhiShip.TabStop = true;

            CapNhatTongTien();
        }


        private void BtnTaiQuay_Click(object? sender, EventArgs e)
        {
            ChonHinhThuc(false);
        }

        private void BtnGiaoHang_Click(object? sender, EventArgs e)
        {
            ChonHinhThuc(true);

            // Đưa con trỏ vào ô thời gian giao sau khi bật giao hàng.
            _txtThoiGianGiao.Focus();
        }

        // =====================================================
        // 8. TÍNH TỔNG TIỀN
        // =====================================================

        private void CapNhatTongTien()
        {
            if (_lblTongTien == null)
                return;

            try
            {
                decimal tongTien = _bll.TinhTongThanhToan(
                    _gioHang,
                    _giaoHang,
                    _txtPhiShip?.Text ?? "0");

                _lblTongTien.Text = tongTien.ToString("N0") + "đ";
            }
            catch
            {
                decimal tongHang = _gioHang.Sum(x => x.ThanhTien);
                _lblTongTien.Text = tongHang.ToString("N0") + "đ";
            }
        }

        // =====================================================
        // 9. TẠO ĐƠN HÀNG
        // =====================================================

        private void BtnTaoDon_Click(object? sender, EventArgs e)
        {
            TaoDonHang();
        }

        private void TaoDonHang()
        {
            if (_gioHang.Count == 0)
            {
                MessageBox.Show(
                    "Vui lòng thêm sản phẩm vào giỏ hàng.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string tenNguoiNhan = _txtTenNguoiNhan.Text.Trim();
            string sdt = _txtSDT.Text.Trim();
            string diaChi = _txtDiaChi.Text.Trim();
            string phiShip = _txtPhiShip.Text.Trim();

            if (string.IsNullOrWhiteSpace(tenNguoiNhan))
            {
                MessageBox.Show("Vui lòng nhập tên người nhận.");
                _txtTenNguoiNhan.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(sdt))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại.");
                _txtSDT.Focus();
                return;
            }

            if (_giaoHang &&
                string.IsNullOrWhiteSpace(diaChi))
            {
                MessageBox.Show("Vui lòng nhập địa chỉ giao hàng.");
                _txtDiaChi.Focus();
                return;
            }

            if (_giaoHang &&
                string.IsNullOrWhiteSpace(_txtThoiGianGiao.Text.Trim()))
            {
                MessageBox.Show("Vui lòng nhập thời gian giao hàng.");
                _txtThoiGianGiao.Focus();
                return;
            }

            if (_giaoHang &&
                (!decimal.TryParse(phiShip, out decimal phi) || phi < 0))
            {
                MessageBox.Show("Phí vận chuyển không hợp lệ.");
                _txtPhiShip.Focus();
                return;
            }

            try
            {
                var ketQua = _bll.TaoDonHang(
                    _gioHang,
                    tenNguoiNhan,
                    sdt,
                    _giaoHang,
                    diaChi,
                    phiShip);

                MessageBox.Show(
                    ketQua.message,
                    ketQua.ok ? "Thành công" : "Thông báo",
                    MessageBoxButtons.OK,
                    ketQua.ok
                        ? MessageBoxIcon.Information
                        : MessageBoxIcon.Warning);

                if (!ketQua.ok)
                    return;

                _gioHang.Clear();

                _txtTenNguoiNhan.Clear();
                _txtSDT.Clear();
                _txtDiaChi.Clear();
                _txtThoiGianGiao.Clear();
                _txtPhiShip.Text = "0";
                _txtLoiChuc.Clear();

                ChonHinhThuc(false);

                CapNhatGioHang();
                CapNhatTongTien();
                TaiDanhSachSanPham();
                TaiDanhSachDonHang();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tạo đơn hàng.\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================================
        // 10. LƯU GIAO VẬN
        // =====================================================

        private void BtnLuuGiaoVan_Click(object? sender, EventArgs e)
        {
            if (!_giaoHang)
            {
                MessageBox.Show(
                    "Vui lòng chọn hình thức giao hàng trước.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrWhiteSpace(_txtDiaChi.Text))
            {
                MessageBox.Show("Vui lòng nhập địa chỉ giao hàng.");
                _txtDiaChi.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(_txtThoiGianGiao.Text))
            {
                MessageBox.Show("Vui lòng nhập thời gian giao hàng.");
                _txtThoiGianGiao.Focus();
                return;
            }

            if (!decimal.TryParse(_txtPhiShip.Text.Trim(), out decimal phi) ||
                phi < 0)
            {
                MessageBox.Show("Phí vận chuyển không hợp lệ.");
                _txtPhiShip.Focus();
                return;
            }

            MessageBox.Show(
                "Thông tin giao vận đã được nhập.\n" +
                "Thông tin sẽ được sử dụng khi tạo đơn hàng.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // =====================================================
        // 11. LỌC VÀ TẢI DANH SÁCH ĐƠN
        // =====================================================

        private void TaiDanhSachDonHang()
        {
            if (_flowLocDon == null || _flowLocDon.IsDisposed)
                return;

            _flowLocDon.SuspendLayout();
            _flowLocDon.Controls.Clear();

            string[] cacLoc =
            {
                "Tất cả",
                "Chờ xử lý",
                "Đang giao",
                "Hoàn thành"
            };

            foreach (string loc in cacLoc)
                _flowLocDon.Controls.Add(TaoNutLocDon(loc));

            CapNhatMauNutLoc();

            try
            {
                var danhSach = _bll.LocDonHang(_locTrangThai);

                _dgvDonHang.DataSource = null;
                _dgvDonHang.DataSource = danhSach;
            }
            catch (Exception ex)
            {
                _dgvDonHang.DataSource = null;

                MessageBox.Show(
                    "Không thể tải danh sách đơn hàng.\n" + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            finally
            {
                _flowLocDon.ResumeLayout(true);
            }
        }

        // =====================================================
        // 12. CẬP NHẬT TRẠNG THÁI ĐƠN
        // =====================================================

        private void CapNhatTrangThaiDon(
            string maDon,
            string trangThai)
        {
            try
            {
                _bll.ChuyenTrangThaiTiepTheo(maDon, trangThai);
                TaiDanhSachDonHang();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể cập nhật trạng thái đơn hàng.\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void DgvDonHang_CellContentClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 ||
                e.ColumnIndex < 0 ||
                _dgvDonHang.Columns[e.ColumnIndex].Name != "HanhDong")
                return;

            DataGridViewRow row = _dgvDonHang.Rows[e.RowIndex];

            string maDon =
                row.Cells["MaDon"].Value?.ToString() ?? "";

            string trangThai =
                row.Cells["TrangThai"].Value?.ToString() ?? "";

            if (string.IsNullOrWhiteSpace(maDon))
                return;

            if (trangThai.Equals(
                "Hoàn thành",
                StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Đơn hàng đã hoàn thành.");
                return;
            }

            DialogResult xacNhan = MessageBox.Show(
                "Bạn có muốn cập nhật trạng thái đơn hàng " +
                maDon + "?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes)
                return;

            CapNhatTrangThaiDon(maDon, trangThai);
        }
    }
}
