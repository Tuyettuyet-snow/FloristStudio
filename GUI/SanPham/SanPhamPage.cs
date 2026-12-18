
#nullable enable

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

using FloristStudio.SharedUI.Design;
using QuanLiCuaHangHoa.BLL;
using QuanLiCuaHangHoa.DAL;

namespace QuanLiCuaHangHoa.GUI.SanPham
{
    public partial class SanPhamPage : BasePage
    {
        private readonly SanPhamBLL _bll = new();

        private bool _laThemMoi = true;
        private bool _dangNapDanhMuc;
        private string _tenFileAnhHienTai = string.Empty;

        private const int ChieuRongTheToiThieu = 215;
        private const int LeThe = 8;

        private static readonly string ThuMucAnh =
            Path.Combine(AppContext.BaseDirectory,
                "Resources", "Images");

        private static readonly string ThuMucAnhSanPham =
            Path.Combine(ThuMucAnh, "SanPham");

        public SanPhamPage()
        {
            InitializeComponent();

            DoubleBuffered = true;

            flpSanPham.WrapContents = true;
            flpSanPham.AutoScroll = true;
            flpSanPham.FlowDirection = FlowDirection.LeftToRight;

            GanSuKien();
            TaoThuMucAnh();
            NapDanhMucComboBox();
            DatTrangThaiThemMoi();
            LoadDanhSachSanPham();
        }

        // =====================================================
        // SỰ KIỆN
        // =====================================================

        private void GanSuKien()
        {
            txtTimKiem.TextChanged += (s, e) =>
                LoadDanhSachSanPham();

            cboDanhMuc.SelectedIndexChanged += (s, e) =>
            {
                if (!_dangNapDanhMuc)
                    LoadDanhSachSanPham();
            };

            cboTrangThaiTon.SelectedIndexChanged += (s, e) =>
                LoadDanhSachSanPham();

            btnLamMoi.Click += (s, e) =>
            {
                txtTimKiem.Clear();

                if (cboDanhMuc.Items.Count > 0)
                    cboDanhMuc.SelectedIndex = 0;

                if (cboTrangThaiTon.Items.Count > 0)
                    cboTrangThaiTon.SelectedIndex = 0;

                LoadDanhSachSanPham();
            };

            btnThemMoi.Click += (s, e) =>
                DatTrangThaiThemMoi();

            btnQuanLyDanhMuc.Click += BtnQuanLyDanhMuc_Click;

            btnHuy.Click += (s, e) =>
                DatTrangThaiThemMoi();

            btnChonAnh.Click += (s, e) =>
                ChonVaCopyAnh();

            btnXoaAnh.Click += (s, e) =>
                XoaAnhPreview();

            btnLuu.Click += (s, e) =>
                LuuThongTinSanPham();

            flpSanPham.Resize += (s, e) =>
                CapNhatKichThuocTheSanPham();
        }

        // =====================================================
        // QUẢN LÝ DANH MỤC
        // =====================================================

