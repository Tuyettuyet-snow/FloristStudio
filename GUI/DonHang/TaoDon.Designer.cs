
#nullable enable
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QuanLiCuaHangHoa.GUI.TaoDon
{
    public partial class UcTaoDon
    {
        // =====================================================
        // 1. THEME
        // =====================================================

        private static readonly Color MauNen = Color.FromArgb(250, 247, 238);
        private static readonly Color MauThe = Color.FromArgb(246, 240, 224);
        private static readonly Color MauTrang = Color.White;
        private static readonly Color MauCam = Color.FromArgb(205, 145, 48);
        private static readonly Color MauCamDam = Color.FromArgb(177, 112, 29);
        private static readonly Color MauCamNhat = Color.FromArgb(242, 224, 190);
        private static readonly Color MauVien = Color.FromArgb(220, 207, 181);
        private static readonly Color MauChu = Color.FromArgb(55, 48, 39);
        private static readonly Color MauChuPhu = Color.FromArgb(135, 125, 108);

        private static readonly Font FontThuong =
            new("Segoe UI", 9.5f, FontStyle.Regular);

        private static readonly Font FontDam =
            new("Segoe UI", 9.5f, FontStyle.Bold);

        private static readonly Font FontTieuDe =
            new("Segoe UI", 12f, FontStyle.Bold);

        private static readonly Font FontNho =
            new("Segoe UI", 8f, FontStyle.Regular);

        // =====================================================
        // 2. CONTROL
        // =====================================================

        private TableLayoutPanel _layoutChinh = null!;
        private TableLayoutPanel _layoutTren = null!;
        private TableLayoutPanel _layoutDuoi = null!;

        private Panel _pnlSanPham = null!;
        private Panel _pnlThongTin = null!;
        private Panel _pnlGioHang = null!;
        private Panel _pnlDanhSachDon = null!;

        private TextBox _txtTimSanPham = null!;
        private TextBox _txtTimKhachHang = null!;
        private TextBox _txtTenNguoiNhan = null!;
        private TextBox _txtSDT = null!;
        private TextBox _txtDiaChi = null!;
        private TextBox _txtThoiGianGiao = null!;
        private TextBox _txtPhiShip = null!;
        private TextBox _txtLoiChuc = null!;

        private ComboBox _cboDanhMuc = null!;

        private FlowLayoutPanel _flowSanPham = null!;
        private FlowLayoutPanel _flowGioHang = null!;
        private FlowLayoutPanel _flowLocDon = null!;

        private Label _lblTongTien = null!;
        private Label _lblSoLuongGio = null!;

        private Button _btnTaiQuay = null!;
        private Button _btnGiaoHang = null!;
        private Button _btnTaoDon = null!;
        private Button _btnLuuGiaoVan = null!;

        private DataGridView _dgvDonHang = null!;

        private readonly ToolTip _toolTip = new();

        // =====================================================
        // 3. INITIALIZE
        // =====================================================

        private void InitializeComponent()
        {
            SuspendLayout();
            // 
            // UcTaoDon
            // 
            MinimumSize = new Size(900, 600);
            Name = "UcTaoDon";
            Padding = new Padding(10);
            Size = new Size(1460, 600);
            ResumeLayout(false);
        }

        private void TaoGiaoDien()
        {
            SuspendLayout();
            Controls.Clear();

            _layoutChinh = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = MauNen,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };

            _layoutChinh.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            _layoutChinh.RowStyles.Add(
                new RowStyle(SizeType.Percent, 70));

            _layoutChinh.RowStyles.Add(
                new RowStyle(SizeType.Percent, 30));

            TaoKhuVucTren();
            TaoKhuVucDuoi();

            _layoutChinh.Controls.Add(_layoutTren, 0, 0);
            _layoutChinh.Controls.Add(_layoutDuoi, 0, 1);

            Controls.Add(_layoutChinh);

            ResumeLayout(true);
        }

        // =====================================================
        // 4. BỐ CỤC TRÊN
        // =====================================================

        private void TaoKhuVucTren()
        {
            _layoutTren = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = MauNen,
                Padding = new Padding(0, 0, 0, 8),
                Margin = Padding.Empty
            };

            _layoutTren.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 58));

            _layoutTren.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 42));

            _pnlSanPham = TaoPanelKhuVuc();
            _pnlThongTin = TaoPanelKhuVuc();

            _pnlSanPham.Margin = new Padding(0, 0, 6, 0);
            _pnlThongTin.Margin = new Padding(6, 0, 0, 0);

            TaoKhuVucSanPham();
            TaoKhuVucThongTin();

            _layoutTren.Controls.Add(_pnlSanPham, 0, 0);
            _layoutTren.Controls.Add(_pnlThongTin, 1, 0);
        }

        // =====================================================
        // 5. BỐ CỤC DƯỚI
        // =====================================================

        private void TaoKhuVucDuoi()
        {
            _layoutDuoi = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = MauNen,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };

            _layoutDuoi.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 35));

            _layoutDuoi.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 65));

            _pnlGioHang = TaoPanelKhuVuc();
            _pnlDanhSachDon = TaoPanelKhuVuc();

            _pnlGioHang.Margin = new Padding(0, 0, 6, 0);
            _pnlDanhSachDon.Margin = new Padding(6, 0, 0, 0);

            TaoKhuVucGioHang();
            TaoKhuVucDanhSachDon();

            _layoutDuoi.Controls.Add(_pnlGioHang, 0, 0);
            _layoutDuoi.Controls.Add(_pnlDanhSachDon, 1, 0);
        }

        private Panel TaoPanelKhuVuc()
        {
            return new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = MauThe,
                Padding = new Padding(12),
                Margin = Padding.Empty
            };
        }

        // =====================================================
        // 6. KHU VỰC SẢN PHẨM
        // =====================================================

        private void TaoKhuVucSanPham()
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = MauThe,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 38));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 42));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            _txtTimSanPham = TaoTextBox("Tìm tên hoặc mã sản phẩm...");
            _txtTimSanPham.Dock = DockStyle.Fill;
            _txtTimSanPham.Margin = new Padding(0, 2, 0, 5);
            _txtTimSanPham.TextChanged += TimKiemSanPham_Changed;

            _cboDanhMuc = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = FontThuong,
                ForeColor = MauChu,
                BackColor = MauTrang,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(0, 2, 0, 5)
            };

            _cboDanhMuc.SelectedIndexChanged += CboDanhMuc_SelectedIndexChanged;

            _flowSanPham = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                WrapContents = true,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = MauTrang,
                Padding = new Padding(5),
                Margin = Padding.Empty
            };

            _flowSanPham.SizeChanged += (s, e) =>
                CapNhatKichThuocTheSanPham();

            layout.Controls.Add(_txtTimSanPham, 0, 0);
            layout.Controls.Add(_cboDanhMuc, 0, 1);
            layout.Controls.Add(_flowSanPham, 0, 2);

            _pnlSanPham.Controls.Add(layout);
        }

        private void CboDanhMuc_SelectedIndexChanged(
            object? sender,
            EventArgs e)
        {
            if (_dangNapDanhMuc || _cboDanhMuc.SelectedItem == null)
                return;

            _locLoai = _cboDanhMuc.SelectedItem.ToString() ?? "Tất cả";
            TaiDanhSachSanPham();
        }

        // =====================================================
        // 7. THẺ SẢN PHẨM
        // =====================================================

        private Panel TaoTheSanPham(SanPhamHoaItem sp)
        {
            Panel card = new()
            {
                Width = TinhChieuRongThe(),
                Height = 250,
                BackColor = MauTrang,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(4),
                Padding = new Padding(7)
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = MauTrang,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };

            layout.RowStyles.Add(
     new RowStyle(SizeType.Percent, 58)); // Ảnh lớn hơn

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 34)); // Mã sản phẩm

            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 25)); // Tên hoa

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 38)); // Giá và nút thêm
            PictureBox pic = new()
            {
                Dock = DockStyle.Fill,
                BackColor = MauNen,
                SizeMode = PictureBoxSizeMode.Zoom,
                Margin = new Padding(0, 0, 0, 4)
            };

            HienThiAnh(pic, sp.HinhAnh);

            // Hiển thị mã sản phẩm đầy đủ, cho phép xuống dòng.
            Label lblMa = TaoNhan("Mã: " + sp.MaSP);
            lblMa.Font = FontNho;
            lblMa.ForeColor = MauChuPhu;
            lblMa.Dock = DockStyle.Fill;
            lblMa.AutoSize = false;
            lblMa.AutoEllipsis = false;
            lblMa.TextAlign = ContentAlignment.MiddleLeft;
            lblMa.Padding = new Padding(1, 0, 1, 0);

            _toolTip.SetToolTip(lblMa, "Mã sản phẩm: " + sp.MaSP);

            Label lblTen = TaoNhan(sp.TenHoa);
            lblTen.Font = FontDam;
            lblTen.Dock = DockStyle.Fill;
            lblTen.AutoEllipsis = true;

            var bottom = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = MauTrang,
                Margin = Padding.Empty
            };

            bottom.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 75));

            bottom.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 25));

            Label lblGia = TaoNhan(sp.DonGia.ToString("N0") + "đ");
            lblGia.Font = FontDam;
            lblGia.ForeColor = MauCamDam;

            Button btnThem = TaoNut("+", true);
            btnThem.Dock = DockStyle.Fill;
            btnThem.Margin = new Padding(3);
            btnThem.Click += (s, e) => ThemVaoGio(sp);

            bottom.Controls.Add(lblGia, 0, 0);
            bottom.Controls.Add(btnThem, 1, 0);

            layout.Controls.Add(pic, 0, 0);
            layout.Controls.Add(lblMa, 0, 1);
            layout.Controls.Add(lblTen, 0, 2);
            layout.Controls.Add(bottom, 0, 3);

            card.Controls.Add(layout);
            return card;
        }

        private int TinhChieuRongThe()
        {
            if (_flowSanPham == null)
                return 190;

            int width = _flowSanPham.ClientSize.Width;

            // Hai thẻ trên một hàng, có khoảng trống cho thanh cuộn.
            return Math.Max(180, (width - 30) / 2);
        }

        private void CapNhatKichThuocTheSanPham()
        {
            if (_flowSanPham == null || _flowSanPham.IsDisposed)
                return;

            int width = TinhChieuRongThe();

            foreach (Control control in _flowSanPham.Controls)
            {
                if (control is Panel panel)
                    panel.Width = width;
            }
        }

        private void HienThiAnh(PictureBox pic, string duongDan)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(duongDan))
                    return;

                string path = duongDan;

                if (!Path.IsPathRooted(path))
                    path = Path.Combine(Application.StartupPath, path);

                if (!File.Exists(path))
                    return;

                using FileStream fs = new(
                    path,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.ReadWrite);

                using Image img = Image.FromStream(fs);
                pic.Image = new Bitmap(img);
            }
            catch
            {
                pic.Image = null;
            }
        }

        // =====================================================
        // 8. THÔNG TIN ĐƠN HÀNG
        // =====================================================

        private void TaoKhuVucThongTin()
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 8,
                BackColor = MauThe,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            // Các hàng được bố trí vừa với chiều cao khu vực.
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));

            _txtTimKhachHang = TaoTextBox("Tìm khách hàng theo SĐT...");
            _txtTimKhachHang.Dock = DockStyle.Fill;
            _txtTimKhachHang.Margin = new Padding(0, 1, 0, 4);

            layout.Controls.Add(_txtTimKhachHang, 0, 0);
            layout.SetColumnSpan(_txtTimKhachHang, 2);

            // Hình thức nhận hàng.
            var panelHinhThuc = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0, 0, 0, 4)
            };

            panelHinhThuc.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            panelHinhThuc.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            _btnTaiQuay = TaoNut("Tại quầy", true);
            _btnGiaoHang = TaoNut("Giao hàng", false);

            _btnTaiQuay.Dock = DockStyle.Fill;
            _btnGiaoHang.Dock = DockStyle.Fill;

            _btnTaiQuay.Margin = new Padding(0, 0, 4, 0);
            _btnGiaoHang.Margin = new Padding(4, 0, 0, 0);

            _btnTaiQuay.Click += BtnTaiQuay_Click;
            _btnGiaoHang.Click += BtnGiaoHang_Click;

            panelHinhThuc.Controls.Add(_btnTaiQuay, 0, 0);
            panelHinhThuc.Controls.Add(_btnGiaoHang, 1, 0);

            layout.Controls.Add(panelHinhThuc, 0, 1);
            layout.SetColumnSpan(panelHinhThuc, 2);

            // Tên người nhận và số điện thoại.
            _txtTenNguoiNhan = TaoTextBox("");
            _txtSDT = TaoTextBox("");

            ThemTruong(layout, "Tên người nhận:", _txtTenNguoiNhan, 0, 2);
            ThemTruong(layout, "SĐT người nhận:", _txtSDT, 1, 2);

            // Địa chỉ giao hàng.
            _txtDiaChi = TaoTextBox("");
            ThemTruong(layout, "Địa chỉ giao hàng:", _txtDiaChi, 0, 3);

            Control? wrapperDiaChi = layout.GetControlFromPosition(0, 3);

            if (wrapperDiaChi != null)
                layout.SetColumnSpan(wrapperDiaChi, 2);

            // Thời gian giao và phí vận chuyển.
            _txtThoiGianGiao = TaoTextBox("Ví dụ: 18:00 hôm nay");
            _txtPhiShip = TaoTextBox("0");

            ThemTruong(layout, "Thời gian giao:", _txtThoiGianGiao, 0, 4);
            ThemTruong(layout, "Phí vận chuyển:", _txtPhiShip, 1, 4);

            // Lời chúc.
            _txtLoiChuc = TaoTextBox("Nhập lời chúc trên thiệp");
            _txtLoiChuc.Multiline = true;
            _txtLoiChuc.Dock = DockStyle.Fill;
            _txtLoiChuc.Margin = new Padding(0, 3, 0, 4);
            _txtLoiChuc.ScrollBars = ScrollBars.Vertical;

            layout.Controls.Add(_txtLoiChuc, 0, 5);
            layout.SetColumnSpan(_txtLoiChuc, 2);

            // Tổng thanh toán.
            var panelTong = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = Padding.Empty
            };

            panelTong.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 65));

            panelTong.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 35));

            Label lblTong = TaoNhan("Tổng:");
            lblTong.Font = FontDam;

            _lblTongTien = new Label
            {
                Text = "0đ",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Font = FontTieuDe,
                ForeColor = MauCamDam
            };

            panelTong.Controls.Add(lblTong, 0, 0);
            panelTong.Controls.Add(_lblTongTien, 1, 0);

            layout.Controls.Add(panelTong, 0, 6);
            layout.SetColumnSpan(panelTong, 2);

            // Nút lưu giao vận và tạo đơn.
            var panelNut = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0, 2, 0, 0)
            };

            panelNut.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            panelNut.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            _btnLuuGiaoVan = TaoNut("Lưu giao vận", false);
            _btnTaoDon = TaoNut("Tạo đơn hàng", true);

            _btnLuuGiaoVan.Dock = DockStyle.Fill;
            _btnTaoDon.Dock = DockStyle.Fill;

            _btnLuuGiaoVan.Margin = new Padding(0, 0, 4, 0);
            _btnTaoDon.Margin = new Padding(4, 0, 0, 0);

            _btnLuuGiaoVan.Click += BtnLuuGiaoVan_Click;
            _btnTaoDon.Click += BtnTaoDon_Click;

            panelNut.Controls.Add(_btnLuuGiaoVan, 0, 0);
            panelNut.Controls.Add(_btnTaoDon, 1, 0);

            layout.Controls.Add(panelNut, 0, 7);
            layout.SetColumnSpan(panelNut, 2);

            _pnlThongTin.Controls.Add(layout);
        }

        private void ThemTruong(
            TableLayoutPanel layout,
            string tieuDe,
            TextBox txt,
            int cot,
            int hang)
        {
            var wrapper = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(
                    cot == 0 ? 0 : 5,
                    0,
                    cot == 0 ? 5 : 0,
                    3),
                Padding = Padding.Empty
            };

            wrapper.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            wrapper.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 23));

            wrapper.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            Label lbl = TaoNhan(tieuDe);
            lbl.Dock = DockStyle.Fill;
            lbl.Font = FontNho;

            txt.Dock = DockStyle.Fill;
            txt.Enabled = true;
            txt.ReadOnly = false;
            txt.Visible = true;
            txt.TabStop = true;
            txt.Margin = new Padding(0, 1, 0, 1);
            txt.MinimumSize = new Size(0, 27);

            wrapper.Controls.Add(lbl, 0, 0);
            wrapper.Controls.Add(txt, 0, 1);

            layout.Controls.Add(wrapper, cot, hang);
        }

        // =====================================================
        // 9. GIỎ HÀNG
        // =====================================================

        private void TaoKhuVucGioHang()
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = MauThe,
                Margin = Padding.Empty
            };

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 38));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            var header = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };

            header.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 65));

            header.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 35));

            Label lblTieuDe = TaoNhan("Giỏ hàng");
            lblTieuDe.Font = FontTieuDe;

            _lblSoLuongGio = new Label
            {
                Text = "0 sản phẩm",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = MauChuPhu,
                Font = FontThuong
            };

            header.Controls.Add(lblTieuDe, 0, 0);
            header.Controls.Add(_lblSoLuongGio, 1, 0);

            _flowGioHang = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = MauThe,
                Padding = new Padding(2),
                Margin = Padding.Empty
            };

            _flowGioHang.SizeChanged += (s, e) =>
                CapNhatKichThuocDongGioHang();

            layout.Controls.Add(header, 0, 0);
            layout.Controls.Add(_flowGioHang, 0, 1);

            _pnlGioHang.Controls.Add(layout);
        }

        private Panel TaoDongGioHang(ChiTietDonTam item)
        {
            Panel panel = new()
            {
                Width = Math.Max(180, _flowGioHang.ClientSize.Width - 28),
                Height = 72,
                BackColor = MauTrang,
                Margin = new Padding(0, 0, 0, 6),
                Padding = new Padding(7)
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 2
            };

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 48));

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 30));

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 22));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 55));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 45));

            Label lblTen = TaoNhan(item.SanPham.TenHoa);
            lblTen.Font = FontDam;
            lblTen.AutoEllipsis = true;

            Label lblGia = TaoNhan(item.ThanhTien.ToString("N0") + "đ");
            lblGia.ForeColor = MauCamDam;
            lblGia.TextAlign = ContentAlignment.MiddleRight;

            Label lblDonGia = TaoNhan(
                item.SanPham.DonGia.ToString("N0") + "đ");

            var panelSoLuong = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Margin = Padding.Empty
            };

            Button btnGiam = TaoNut("-", false);
            Button btnTang = TaoNut("+", false);

            btnGiam.Size = new Size(25, 24);
            btnTang.Size = new Size(25, 24);

            Label lblSL = TaoNhan(item.SoLuong.ToString());
            lblSL.Width = 24;
            lblSL.TextAlign = ContentAlignment.MiddleCenter;

            btnGiam.Click += (s, e) => GiamSoLuong(item);
            btnTang.Click += (s, e) => TangSoLuong(item);

            panelSoLuong.Controls.Add(btnGiam);
            panelSoLuong.Controls.Add(lblSL);
            panelSoLuong.Controls.Add(btnTang);

            Button btnXoa = TaoNut("Xóa", false);
            btnXoa.Dock = DockStyle.Fill;
            btnXoa.Click += (s, e) =>
            {
                _gioHang.Remove(item);
                CapNhatGioHang();
                CapNhatTongTien();
            };

            layout.Controls.Add(lblTen, 0, 0);
            layout.SetColumnSpan(lblTen, 2);
            layout.Controls.Add(lblGia, 2, 0);
            layout.Controls.Add(lblDonGia, 0, 1);
            layout.Controls.Add(panelSoLuong, 1, 1);
            layout.Controls.Add(btnXoa, 2, 1);

            panel.Controls.Add(layout);
            return panel;
        }

        private void CapNhatKichThuocDongGioHang()
        {
            if (_flowGioHang == null || _flowGioHang.IsDisposed)
                return;

            int width = Math.Max(180, _flowGioHang.ClientSize.Width - 28);

            foreach (Control control in _flowGioHang.Controls)
                control.Width = width;
        }

        // =====================================================
        // 10. DANH SÁCH ĐƠN HÀNG
        // =====================================================

        private void TaoKhuVucDanhSachDon()
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = MauThe,
                Margin = Padding.Empty
            };

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 32));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 40));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            Label lblTieuDe = TaoNhan("Danh sách đơn hàng");
            lblTieuDe.Font = FontTieuDe;
            lblTieuDe.Dock = DockStyle.Fill;

            _flowLocDon = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                WrapContents = false,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = MauThe,
                Padding = new Padding(0, 2, 0, 2),
                Margin = Padding.Empty
            };

            _dgvDonHang = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = MauTrang,
                BorderStyle = BorderStyle.FixedSingle,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                MultiSelect = false,
                RowHeadersVisible = false,
                AutoGenerateColumns = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeight = 38,
                RowTemplate = { Height = 35 },
                EnableHeadersVisualStyles = false,
                Font = FontThuong,
                GridColor = MauVien,
                ScrollBars = ScrollBars.Both
            };

            _dgvDonHang.ColumnHeadersDefaultCellStyle.BackColor = MauThe;
            _dgvDonHang.ColumnHeadersDefaultCellStyle.ForeColor = MauChu;
            _dgvDonHang.ColumnHeadersDefaultCellStyle.Font = FontDam;
            _dgvDonHang.DefaultCellStyle.SelectionBackColor = MauCamNhat;
            _dgvDonHang.DefaultCellStyle.SelectionForeColor = MauChu;
            _dgvDonHang.DefaultCellStyle.Padding = new Padding(4);

            _dgvDonHang.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MaDon",
                HeaderText = "Mã đơn",
                DataPropertyName = "MaDon",
                FillWeight = 85
            });

            _dgvDonHang.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "KhachHang",
                HeaderText = "Khách hàng",
                DataPropertyName = "KhachHang",
                FillWeight = 105
            });

            _dgvDonHang.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "DiaChi",
                HeaderText = "Địa chỉ",
                DataPropertyName = "DiaChi",
                FillWeight = 115
            });

            _dgvDonHang.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TrangThai",
                HeaderText = "Trạng thái",
                DataPropertyName = "TrangThai",
                FillWeight = 95
            });

            _dgvDonHang.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "HanhDong",
                HeaderText = "Hành động",
                Text = "Cập nhật",
                UseColumnTextForButtonValue = true,
                FillWeight = 85
            });

            _dgvDonHang.CellContentClick += DgvDonHang_CellContentClick;

            layout.Controls.Add(lblTieuDe, 0, 0);
            layout.Controls.Add(_flowLocDon, 0, 1);
            layout.Controls.Add(_dgvDonHang, 0, 2);

            _pnlDanhSachDon.Controls.Add(layout);
        }

        private Button TaoNutLocDon(string ten)
        {
            Button btn = TaoNut(ten, false);
            btn.Tag = ten;
            btn.Width = 92;
            btn.Height = 32;
            btn.Margin = new Padding(0, 0, 5, 0);

            btn.Click += (s, e) =>
            {
                _locTrangThai = ten;
                CapNhatMauNutLoc();
                TaiDanhSachDonHang();
            };

            return btn;
        }

        private void CapNhatMauNutLoc()
        {
            if (_flowLocDon == null)
                return;

            foreach (Control control in _flowLocDon.Controls)
            {
                if (control is not Button btn)
                    continue;

                bool active = btn.Tag?.ToString() == _locTrangThai;

                btn.BackColor = active ? MauCam : MauTrang;
                btn.ForeColor = active ? Color.White : MauChu;
                btn.FlatAppearance.BorderColor =
                    active ? MauCamDam : MauVien;
            }
        }

        // =====================================================
        // 11. CONTROL DÙNG CHUNG
        // =====================================================

        private TextBox TaoTextBox(string placeholder)
        {
            return new TextBox
            {
                PlaceholderText = placeholder,
                Font = FontThuong,
                ForeColor = MauChu,
                BackColor = MauTrang,
                BorderStyle = BorderStyle.FixedSingle,
                Height = 30,
                MinimumSize = new Size(0, 27),
                Margin = new Padding(0, 2, 0, 4),
                Enabled = true,
                ReadOnly = false,
                TabStop = true
            };
        }

        private Label TaoNhan(string text)
        {
            return new Label
            {
                Text = text,
                Font = FontThuong,
                ForeColor = MauChu,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = Padding.Empty
            };
        }

        private Label TaoThongBao(string text)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 60,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = MauChuPhu,
                Font = FontThuong
            };
        }

        private Button TaoNut(string text, bool nutChinh)
        {
            Button btn = new()
            {
                Text = text,
                Font = FontDam,
                BackColor = nutChinh ? MauCam : MauTrang,
                ForeColor = nutChinh ? Color.White : MauChu,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Height = 35,
                Margin = new Padding(2),
                UseVisualStyleBackColor = false
            };

            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor =
                nutChinh ? MauCamDam : MauVien;

            btn.FlatAppearance.MouseOverBackColor =
                nutChinh ? MauCamDam : MauCamNhat;

            return btn;
        }
    }
}
