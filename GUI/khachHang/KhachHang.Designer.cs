
#nullable enable

using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLiCuaHangHoa.BLL;

namespace QuanLiCuaHangHoa.GUI.KhachHang
{
    public partial class UcKhachHang
    {
        // =========================================================
        // 1. GIAO DIỆN - THEME
        // =========================================================

        private static readonly Color BgPage =
            Color.FromArgb(251, 249, 244);

        private static readonly Color BgCard =
            Color.White;

        private static readonly Color BgHeader =
            Color.FromArgb(247, 242, 233);

        private static readonly Color MainText =
            Color.FromArgb(75, 65, 52);

        private static readonly Color SubText =
            Color.FromArgb(145, 133, 116);

        private static readonly Color AccentGold =
            Color.FromArgb(190, 148, 65);

        private static readonly Color AccentGreen =
            Color.FromArgb(93, 135, 105);

        private static readonly Color AccentRed =
            Color.FromArgb(190, 104, 94);

        private static readonly Color BorderColor =
            Color.FromArgb(231, 224, 211);

        private static readonly Color SelectionPinkBg =
            Color.FromArgb(250, 241, 229);

        private static readonly Color SelectionPinkText =
            Color.FromArgb(116, 87, 53);

        private static readonly Font FontTitle =
            new Font("Segoe UI", 18, FontStyle.Bold);

        private static readonly Font FontHeading =
            new Font("Segoe UI", 11, FontStyle.Bold);

        private static readonly Font FontNormal =
            new Font("Segoe UI", 9, FontStyle.Regular);

        private static readonly Font FontBold =
            new Font("Segoe UI", 9, FontStyle.Bold);

        private static readonly Font FontSmall =
            new Font("Segoe UI", 8.5f, FontStyle.Regular);

        // =========================================================
        // 2. CÁC CONTROL GIAO DIỆN
        // =========================================================

        private Label lblTitle = null!;
        private Label lblSubtitle = null!;

        private Panel pnlHeader = null!;
        private Panel pnlStats = null!;
        private Panel pnlFilter = null!;
        private Panel pnlTable = null!;

        private Label lblTongKhach = null!;
        private Label lblKhachMoi = null!;
        private Label lblKhachCu = null!;

        private TextBox txtTimKhach = null!;

        private Button btnTatCa = null!;
        private Button btnKhachMoi = null!;
        private Button btnKhachCu = null!;
        private Button btnThemKhach = null!;

        private DataGridView dgvKhachHang = null!;

        private Label lblSoLuong = null!;

        // =========================================================
        // 3. KHỞI TẠO
        // =========================================================

        private void InitializeComponent()
        {
            SuspendLayout();

            BackColor = BgPage;
            Font = FontNormal;

            BuildUI();

            ResumeLayout(false);
        }