        private void BtnQuanLyDanhMuc_Click(
            object? sender, EventArgs e)
        {
            try
            {
                using frmDanhMuc frm = new frmDanhMuc();

                frm.StartPosition = FormStartPosition.CenterParent;
                frm.ShowDialog(FindForm());

                NapDanhMucComboBox();
                LoadDanhSachSanPham();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể mở màn hình quản lý danh mục.\n"
                    + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =====================================================
        // THƯ MỤC ẢNH
        // =====================================================

        private void TaoThuMucAnh()
        {
            try
            {
                Directory.CreateDirectory(ThuMucAnhSanPham);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tạo thư mục lưu ảnh.\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =====================================================
        // DANH MỤC
        // =====================================================

        private void NapDanhMucComboBox()
        {
            try
            {
                _dangNapDanhMuc = true;

                var danhSach = _bll.LayTatCaDanhMuc().ToList();

                var danhSachLoc = new List<DanhMucDTO>
                {
                    new DanhMucDTO
                    {
                        MaDM = 0,
                        TenDM = "Danh mục: Tất cả"
                    }
                };

                danhSachLoc.AddRange(danhSach);

                cboDanhMuc.DataSource = null;
                cboDanhMuc.DisplayMember = "TenDM";
                cboDanhMuc.ValueMember = "MaDM";
                cboDanhMuc.DataSource = danhSachLoc;

                cboDanhMucChiTiet.DataSource = null;
                cboDanhMucChiTiet.DisplayMember = "TenDM";
                cboDanhMucChiTiet.ValueMember = "MaDM";
                cboDanhMucChiTiet.DataSource = danhSach;

                if (cboDanhMuc.Items.Count > 0)
                    cboDanhMuc.SelectedIndex = 0;

                if (cboDanhMucChiTiet.Items.Count > 0)
                    cboDanhMucChiTiet.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải danh mục sản phẩm.\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                _dangNapDanhMuc = false;
            }
        }

        private int LayMaDanhMucDangChon()
        {
            if (cboDanhMucChiTiet.SelectedValue == null)
                return 0;

            return int.TryParse(
                cboDanhMucChiTiet.SelectedValue.ToString(),
                out int maDM
            ) ? maDM : 0;
        }

        // =====================================================
        // DANH SÁCH SẢN PHẨM
        // =====================================================

        private void LoadDanhSachSanPham()
        {
            if (IsDisposed || flpSanPham == null)
                return;

            flpSanPham.SuspendLayout();

            try
            {
                int maDM = 0;

                if (cboDanhMuc.SelectedValue != null)
                {
                    int.TryParse(
                        cboDanhMuc.SelectedValue.ToString(),
                        out maDM
                    );
                }

                string tuKhoa = txtTimKiem.Text.Trim();

                string trangThai =
                    cboTrangThaiTon.SelectedItem?.ToString()
                    ?? "Tồn kho: Tất cả";

                var danhSach = _bll.TimKiemVaLoc(
                    tuKhoa,
                    maDM,
                    trangThai
                );

                XoaToanBoTheSanPham();

                foreach (var sp in danhSach)
                {
                    flpSanPham.Controls.Add(TaoTheSanPham(sp));
                }

                CapNhatKichThuocTheSanPham();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải danh sách sản phẩm.\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                flpSanPham.ResumeLayout(true);
            }
        }

        private void XoaToanBoTheSanPham()
        {
            foreach (Control control in
                flpSanPham.Controls.Cast<Control>().ToArray())
            {
                flpSanPham.Controls.Remove(control);
                control.Dispose();
            }
        }

        // =====================================================
        // THẺ SẢN PHẨM
        // =====================================================

        private ucSanPhamCard TaoTheSanPham(SanPhamDTO sp)
        {
            ucSanPhamCard card = new ucSanPhamCard
            {
                Margin = new Padding(LeThe),
                Width = ChieuRongTheToiThieu
            };

            card.lblMaVaDanhMuc.Text =
                $"SP{sp.MaSP:D2} - {sp.TenDM}";

            card.lblTenSP.Text = sp.TenSP;
            card.lblGiaNhap.Text = $"Nhập: {sp.GiaNhap:N0} đ";
            card.lblGiaBan.Text = $"Bán: {sp.GiaBan:N0} đ";

            HienThiAnhLenPictureBox(card.picAnhHoa, sp.HinhAnh);

            if (sp.SoLuongTon <= 0)
            {
                card.lblTonKho.Text = "Hết: 0";
                card.lblTonKho.ForeColor =
                    Color.FromArgb(210, 65, 65);
            }
            else if (sp.SoLuongTon <= sp.TonToiThieu)
            {
                card.lblTonKho.Text =
                    $"Sắp hết: {sp.SoLuongTon}";

                card.lblTonKho.ForeColor =
                    Color.FromArgb(210, 145, 45);
            }
            else
            {
                card.lblTonKho.Text =
                    $"Còn: {sp.SoLuongTon}";

                card.lblTonKho.ForeColor =
                    Color.FromArgb(65, 145, 85);
            }

            card.btnSua.Click += (s, e) =>
                NapSanPhamLenFormChiTiet(sp);

            card.btnXoa.Click += (s, e) =>
                XoaSanPham(sp);

            return card;
        }

        // =====================================================
        // TỰ ĐỘNG CHIA CỘT SẢN PHẨM
        // =====================================================

        private void CapNhatKichThuocTheSanPham()
        {
            if (flpSanPham == null ||
                flpSanPham.ClientSize.Width <= 0)
                return;

            int availableWidth =
                flpSanPham.ClientSize.Width
                - flpSanPham.Padding.Horizontal
                - SystemInformation.VerticalScrollBarWidth;

            int widthPerColumn =
                ChieuRongTheToiThieu + LeThe * 2;

            int soCot = Math.Max(
                1,
                (availableWidth + LeThe * 2) / widthPerColumn
            );

            int chieuRongThe = Math.Max(
                ChieuRongTheToiThieu,
                (availableWidth / soCot) - LeThe * 2
            );

            foreach (Control control in flpSanPham.Controls)
            {
                if (control is ucSanPhamCard card)
                    card.Width = chieuRongThe;
            }
        }

        // =====================================================
        // XÓA SẢN PHẨM
        // =====================================================

        private void XoaSanPham(SanPhamDTO sp)
        {
            DialogResult xacNhan = MessageBox.Show(
                $"Bạn có chắc muốn xóa sản phẩm \"{sp.TenSP}\" không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (xacNhan != DialogResult.Yes)
                return;

            try
            {
                string? ketQua = _bll.XoaSanPham(sp.MaSP);

                if (!string.IsNullOrWhiteSpace(ketQua))
                {
                    MessageBox.Show(
                        ketQua,
                        "Không thể xóa",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                MessageBox.Show(
                    "Xóa sản phẩm thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                DatTrangThaiThemMoi();
                LoadDanhSachSanPham();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể xóa sản phẩm.\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =====================================================
        // HIỂN THỊ CHI TIẾT
        // =====================================================

        private void NapSanPhamLenFormChiTiet(SanPhamDTO sp)
        {
            _laThemMoi = false;

            lblChiTietTitle.Text = "Cập nhật sản phẩm";

            txtMaSP.Text = sp.MaSP.ToString();
            txtTenSP.Text = sp.TenSP;

            txtGiaNhap.Text =
                sp.GiaNhap.ToString(CultureInfo.CurrentCulture);

            txtGiaBan.Text =
                sp.GiaBan.ToString(CultureInfo.CurrentCulture);

            txtSoLuongTon.Text = sp.SoLuongTon.ToString();

            nudTonToiThieu.Value = Math.Max(
                nudTonToiThieu.Minimum,
                Math.Min(
                    nudTonToiThieu.Maximum,
                    (decimal)sp.TonToiThieu
                )
            );

            if (sp.MaDM > 0)
                cboDanhMucChiTiet.SelectedValue = sp.MaDM;

            _tenFileAnhHienTai = sp.HinhAnh ?? string.Empty;

            HienThiAnhLenPictureBox(
                picPreview,
                _tenFileAnhHienTai
            );
        }

        // =====================================================
        // THÊM MỚI / HỦY
        // =====================================================

        private void DatTrangThaiThemMoi()
        {
            _laThemMoi = true;

            lblChiTietTitle.Text = "Thêm sản phẩm mới";

            txtMaSP.Clear();
            txtTenSP.Clear();
            txtGiaNhap.Clear();
            txtGiaBan.Clear();

            txtSoLuongTon.Text = "0";

            if (cboDanhMucChiTiet.Items.Count > 0)
                cboDanhMucChiTiet.SelectedIndex = 0;

            nudTonToiThieu.Value = Math.Min(
                nudTonToiThieu.Maximum,
                Math.Max(nudTonToiThieu.Minimum, 5)
            );

            _tenFileAnhHienTai = string.Empty;
            GiaiPhongAnh(picPreview);

            if (txtTenSP.CanFocus)
                txtTenSP.Focus();
        }

        // =====================================================
        // CHỌN ẢNH
        // =====================================================

        private void ChonVaCopyAnh()
        {
            using OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Chọn ảnh sản phẩm",
                Filter =
                    "Ảnh (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp",
                Multiselect = false
            };

            if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                return;

            try
            {
                Directory.CreateDirectory(ThuMucAnhSanPham);

                string tenFileMoi =
                    DateTime.Now.ToString("yyyyMMddHHmmssfff")
                    + Path.GetExtension(dialog.FileName);

                string duongDanDich = Path.Combine(
                    ThuMucAnhSanPham,
                    tenFileMoi
                );

                File.Copy(dialog.FileName, duongDanDich, true);

                _tenFileAnhHienTai = Path.Combine(
                    "SanPham",
                    tenFileMoi
                );

                HienThiAnhLenPictureBox(
                    picPreview,
                    _tenFileAnhHienTai
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể chọn hoặc sao chép ảnh.\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void XoaAnhPreview()
        {
            _tenFileAnhHienTai = string.Empty;
            GiaiPhongAnh(picPreview);
        }

        // =====================================================
        // HIỂN THỊ ẢNH
        // =====================================================

        private void HienThiAnhLenPictureBox(
            PictureBox pictureBox,
            string? tenFile)
        {
            GiaiPhongAnh(pictureBox);

            if (string.IsNullOrWhiteSpace(tenFile))
                return;

            try
            {
                string duongDan = Path.Combine(
                    ThuMucAnh,
                    tenFile
                );

                if (!File.Exists(duongDan))
                    return;

                using FileStream stream = new FileStream(
                    duongDan,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.ReadWrite
                );

                using Image image = Image.FromStream(stream);

                pictureBox.Image = new Bitmap(image);
            }
            catch
            {
                pictureBox.Image = null;
            }
        }

        private void GiaiPhongAnh(PictureBox pictureBox)
        {
            if (pictureBox.Image == null)
                return;

            Image anhCu = pictureBox.Image;
            pictureBox.Image = null;
            anhCu.Dispose();
        }

        // =====================================================
        // LƯU SẢN PHẨM
        // =====================================================

        private void LuuThongTinSanPham()
        {
            try
            {
                string tenSP = txtTenSP.Text.Trim();

                if (string.IsNullOrWhiteSpace(tenSP))
                {
                    MessageBox.Show(
                        "Vui lòng nhập tên sản phẩm!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    txtTenSP.Focus();
                    return;
                }

                int maDM = LayMaDanhMucDangChon();

                if (maDM <= 0)
                {
                    MessageBox.Show(
                        "Vui lòng chọn danh mục sản phẩm!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    cboDanhMucChiTiet.Focus();
                    return;
                }

                if (!decimal.TryParse(
                    txtGiaNhap.Text.Trim(),
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out decimal giaNhap
                ) || giaNhap < 0)
                {
                    MessageBox.Show(
                        "Giá nhập không hợp lệ!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    txtGiaNhap.Focus();
                    return;
                }

                if (!decimal.TryParse(
                    txtGiaBan.Text.Trim(),
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out decimal giaBan
                ) || giaBan <= 0)
                {
                    MessageBox.Show(
                        "Giá bán phải lớn hơn 0!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    txtGiaBan.Focus();
                    return;
                }

                if (giaBan < giaNhap)
                {
                    DialogResult xacNhan = MessageBox.Show(
                        "Giá bán thấp hơn giá nhập. Bạn có muốn tiếp tục?",
                        "Xác nhận",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (xacNhan != DialogResult.Yes)
                        return;
                }

                int maSP = 0;

                if (!_laThemMoi &&
                    !int.TryParse(txtMaSP.Text, out maSP))
                {
                    MessageBox.Show(
                        "Mã sản phẩm không hợp lệ!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                int soLuongTon = 0;
                int.TryParse(txtSoLuongTon.Text, out soLuongTon);

                SanPhamDTO sp = new SanPhamDTO
                {
                    MaSP = maSP,
                    TenSP = tenSP,
                    MaDM = maDM,
                    GiaNhap = giaNhap,
                    GiaBan = giaBan,
                    SoLuongTon = soLuongTon,
                    TonToiThieu = (int)nudTonToiThieu.Value,
                    HinhAnh = _tenFileAnhHienTai
                };

                string? ketQua = _bll.LuuSanPham(
                    sp,
                    _laThemMoi
                );

                if (!string.IsNullOrWhiteSpace(ketQua))
                {
                    MessageBox.Show(
                        ketQua,
                        "Không thể lưu",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                MessageBox.Show(
                    _laThemMoi
                        ? "Thêm sản phẩm thành công!"
                        : "Cập nhật sản phẩm thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                DatTrangThaiThemMoi();
                LoadDanhSachSanPham();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Có lỗi khi lưu sản phẩm.\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
