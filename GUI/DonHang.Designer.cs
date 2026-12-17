using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using FloristStudio.SharedUI.Design;
using QuanLiCuaHangHoa.BLL;

namespace QuanLiCuaHangHoa.GUI.TaoDon
{
    public partial class UcTaoDon : BasePage
    {
        private static readonly Color BgCard = Color.FromArgb(245, 241, 229);
        private static readonly Color AccentGreen = Color.FromArgb(118, 158, 102);
        private static readonly Color SelectionPinkBg = Color.FromArgb(252, 228, 232);
        private static readonly Color SelectionPinkText = Color.FromArgb(85, 38, 48);

        private readonly DonHangBLL _bll = new DonHangBLL();
        private readonly List<ChiTietDonTam> _gioHang = new List<ChiTietDonTam>();

        private string _hinhThucNhan = "GiaoHang";
        private string _locLoai = "Tất cả";
        private string _locTrangThai = "Tất cả";

        private Panel pnlSanPham = null!;
        private Panel pnlThongTin = null!;
        private Panel pnlGioHang = null!;
        private Panel pnlDanhSachDon = null!;

        private TextBox txtTimKiem = null!;
        private FlowLayoutPanel flpLoai = null!;
        private FlowLayoutPanel flpSanPham = null!;
        private FlowLayoutPanel flpGioHang = null!;
        private Label lblTitleDanhSachDon = null!;
        private FlowLayoutPanel flpTrangThai = null!;
        private DataGridView dgvDonHang = null!;

        private TextBox txtTimKhachSDT = null!;
        private Button btnTaiQuay = null!;
        private Button btnGiaoHang = null!;
        private Label lblTenNhan = null!;
        private Label lblSdtNhan = null!;
        private TextBox txtTenNguoiNhan = null!;
        private TextBox txtSDTNguoiNhan = null!;
        private Label lblDiaChiGiao = null!;
        private TextBox txtDiaChiGiao = null!;
        private Label lblGioGiao = null!;
        private Label lblPhiShip = null!;
        private TextBox txtGioGiao = null!;
        private TextBox txtPhiShip = null!;
        private TextBox txtLoiChuc = null!;
        private Label lblTongTitle = null!;
        private Label lblTongThanhToan = null!;
        private Button btnLuuGiaoVan = null!;
        private Button btnTaoDon = null!;

        private readonly Dictionary<string, Button> _filterLoaiButtons = new Dictionary<string, Button>();
        private readonly Dictionary<string, Button> _filterTrangThaiButtons = new Dictionary<string, Button>();

        public UcTaoDon()
        {
            BuildUI();
            ChonHinhThuc("GiaoHang");
            RenderSanPham();
            RenderGioHang();
            RenderDanhSachDon();
            CapNhatTongTien();
        }