        private void BuildUI()
        {
            Controls.Clear();

            // ---------------- HEADER ----------------

            pnlHeader = new Panel
            {
                BackColor = BgPage
            };

            lblTitle = new Label
            {
                Text = "Quản lý khách hàng",
                Font = FontTitle,
                ForeColor = MainText,
                AutoSize = true
            };

            lblSubtitle = new Label
            {
                Text = "Theo dõi thông tin và lịch sử mua hàng của khách hàng",
                Font = FontNormal,
                ForeColor = SubText,
                AutoSize = true
            };

            btnThemKhach = new Button
            {
                Text = "+  Thêm khách hàng",
                Size = new Size(165, 40),
                BackColor = AccentGold,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = FontBold,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };

            btnThemKhach.FlatAppearance.BorderSize = 0;
            btnThemKhach.Click += BtnThemKhach_Click;

            pnlHeader.Controls.AddRange(new Control[]
            {
                lblTitle,
                lblSubtitle,
                btnThemKhach
            });

            // ---------------- THỐNG KÊ ----------------

            pnlStats = new Panel
            {
                BackColor = BgPage
            };

            lblTongKhach = TaoGiaTriThongKe();
            lblKhachMoi = TaoGiaTriThongKe();
            lblKhachCu = TaoGiaTriThongKe();

            pnlStats.Controls.AddRange(new Control[]
            {
                TaoTheThongKe(
                    "Tổng khách hàng",
                    lblTongKhach,
                    AccentGold,
                    "Tất cả khách hàng"),

                TaoTheThongKe(
                    "Khách hàng mới",
                    lblKhachMoi,
                    AccentGreen,
                    "Chưa có đơn hàng"),

                TaoTheThongKe(
                    "Khách hàng cũ",
                    lblKhachCu,
                    AccentRed,
                    "Đã từng mua hàng")
            });

            // ---------------- BỘ LỌC ----------------

            pnlFilter = new Panel
            {
                BackColor = BgCard,
                BorderStyle = BorderStyle.FixedSingle
            };

            txtTimKhach = new TextBox
            {
                Font = FontNormal,
                ForeColor = MainText,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Tìm theo tên, mã hoặc số điện thoại..."
            };

            txtTimKhach.TextChanged += (s, e) =>
            {
                RenderDanhSachKhach();
            };

            btnTatCa = TaoNutLoc("Tất cả");
            btnKhachMoi = TaoNutLoc("Khách mới");
            btnKhachCu = TaoNutLoc("Khách cũ");

            btnTatCa.Click += (s, e) =>
                ChonLoaiKhach("Tất cả");

            btnKhachMoi.Click += (s, e) =>
                ChonLoaiKhach("Khách mới");

            btnKhachCu.Click += (s, e) =>
                ChonLoaiKhach("Khách cũ");

            pnlFilter.Controls.AddRange(new Control[]
            {
                txtTimKhach,
                btnTatCa,
                btnKhachMoi,
                btnKhachCu
            });

            // ---------------- BẢNG KHÁCH HÀNG ----------------

            pnlTable = new Panel
            {
                BackColor = BgCard,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblTableTitle = new Label
            {
                Text = "Danh sách khách hàng",
                Font = FontHeading,
                ForeColor = MainText,
                AutoSize = true
            };

            lblSoLuong = new Label
            {
                Text = "0 khách hàng",
                Font = FontSmall,
                ForeColor = SubText,
                AutoSize = true
            };

            dgvKhachHang = new DataGridView
            {
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                GridColor = BorderColor,

                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,

                ReadOnly = true,
                MultiSelect = false,

                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,

                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,

                RowTemplate = { Height = 48 },
                Font = FontNormal,

                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 42,
                ScrollBars = ScrollBars.Both
            };

            dgvKhachHang.DefaultCellStyle.BackColor = Color.White;
            dgvKhachHang.DefaultCellStyle.ForeColor = MainText;
            dgvKhachHang.DefaultCellStyle.SelectionBackColor =
                SelectionPinkBg;
            dgvKhachHang.DefaultCellStyle.SelectionForeColor =
                SelectionPinkText;
            dgvKhachHang.DefaultCellStyle.Font = FontNormal;
            dgvKhachHang.DefaultCellStyle.Padding =
                new Padding(8, 0, 8, 0);

            dgvKhachHang.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(253, 251, 247);

            dgvKhachHang.ColumnHeadersDefaultCellStyle.BackColor =
                BgHeader;
            dgvKhachHang.ColumnHeadersDefaultCellStyle.ForeColor =
                MainText;
            dgvKhachHang.ColumnHeadersDefaultCellStyle.Font =
                FontBold;
            dgvKhachHang.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                BgHeader;
            dgvKhachHang.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                MainText;

            dgvKhachHang.CellDoubleClick +=
                DgvKhachHang_CellDoubleClick;

            TaoCotBang();

            pnlTable.Controls.AddRange(new Control[]
            {
                lblTableTitle,
                lblSoLuong,
                dgvKhachHang
            });

            Controls.AddRange(new Control[]
            {
                pnlHeader,
                pnlStats,
                pnlFilter,
                pnlTable
            });

            Resize += (s, e) => LayoutResponsive();

            LayoutResponsive();

            CapNhatNutHang();
        }

        // =========================================================
        // 4. THẺ THỐNG KÊ
        // =========================================================

        private Label TaoGiaTriThongKe()
        {
            return new Label
            {
                Text = "0",
                Font = new Font("Segoe UI", 23, FontStyle.Bold),
                ForeColor = MainText,
                AutoSize = true
            };
        }

        private Panel TaoTheThongKe(
            string title,
            Label value,
            Color color,
            string description)
        {
            var card = new Panel
            {
                BackColor = BgCard,
                BorderStyle = BorderStyle.FixedSingle
            };

            var pnlColor = new Panel
            {
                BackColor = color,
                Size = new Size(5, 60),
                Location = new Point(0, 20)
            };

            var lblName = new Label
            {
                Text = title,
                Location = new Point(22, 17),
                AutoSize = true,
                Font = FontNormal,
                ForeColor = SubText
            };

            value.Location = new Point(20, 42);

            var lblDescription = new Label
            {
                Text = description,
                Location = new Point(22, 91),
                AutoSize = true,
                Font = FontSmall,
                ForeColor = SubText
            };

            card.Controls.AddRange(new Control[]
            {
                pnlColor,
                lblName,
                value,
                lblDescription
            });

            return card;
        }

        // =========================================================
        // 5. NÚT LỌC
        // =========================================================

        private Button TaoNutLoc(string text)
        {
            var button = new Button
            {
                Text = text,
                Size = new Size(105, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = BgHeader,
                ForeColor = MainText,
                Font = FontBold,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };

            button.FlatAppearance.BorderSize = 0;

            return button;
        }

        private void ChonLoaiKhach(string loai)
        {
            _loaiKhach = loai;

            CapNhatNutHang();
            RenderDanhSachKhach();
        }

        // Chỉ khai báo CapNhatNutHang tại file này.
        private void CapNhatNutHang()
        {
            if (btnTatCa == null ||
                btnKhachMoi == null ||
                btnKhachCu == null)
                return;

            DatTrangThaiNut(
                btnTatCa,
                _loaiKhach == "Tất cả");

            DatTrangThaiNut(
                btnKhachMoi,
                _loaiKhach == "Khách mới");

            DatTrangThaiNut(
                btnKhachCu,
                _loaiKhach == "Khách cũ");
        }

        private void DatTrangThaiNut(
            Button button,
            bool active)
        {
            button.BackColor =
                active ? AccentGold : BgHeader;

            button.ForeColor =
                active ? Color.White : MainText;
        }

        // =========================================================
        // 6. CỘT BẢNG
        // =========================================================

        private void TaoCotBang()
        {
            dgvKhachHang.Columns.Clear();

            dgvKhachHang.Columns.Add("MaKH", "Mã khách");
            dgvKhachHang.Columns.Add("HoTen", "Họ và tên");
            dgvKhachHang.Columns.Add("SoDienThoai", "Số điện thoại");
            dgvKhachHang.Columns.Add("LoaiKhach", "Phân loại");
            dgvKhachHang.Columns.Add("SoDon", "Số đơn");
            dgvKhachHang.Columns.Add("TongChiTieu", "Tổng chi tiêu");
            dgvKhachHang.Columns.Add("DiaChi", "Địa chỉ");

            dgvKhachHang.Columns["MaKH"]!.FillWeight = 65;
            dgvKhachHang.Columns["HoTen"]!.FillWeight = 120;
            dgvKhachHang.Columns["SoDienThoai"]!.FillWeight = 100;
            dgvKhachHang.Columns["LoaiKhach"]!.FillWeight = 85;
            dgvKhachHang.Columns["SoDon"]!.FillWeight = 55;
            dgvKhachHang.Columns["TongChiTieu"]!.FillWeight = 100;
            dgvKhachHang.Columns["DiaChi"]!.FillWeight = 130;

            dgvKhachHang.Columns["SoDon"]!.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
        }

        // =========================================================
        // 7. RESPONSIVE
        // =========================================================

        private void LayoutResponsive()
        {
            if (pnlHeader == null ||
                pnlStats == null ||
                pnlFilter == null ||
                pnlTable == null)
                return;

            int width = ClientSize.Width;
            int height = ClientSize.Height;

            if (width <= 0 || height <= 0)
                return;

            int margin = 22;
            int contentWidth = Math.Max(100, width - margin * 2);

            pnlHeader.SetBounds(
                margin, 12, contentWidth, 76);

            lblTitle.Location = new Point(0, 0);
            lblSubtitle.Location = new Point(2, 42);

            btnThemKhach.Location = new Point(
                Math.Max(0, contentWidth - btnThemKhach.Width),
                16);

            pnlStats.SetBounds(
                margin, 98, contentWidth, 124);

            int gap = 14;
            int cardWidth = Math.Max(
                100,
                (contentWidth - gap * 2) / 3);

            for (int i = 0; i < pnlStats.Controls.Count; i++)
            {
                pnlStats.Controls[i].SetBounds(
                    i * (cardWidth + gap),
                    0,
                    cardWidth,
                    120);
            }

            pnlFilter.SetBounds(
                margin, 235, contentWidth, 65);

            int searchWidth = Math.Min(
                350,
                Math.Max(180, contentWidth / 3));

            txtTimKhach.SetBounds(
                14, 15, searchWidth, 32);

            int filterX = Math.Min(
                contentWidth - 330,
                txtTimKhach.Right + 20);

            btnTatCa.Location =
                new Point(filterX, 14);

            btnKhachMoi.Location =
                new Point(filterX + 112, 14);

            btnKhachCu.Location =
                new Point(filterX + 224, 14);

            pnlTable.SetBounds(
                margin,
                312,
                contentWidth,
                Math.Max(180, height - 328));

            if (pnlTable.Controls.Count >= 3)
            {
                pnlTable.Controls[0].Location =
                    new Point(18, 15);

                pnlTable.Controls[1].Location =
                    new Point(contentWidth - 140, 18);

                dgvKhachHang.SetBounds(
                    14,
                    48,
                    Math.Max(100, contentWidth - 30),
                    Math.Max(100, pnlTable.Height - 62));
            }
        }

        // =========================================================
        // 8. MỞ LỊCH SỬ MUA HÀNG
        // =========================================================

        private void DgvKhachHang_CellDoubleClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvKhachHang.Rows[e.RowIndex].Tag
                is not KhachHangItem kh)
                return;

            using var popup =
                new LichSuMuaPopupForm(kh, _bll);

            popup.ShowDialog(FindForm());
        }