        private void BuildUI()
        {
            AutoScroll = true;
            Padding = new Padding(12);

            // 1. KHỐI CHỌN SẢN PHẨM (TRÊN - TRÁI)
            pnlSanPham = new Panel
            {
                BackColor = BgCard,
                Padding = new Padding(14)
            };

            txtTimKiem = new TextBox
            {
                Height = 32,
                PlaceholderText = "Tìm kiếm sản phẩm, mã sản phẩm ..."
            };
            txtTimKiem.TextChanged += (s, e) => RenderSanPham();

            flpLoai = new FlowLayoutPanel
            {
                Height = 34,
                BackColor = Color.Transparent
            };

            foreach (var loai in new[] { "Tất cả", "Hoa lẻ", "Hoa bó", "Lẵng hoa", "Chậu hoa" })
            {
                var btnLoai = new Button
                {
                    Text = loai,
                    Tag = loai,
                    Height = 28,
                    Width = loai == "Tất cả" ? 76 : 86,
                    Margin = new Padding(0, 2, 8, 2),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.White,
                    Font = new Font(Font.FontFamily, 8.5F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnLoai.FlatAppearance.BorderColor = Color.FromArgb(205, 200, 190);
                btnLoai.Click += (s, e) =>
                {
                    _locLoai = loai;
                    CapNhatNutLoai();
                    RenderSanPham();
                };
                _filterLoaiButtons[loai] = btnLoai;
                flpLoai.Controls.Add(btnLoai);
            }
            CapNhatNutLoai();

            flpSanPham = new FlowLayoutPanel
            {
                AutoScroll = true,
                BackColor = Color.Transparent
            };

            pnlSanPham.Controls.AddRange(new Control[] { txtTimKiem, flpLoai, flpSanPham });

            // 2. KHỐI THÔNG TIN ĐƠN & THANH TOÁN (TRÊN - PHẢI)
            pnlThongTin = new Panel
            {
                BackColor = BgCard,
                Padding = new Padding(14)
            };

            txtTimKhachSDT = new TextBox
            {
                PlaceholderText = "Tìm khách hàng SDT..."
            };

            btnTaiQuay = new Button
            {
                Text = "Tại quầy",
                Height = 34,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnTaiQuay.Click += (s, e) => ChonHinhThuc("TaiQuay");

            btnGiaoHang = new Button
            {
                Text = "Giao hàng",
                Height = 34,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnGiaoHang.Click += (s, e) => ChonHinhThuc("GiaoHang");

            lblTenNhan = new Label { Text = "Tên người nhận :", Height = 20 };
            lblSdtNhan = new Label { Text = "SDT người nhận :", Height = 20 };
            txtTenNguoiNhan = new TextBox();
            txtSDTNguoiNhan = new TextBox();

            lblDiaChiGiao = new Label { Text = "Địa chỉ giao hàng :", Height = 20 };
            txtDiaChiGiao = new TextBox();

            lblGioGiao = new Label { Text = "Thời gian giao :", Height = 20 };
            lblPhiShip = new Label { Text = "Phí vận chuyển :", Height = 20 };
            txtGioGiao = new TextBox { PlaceholderText = "Hôm nay, 14:00" };
            txtPhiShip = new TextBox { Text = "0" };
            txtPhiShip.TextChanged += (s, e) => CapNhatTongTien();

            txtLoiChuc = new TextBox
            {
                Multiline = true,
                PlaceholderText = "Lời chúc trên thiệp"
            };

            lblTongTitle = new Label
            {
                Text = "Tổng thanh toán :",
                Height = 28,
                Font = new Font(Font.FontFamily, 10.5F, FontStyle.Bold)
            };

            lblTongThanhToan = new Label
            {
                Text = "0đ",
                Height = 28,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font(Font.FontFamily, 11.5F, FontStyle.Bold)
            };

            btnLuuGiaoVan = new Button
            {
                Text = "Lưu giao vận",
                Height = 36,
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLuuGiaoVan.Click += (s, e) => MessageBox.Show("Đã lưu thông tin giao vận tạm.", "Thông báo");

            btnTaoDon = new Button
            {
                Text = "Tạo đơn & lưu hóa đơn",
                Height = 36,
                BackColor = AccentGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font(Font.FontFamily, 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnTaoDon.Click += BtnTaoDon_Click;

            pnlThongTin.Controls.AddRange(new Control[]
            {
                txtTimKhachSDT, btnTaiQuay, btnGiaoHang,
                lblTenNhan, lblSdtNhan, txtTenNguoiNhan, txtSDTNguoiNhan,
                lblDiaChiGiao, txtDiaChiGiao,
                lblGioGiao, lblPhiShip, txtGioGiao, txtPhiShip,
                txtLoiChuc, lblTongTitle, lblTongThanhToan,
                btnLuuGiaoVan, btnTaoDon
            });

            // 3. KHỐI GIỎ HÀNG (DƯỚI - TRÁI)
            pnlGioHang = new Panel
            {
                BackColor = BgCard,
                Padding = new Padding(12)
            };

            var lblTitleGioHang = new Label
            {
                Text = "Giỏ hàng :",
                Location = new Point(14, 12),
                Size = new Size(280, 26),
                Font = new Font(Font.FontFamily, 11F, FontStyle.Bold)
            };

            flpGioHang = new FlowLayoutPanel
            {
                AutoScroll = true,
                BackColor = Color.Transparent
            };
            pnlGioHang.Controls.AddRange(new Control[] { lblTitleGioHang, flpGioHang });

            // 4. KHỐI DANH SÁCH ĐƠN HÀNG (DƯỚI - PHẢI)
            pnlDanhSachDon = new Panel
            {
                BackColor = BgCard,
                Padding = new Padding(14)
            };

            lblTitleDanhSachDon = new Label
            {
                Text = "Danh sách đơn hàng :",
                Location = new Point(14, 14),
                Size = new Size(230, 26),
                Font = new Font(Font.FontFamily, 11F, FontStyle.Bold)
            };

            flpTrangThai = new FlowLayoutPanel
            {
                Height = 32,
                BackColor = Color.Transparent
            };

            foreach (var tt in new[] { "Tất cả", "Chờ xử lý", "Đang giao", "Hoàn thành" })
            {
                var btnTT = new Button
                {
                    Text = tt,
                    Height = 28,
                    Width = 96,
                    Margin = new Padding(0, 2, 6, 2),
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                btnTT.Click += (s, e) =>
                {
                    _locTrangThai = tt;
                    CapNhatNutTrangThai();
                    RenderDanhSachDon();
                };
                _filterTrangThaiButtons[tt] = btnTT;
                flpTrangThai.Controls.Add(btnTT);
            }
            CapNhatNutTrangThai();

            dgvDonHang = new DataGridView
            {
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dgvDonHang.DefaultCellStyle.SelectionBackColor = SelectionPinkBg;
            dgvDonHang.DefaultCellStyle.SelectionForeColor = SelectionPinkText;

            dgvDonHang.EnableHeadersVisualStyles = false;
            dgvDonHang.ColumnHeadersDefaultCellStyle.BackColor = BgCard;
            dgvDonHang.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvDonHang.ColumnHeadersDefaultCellStyle.SelectionBackColor = BgCard;
            dgvDonHang.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.Black;
            dgvDonHang.ColumnHeadersDefaultCellStyle.Font = new Font(Font.FontFamily, 8.8F, FontStyle.Bold);
            dgvDonHang.ColumnHeadersHeight = 34;

            dgvDonHang.Columns.Add("MaDon", "Mã đơn");
            dgvDonHang.Columns.Add("KhachHang", "Khách hàng");
            dgvDonHang.Columns.Add("DiaChi", "Địa chỉ");
            dgvDonHang.Columns.Add("TrangThai", "Trạng thái");
            dgvDonHang.Columns.Add("HanhDong", "Hành động");

            var colAction = dgvDonHang.Columns["HanhDong"] as DataGridViewTextBoxColumn;
            if (colAction != null) colAction.FillWeight = 75;

            dgvDonHang.CellClick += DgvDonHang_CellClick;

            pnlDanhSachDon.Controls.AddRange(new Control[] { lblTitleDanhSachDon, flpTrangThai, dgvDonHang });

            Controls.AddRange(new Control[] { pnlSanPham, pnlThongTin, pnlGioHang, pnlDanhSachDon });

            Resize += (s, e) => LayoutResponsive();
            LayoutResponsive();
        }

        private void LayoutResponsive()
        {
            if (pnlSanPham == null || pnlThongTin == null || pnlGioHang == null || pnlDanhSachDon == null) return;

            int pad = 12;
            int gap = 12;
            int totalW = Math.Max(980, ClientSize.Width - pad * 2);
            int totalH = Math.Max(760, ClientSize.Height - pad * 2);

            int topH = Math.Max(460, (int)(totalH * 0.58));
            int bottomH = Math.Max(260, totalH - topH - gap);
            int bottomY = pad + topH + gap;

            int leftTopW = Math.Max(540, (int)(totalW * 0.58));
            int rightTopW = Math.Max(360, totalW - leftTopW - gap);
            int rightTopX = pad + leftTopW + gap;

            // Khối 1: Sản phẩm
            pnlSanPham.SetBounds(pad, pad, leftTopW, topH);
            int spInnerW = Math.Max(260, leftTopW - 32);
            txtTimKiem.SetBounds(16, 14, spInnerW, 32);
            flpLoai.SetBounds(16, 54, spInnerW, 34);
            flpSanPham.SetBounds(16, 94, spInnerW, Math.Max(220, topH - 108));
            RoundControl(pnlSanPham, 16);

            // Khối 2: Thông tin đơn & thanh toán
            pnlThongTin.SetBounds(rightTopX, pad, rightTopW, topH);
            int ttInnerW = Math.Max(240, rightTopW - 32);
            int halfW = Math.Max(110, (ttInnerW - 14) / 2);
            int rightColX = 16 + halfW + 14;

            int py = 14;
            txtTimKhachSDT.SetBounds(16, py, ttInnerW, 28);

            py += 38;
            int modeW = ttInnerW / 2;
            btnTaiQuay.SetBounds(16, py, modeW, 34);
            btnGiaoHang.SetBounds(16 + modeW, py, ttInnerW - modeW, 34);

            py += 44;
            lblTenNhan.SetBounds(16, py, halfW, 20);
            lblSdtNhan.SetBounds(rightColX, py, halfW, 20);

            py += 22;
            txtTenNguoiNhan.SetBounds(16, py, halfW, 26);
            txtSDTNguoiNhan.SetBounds(rightColX, py, halfW, 26);

            py += 36;
            lblDiaChiGiao.SetBounds(16, py, ttInnerW, 20);
            py += 22;
            txtDiaChiGiao.SetBounds(16, py, ttInnerW, 26);

            py += 36;
            lblGioGiao.SetBounds(16, py, halfW, 20);
            lblPhiShip.SetBounds(rightColX, py, halfW, 20);
            py += 22;
            txtGioGiao.SetBounds(16, py, halfW, 26);
            txtPhiShip.SetBounds(rightColX, py, halfW, 26);

            py += 36;
            int bottomControlsH = 112;
            int noteH = Math.Max(52, topH - py - bottomControlsH - 14);
            txtLoiChuc.SetBounds(16, py, ttInnerW, noteH);

            py += noteH + 10;
            lblTongTitle.SetBounds(16, py, 170, 28);
            lblTongThanhToan.SetBounds(190, py, Math.Max(80, ttInnerW - 174), 28);

            py += 38;
            int btnLuuW = Math.Min(130, Math.Max(95, ttInnerW / 3));
            btnLuuGiaoVan.SetBounds(16, py, btnLuuW, 36);
            btnTaoDon.SetBounds(16 + btnLuuW + 10, py, Math.Max(130, ttInnerW - btnLuuW - 10), 36);
            RoundControl(pnlThongTin, 16);

            // Khối 3 & 4: Hàng dưới
            int gioHangW = Math.Max(280, (int)(totalW * 0.29));
            int dsDonW = Math.Max(460, totalW - gioHangW - gap);
            int dsDonX = pad + gioHangW + gap;

            pnlGioHang.SetBounds(pad, bottomY, gioHangW, bottomH);
            flpGioHang.SetBounds(12, 44, Math.Max(200, gioHangW - 24), Math.Max(140, bottomH - 56));
            RoundControl(pnlGioHang, 16);

            pnlDanhSachDon.SetBounds(dsDonX, bottomY, dsDonW, bottomH);
            int filterW = Math.Min(420, Math.Max(240, dsDonW - 230));
            flpTrangThai.SetBounds(dsDonW - filterW - 14, 12, filterW, 32);
            dgvDonHang.SetBounds(14, 52, Math.Max(280, dsDonW - 28), Math.Max(140, bottomH - 66));
            RoundControl(pnlDanhSachDon, 16);
        }

        private void ChonHinhThuc(string loai)
        {
            _hinhThucNhan = loai;
            bool isGiao = loai == "GiaoHang";

            btnGiaoHang.BackColor = isGiao ? AccentGreen : Color.White;
            btnGiaoHang.ForeColor = isGiao ? Color.White : Color.Black;

            btnTaiQuay.BackColor = !isGiao ? AccentGreen : Color.White;
            btnTaiQuay.ForeColor = !isGiao ? Color.White : Color.Black;

            txtDiaChiGiao.Enabled = isGiao;
            txtGioGiao.Enabled = isGiao;
            txtPhiShip.Enabled = isGiao;
            if (!isGiao) txtPhiShip.Text = "0";

            CapNhatTongTien();
        }

        private void CapNhatNutLoai()
        {
            foreach (var pair in _filterLoaiButtons)
            {
                bool active = pair.Key == _locLoai;
                pair.Value.BackColor = active ? AccentGreen : Color.White;
                pair.Value.ForeColor = active ? Color.White : Color.Black;
            }
        }

        private void CapNhatNutTrangThai()
        {
            foreach (var pair in _filterTrangThaiButtons)
            {
                bool active = pair.Key == _locTrangThai;
                pair.Value.BackColor = active ? AccentGreen : Color.White;
                pair.Value.ForeColor = active ? Color.White : Color.Black;
            }
        }

        private void RenderSanPham()
        {
            flpSanPham.Controls.Clear();
            var dsLoc = _bll.TimKiemSanPham(_locLoai, txtTimKiem.Text);

            foreach (var sp in dsLoc)
            {
                var card = new Panel
                {
                    Size = new Size(146, 184),
                    Margin = new Padding(0, 0, 10, 10),
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle
                };

                var picAnh = new Panel
                {
                    Location = new Point(8, 8),
                    Size = new Size(128, 96),
                    BackColor = Color.FromArgb(238, 238, 238)
                };

                var lblMaLoai = new Label
                {
                    Text = $"{sp.MaSP} - {sp.LoaiHoa}",
                    Location = new Point(8, 110),
                    Size = new Size(128, 18),
                    Font = new Font(Font.FontFamily, 8F),
                    ForeColor = Color.Gray
                };

                var lblTen = new Label
                {
                    Text = sp.TenHoa,
                    Location = new Point(8, 128),
                    Size = new Size(92, 44),
                    Font = new Font(Font.FontFamily, 9F, FontStyle.Bold)
                };

                var btnCong = new Button
                {
                    Text = "+",
                    Location = new Point(104, 136),
                    Size = new Size(32, 32),
                    BackColor = AccentGreen,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font(Font.FontFamily, 11F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnCong.Click += (s, e) => ThemVaoGio(sp);

                card.Controls.AddRange(new Control[] { picAnh, lblMaLoai, lblTen, btnCong });
                flpSanPham.Controls.Add(card);
            }
        }

        private void ThemVaoGio(SanPhamHoaItem sp)
        {
            var tonTai = _gioHang.FirstOrDefault(x => x.SanPham.MaSP == sp.MaSP);
            if (tonTai != null)
            {
                if (tonTai.SoLuong < sp.TonKho) tonTai.SoLuong++;
            }
            else
            {
                _gioHang.Add(new ChiTietDonTam { SanPham = sp, SoLuong = 1 });
            }

            RenderGioHang();
            CapNhatTongTien();
        }

        private void RenderGioHang()
        {
            flpGioHang.Controls.Clear();

            if (_gioHang.Count == 0)
            {
                flpGioHang.Controls.Add(new Label
                {
                    Text = "Bấm nút + trên sản phẩm để thêm vào giỏ.",
                    ForeColor = Color.Gray,
                    AutoSize = true
                });
                return;
            }

            foreach (var item in _gioHang.ToList())
            {
                var row = new Panel
                {
                    Size = new Size(Math.Max(220, flpGioHang.ClientSize.Width - 24), 64),
                    Margin = new Padding(0, 0, 0, 8),
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle
                };

                var lblTen = new Label
                {
                    Text = item.SanPham.TenHoa,
                    Location = new Point(10, 8),
                    Size = new Size(150, 20),
                    Font = new Font(Font.FontFamily, 9F, FontStyle.Bold)
                };

                var lblGia = new Label
                {
                    Text = FormatTien(item.ThanhTien),
                    Location = new Point(Math.Max(120, row.Width - 118), 8),
                    Size = new Size(106, 20),
                    TextAlign = ContentAlignment.MiddleRight,
                    Font = new Font(Font.FontFamily, 8.8F, FontStyle.Bold)
                };

                var btnGiam = new Button { Text = "-", Location = new Point(10, 32), Size = new Size(26, 24) };
                var lblSL = new Label { Text = item.SoLuong.ToString(), Location = new Point(38, 32), Size = new Size(28, 24), TextAlign = ContentAlignment.MiddleCenter };
                var btnTang = new Button { Text = "+", Location = new Point(68, 32), Size = new Size(26, 24) };

                btnGiam.Click += (s, e) =>
                {
                    if (item.SoLuong > 1) item.SoLuong--;
                    else _gioHang.Remove(item);
                    RenderGioHang();
                    CapNhatTongTien();
                };

                btnTang.Click += (s, e) =>
                {
                    if (item.SoLuong < item.SanPham.TonKho) item.SoLuong++;
                    RenderGioHang();
                    CapNhatTongTien();
                };

                row.Controls.AddRange(new Control[] { lblTen, lblGia, btnGiam, lblSL, btnTang });
                flpGioHang.Controls.Add(row);
            }
        }

        private void RenderDanhSachDon()
        {
            dgvDonHang.Rows.Clear();
            foreach (var don in _bll.LocDonHang(_locTrangThai))
            {
                dgvDonHang.Rows.Add(don.MaDon, don.KhachHang, don.DiaChi, don.TrangThai, "Cập nhật");
            }
        }

        private void DgvDonHang_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvDonHang.Columns[e.ColumnIndex].Name != "HanhDong") return;

            string maDon = dgvDonHang.Rows[e.RowIndex].Cells["MaDon"].Value?.ToString() ?? "";
            string ttHienTai = dgvDonHang.Rows[e.RowIndex].Cells["TrangThai"].Value?.ToString() ?? "Chờ xử lý";
            if (string.IsNullOrEmpty(maDon)) return;

            _bll.ChuyenTrangThaiTiepTheo(maDon, ttHienTai);
            RenderDanhSachDon();
        }

        private void CapNhatTongTien()
        {
            decimal tong = _bll.TinhTongThanhToan(_gioHang, _hinhThucNhan == "GiaoHang", txtPhiShip.Text);
            lblTongThanhToan.Text = FormatTien(tong);
        }

        private void BtnTaoDon_Click(object? sender, EventArgs e)
        {
            var result = _bll.TaoDonHang(
                _gioHang,
                txtTenNguoiNhan.Text,
                txtSDTNguoiNhan.Text,
                _hinhThucNhan == "GiaoHang",
                txtDiaChiGiao.Text,
                txtPhiShip.Text
            );

            if (!result.ok)
            {
                MessageBox.Show(result.message, "Thông báo");
                return;
            }

            RenderSanPham();
            RenderDanhSachDon();
            MessageBox.Show($"{result.message} - Tổng: {FormatTien(result.donMoi!.TongTien)}", "Thành công");

            _gioHang.Clear();
            txtTenNguoiNhan.Clear();
            txtSDTNguoiNhan.Clear();
            txtDiaChiGiao.Clear();
            txtLoiChuc.Clear();
            txtPhiShip.Text = "0";
            RenderGioHang();
            CapNhatTongTien();
        }

        private static string FormatTien(decimal soTien)
        {
            return string.Format(new CultureInfo("vi-VN"), "{0:N0}đ", soTien);
        }

        private void InitializeComponent()
        {

        }

        private static void RoundControl(Control ctrl, int radius)
        {
            if (ctrl.Width <= 0 || ctrl.Height <= 0) return;
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            int d = radius * 2;
            path.AddArc(0, 0, d, d, 180, 90);
            path.AddArc(ctrl.Width - d, 0, d, d, 270, 90);
            path.AddArc(ctrl.Width - d, ctrl.Height - d, d, d, 0, 90);
            path.AddArc(0, ctrl.Height - d, d, d, 90, 90);
            path.CloseFigure();
            ctrl.Region?.Dispose();
            ctrl.Region = new Region(path);
        }
    }
}