        // =========================================================
        // 9. POPUP LỊCH SỬ MUA
        // =========================================================

        private sealed class LichSuMuaPopupForm : Form
        {
            private readonly KhachHangItem _khachHang;
            private readonly KhachHangBLL _bll;

            private TextBox txtNote = null!;
            private DataGridView dgvHistory = null!;

            public LichSuMuaPopupForm(
                KhachHangItem kh,
                KhachHangBLL bll)
            {
                _khachHang = kh;
                _bll = bll;

                Text = "Lịch sử mua hàng";

                Size = new Size(720, 590);
                MinimumSize = new Size(650, 520);

                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.Sizable;

                BackColor = BgPage;
                Font = FontNormal;

                KhoiTaoGiaoDien();
                NapLichSuMua();
            }

            private void KhoiTaoGiaoDien()
            {
                var lblTitle = new Label
                {
                    Text = "Lịch sử mua hàng",
                    Location = new Point(20, 16),
                    Size = new Size(350, 30),
                    Font = FontTitle,
                    ForeColor = MainText
                };

                var txtInfo = new TextBox
                {
                    Location = new Point(20, 55),
                    Size = new Size(660, 75),
                    Multiline = true,
                    ReadOnly = true,
                    BackColor = Color.White,
                    ForeColor = MainText,
                    Font = FontNormal,
                    BorderStyle = BorderStyle.FixedSingle,
                    Text =
                        $"Mã khách hàng: {_khachHang.MaKH}" +
                        Environment.NewLine +
                        $"Họ tên: {_khachHang.HoTen}" +
                        Environment.NewLine +
                        $"Điện thoại: {_khachHang.SoDienThoai}"
                };

                var lblNote = new Label
                {
                    Text = "Ghi chú khách hàng",
                    Location = new Point(20, 143),
                    Size = new Size(200, 22),
                    Font = FontBold,
                    ForeColor = MainText
                };

                txtNote = new TextBox
                {
                    Location = new Point(20, 168),
                    Size = new Size(660, 60),
                    Multiline = true,
                    ScrollBars = ScrollBars.Vertical,
                    BackColor = Color.White,
                    ForeColor = MainText,
                    Font = FontNormal,
                    Text = _khachHang.QuickNote
                };

                txtNote.TextChanged += TxtNote_TextChanged;

                dgvHistory = new DataGridView
                {
                    Location = new Point(20, 248),
                    Size = new Size(660, 250),

                    BackgroundColor = Color.White,
                    BorderStyle = BorderStyle.None,
                    GridColor = BorderColor,

                    RowHeadersVisible = false,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    AllowUserToResizeRows = false,

                    ReadOnly = true,
                    MultiSelect = false,

                    SelectionMode =
                        DataGridViewSelectionMode.FullRowSelect,

                    AutoSizeColumnsMode =
                        DataGridViewAutoSizeColumnsMode.Fill,

                    RowTemplate = { Height = 38 },
                    Font = FontNormal,

                    EnableHeadersVisualStyles = false,
                    ColumnHeadersHeight = 38
                };

                dgvHistory.DefaultCellStyle.BackColor = Color.White;
                dgvHistory.DefaultCellStyle.ForeColor = MainText;
                dgvHistory.DefaultCellStyle.SelectionBackColor =
                    SelectionPinkBg;
                dgvHistory.DefaultCellStyle.SelectionForeColor =
                    SelectionPinkText;

                dgvHistory.ColumnHeadersDefaultCellStyle.BackColor =
                    BgHeader;
                dgvHistory.ColumnHeadersDefaultCellStyle.ForeColor =
                    MainText;
                dgvHistory.ColumnHeadersDefaultCellStyle.Font =
                    FontBold;

                dgvHistory.Columns.Add("MaDon", "Mã đơn");
                dgvHistory.Columns.Add("NgayDat", "Ngày đặt");
                dgvHistory.Columns.Add("SanPham", "Sản phẩm");
                dgvHistory.Columns.Add("TongTien", "Tổng tiền");
                dgvHistory.Columns.Add("TrangThai", "Trạng thái");

                var btnDong = new Button
                {
                    Text = "Đóng",
                    Size = new Size(100, 36),
                    BackColor = AccentGreen,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = FontBold,
                    Cursor = Cursors.Hand
                };

                btnDong.FlatAppearance.BorderSize = 0;
                btnDong.Click += (s, e) => Close();

                Controls.AddRange(new Control[]
                {
                    lblTitle,
                    txtInfo,
                    lblNote,
                    txtNote,
                    dgvHistory,
                    btnDong
                });

                btnDong.Anchor =
                    AnchorStyles.Bottom | AnchorStyles.Right;

                btnDong.Location = new Point(
                    ClientSize.Width - 120,
                    ClientSize.Height - 52);

                dgvHistory.Anchor =
                    AnchorStyles.Top |
                    AnchorStyles.Bottom |
                    AnchorStyles.Left |
                    AnchorStyles.Right;

                txtNote.Anchor =
                    AnchorStyles.Top |
                    AnchorStyles.Left |
                    AnchorStyles.Right;

                txtInfo.Anchor =
                    AnchorStyles.Top |
                    AnchorStyles.Left |
                    AnchorStyles.Right;
            }

            private void NapLichSuMua()
            {
                dgvHistory.Rows.Clear();

                if (_khachHang.LichSuMua == null)
                    return;

                foreach (var item in _khachHang.LichSuMua)
                {
                    dgvHistory.Rows.Add(
                        item.MaDon,
                        item.NgayDat,
                        item.SanPhamDaMua,
                        item.TongTien.ToString("#,##0") + " đ",
                        item.TrangThai);
                }
            }

            private void TxtNote_TextChanged(
                object? sender,
                EventArgs e)
            {
                _khachHang.QuickNote = txtNote.Text;

                _bll.LuuQuickNote(
                    _khachHang.MaKH,
                    txtNote.Text);
            }
        }
    }
}
