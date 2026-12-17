using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using FloristStudio.SharedUI.Design;
using QuanLiCuaHangHoa.BLL;

namespace QuanLiCuaHangHoa.GUI.KhachHang
{
    public partial class UcKhachHang : BasePage
    {
        private static readonly Color BgOuterCard = Color.FromArgb(245, 243, 232);
        private static readonly Color AccentGreen = Color.FromArgb(118, 158, 102);
        private static readonly Color AccentGold = Color.FromArgb(242, 198, 65);
        private static readonly Color AccentVipPeach = Color.FromArgb(236, 178, 128);
        private static readonly Color AccentEditCoral = Color.FromArgb(228, 134, 128);
        private static readonly Color SelectionPinkBg = Color.FromArgb(252, 228, 232);
        private static readonly Color SelectionPinkText = Color.FromArgb(85, 38, 48);
        private static readonly Color HeaderBg = Color.FromArgb(245, 241, 232);

        private readonly KhachHangBLL _bll = new KhachHangBLL();
        private string _locHang = "Tất cả";

        private Panel pnlMain = null!;
        private Panel cardTong = null!;
        private Panel cardVip = null!;
        private Panel cardPos = null!;
        private Panel pnlListCard = null!;

        private Label lblTitleTong = null!;
        private Label lblTongKhach = null!;
        private Label lblTitleVip = null!;
        private Label lblKhachVip = null!;
        private Label lblTitlePos = null!;
        private Label lblValPos = null!;

        private Label lblTitleList = null!;
        private TextBox txtTimKhach = null!;
        private Button btnThemKhach = null!;
        private DataGridView dgvKhachHang = null!;

        private readonly Dictionary<string, Button> _hangFilterButtons = new Dictionary<string, Button>();

        public UcKhachHang()
        {
            BuildUI();
            CapNhatThongKe();
            RenderDanhSachKhach();
        }

        private void BuildUI()
        {
            AutoScroll = true;
            Padding = new Padding(12);

            pnlMain = new Panel
            {
                BackColor = BgOuterCard
            };

            cardTong = CreateStatCard("Tổng khách hàng :", "128", AccentGreen, out lblTitleTong, out lblTongKhach);
            cardVip = CreateStatCard("Khách hàng thân thiết / VIP :", "34", AccentGreen, out lblTitleVip, out lblKhachVip);
            cardPos = CreateStatCard("Tự động lưu từ Pos :", "", Color.Black, out lblTitlePos, out lblValPos);
            pnlMain.Controls.AddRange(new Control[] { cardTong, cardVip, cardPos });

            pnlListCard = new Panel
            {
                BackColor = Color.White,
                Padding = new Padding(14)
            };

            lblTitleList = new Label
            {
                Text = "Danh sách khách hàng :",
                Height = 28,
                Font = new Font(Font.FontFamily, 12F, FontStyle.Bold)
            };

            txtTimKhach = new TextBox
            {
                Height = 28,
                PlaceholderText = "Tìm khách hàng SĐT)..."
            };
            txtTimKhach.TextChanged += (s, e) => RenderDanhSachKhach();

            foreach (var hang in new[] { "Tất cả", "Thường", "VIP" })
            {
                var btnHang = new Button
                {
                    Text = hang,
                    Height = 30,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font(Font.FontFamily, 8.8F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnHang.FlatAppearance.BorderSize = 0;
                btnHang.Click += (s, e) =>
                {
                    _locHang = hang;
                    CapNhatNutHang();
                    RenderDanhSachKhach();
                };
                _hangFilterButtons[hang] = btnHang;
                pnlListCard.Controls.Add(btnHang);
            }
            CapNhatNutHang();

            btnThemKhach = new Button
            {
                Text = "+ Thêm khách hàng",
                Height = 34,
                BackColor = AccentGold,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                Font = new Font(Font.FontFamily, 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnThemKhach.FlatAppearance.BorderSize = 0;
            btnThemKhach.Click += BtnThemKhach_Click;

            dgvKhachHang = new DataGridView
            {
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowTemplate = { Height = 48 }
            };
            dgvKhachHang.DefaultCellStyle.SelectionBackColor = SelectionPinkBg;
            dgvKhachHang.DefaultCellStyle.SelectionForeColor = SelectionPinkText;

            dgvKhachHang.EnableHeadersVisualStyles = false;
            dgvKhachHang.ColumnHeadersDefaultCellStyle.BackColor = HeaderBg;
            dgvKhachHang.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvKhachHang.ColumnHeadersDefaultCellStyle.SelectionBackColor = HeaderBg;
            dgvKhachHang.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.Black;
            dgvKhachHang.ColumnHeadersDefaultCellStyle.Font = new Font(Font.FontFamily, 8.8F, FontStyle.Bold);
            dgvKhachHang.ColumnHeadersHeight = 36;

            dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaKH", HeaderText = "Mã KH", FillWeight = 65 });
            dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn { Name = "HoTen", HeaderText = "Họ tên", FillWeight = 135 });
            dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn { Name = "SDT", HeaderText = "Số điện thoại", FillWeight = 115 });
            dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn { Name = "Hang", HeaderText = "Hạng", FillWeight = 70 });
            dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn { Name = "SoDon", HeaderText = "Số đơn", FillWeight = 65 });
            dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn { Name = "TongChiTieu", HeaderText = "Tổng chi tiêu", FillWeight = 105 });
            dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn { Name = "GhiChu", HeaderText = "Ghi chú / Địa chỉ mặc định", FillWeight = 165 });
            dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn { Name = "ThaoTac", HeaderText = "Thao tác", FillWeight = 165 });

            dgvKhachHang.CellPainting += DgvKhachHang_CellPainting;
            dgvKhachHang.CellClick += DgvKhachHang_CellClick;

            pnlListCard.Controls.AddRange(new Control[] { lblTitleList, txtTimKhach, btnThemKhach, dgvKhachHang });
            pnlMain.Controls.Add(pnlListCard);
            Controls.Add(pnlMain);

            Resize += (s, e) => LayoutResponsive();
            LayoutResponsive();
        }

        private void LayoutResponsive()
        {
            if (pnlMain == null || pnlListCard == null) return;

            int pad = 12;
            int mainW = Math.Max(780, ClientSize.Width - pad * 2);
            int mainH = Math.Max(560, ClientSize.Height - pad * 2);

            pnlMain.SetBounds(pad, pad, mainW, mainH);
            RoundControl(pnlMain, 18);

            int innerMargin = 20;
            int gap = 16;
            int statsAreaW = mainW - innerMargin * 2;
            int cardTongW = Math.Max(155, (int)(statsAreaW * 0.22));
            int cardVipW = Math.Max(210, (int)(statsAreaW * 0.32));
            int cardPosW = Math.Max(150, statsAreaW - cardTongW - cardVipW - gap * 2);
            int cardH = 88;

            cardTong.SetBounds(innerMargin, 18, cardTongW, cardH);
            cardVip.SetBounds(innerMargin + cardTongW + gap, 18, cardVipW, cardH);
            cardPos.SetBounds(innerMargin + cardTongW + gap + cardVipW + gap, 18, cardPosW, cardH);

            LayoutStatCard(cardTong, lblTitleTong, lblTongKhach, cardTongW, cardH);
            LayoutStatCard(cardVip, lblTitleVip, lblKhachVip, cardVipW, cardH);
            LayoutStatCard(cardPos, lblTitlePos, lblValPos, cardPosW, cardH);

            int listTop = 18 + cardH + 14;
            int listH = Math.Max(380, mainH - listTop - 18);
            pnlListCard.SetBounds(innerMargin, listTop, statsAreaW, listH);
            RoundControl(pnlListCard, 18);

            int cardInnerW = Math.Max(520, statsAreaW - 32);
            lblTitleList.SetBounds(16, 14, Math.Min(320, cardInnerW), 28);

            int rowY = 50;
            int addBtnW = 150;
            int addBtnX = 16 + cardInnerW - addBtnW;
            btnThemKhach.SetBounds(addBtnX, rowY, addBtnW, 34);

            int filterGroupW = 76 + 8 + 72 + 8 + 72;
            int filterStartX = Math.Max(195, addBtnX - filterGroupW - 18);
            int searchW = Math.Max(140, filterStartX - 16 - 12);

            txtTimKhach.SetBounds(16, rowY + 3, searchW, 28);

            int fx = filterStartX;
            if (_hangFilterButtons.TryGetValue("Tất cả", out var bAll))
            {
                bAll.SetBounds(fx, rowY + 2, 76, 30);
                fx += 84;
            }
            if (_hangFilterButtons.TryGetValue("Thường", out var bNormal))
            {
                bNormal.SetBounds(fx, rowY + 2, 72, 30);
                fx += 80;
            }
            if (_hangFilterButtons.TryGetValue("VIP", out var bVip))
            {
                bVip.SetBounds(fx, rowY + 2, 72, 30);
            }

            int gridTop = 98;
            int gridH = Math.Max(240, listH - gridTop - 14);
            dgvKhachHang.SetBounds(16, gridTop, cardInnerW, gridH);
        }

        private static void LayoutStatCard(Panel card, Label title, Label val, int w, int h)
        {
            title.SetBounds(8, 10, Math.Max(40, w - 16), 22);
            val.SetBounds(8, 36, Math.Max(40, w - 16), Math.Max(28, h - 44));
            RoundControl(card, 14);
        }

        private Panel CreateStatCard(string titleText, string valueText, Color valueColor, out Label titleLabel, out Label valueLabel)
        {
            var card = new Panel
            {
                BackColor = Color.White
            };

            titleLabel = new Label
            {
                Text = titleText,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font(Font.FontFamily, 8.8F, FontStyle.Bold)
            };

            valueLabel = new Label
            {
                Text = valueText,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = valueColor,
                Font = new Font(Font.FontFamily, 16F, FontStyle.Bold)
            };

            card.Controls.AddRange(new Control[] { titleLabel, valueLabel });
            return card;
        }

        private void CapNhatNutHang()
        {
            foreach (var pair in _hangFilterButtons)
            {
                bool active = pair.Key == _locHang;
                if (pair.Key == "Tất cả")
                {
                    pair.Value.BackColor = active ? AccentGreen : Color.FromArgb(238, 238, 238);
                    pair.Value.ForeColor = active ? Color.White : Color.Black;
                }
                else if (pair.Key == "VIP")
                {
                    pair.Value.BackColor = active ? AccentVipPeach : Color.FromArgb(248, 224, 198);
                    pair.Value.ForeColor = Color.White;
                }
                else
                {
                    pair.Value.BackColor = active ? Color.FromArgb(225, 225, 225) : Color.White;
                    pair.Value.ForeColor = Color.Black;
                }
            }
        }

        private void CapNhatThongKe()
        {
            var (tongKhach, khachVip) = _bll.LayThongKe();
            lblTongKhach.Text = tongKhach.ToString();
            lblKhachVip.Text = khachVip.ToString();
        }

        private void RenderDanhSachKhach()
        {
            dgvKhachHang.Rows.Clear();
            foreach (var kh in _bll.LocKhachHang(_locHang, txtTimKhach.Text))
            {
                int rowIndex = dgvKhachHang.Rows.Add(
                    kh.MaKH,
                    kh.HoTen,
                    kh.SoDienThoai,
                    kh.Hang,
                    kh.SoDon,
                    FormatTien(kh.TongChiTieu),
                    kh.GhiChuDiaChi,
                    ""
                );
                dgvKhachHang.Rows[rowIndex].Tag = kh;
            }
        }

        private void DgvKhachHang_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string colName = dgvKhachHang.Columns[e.ColumnIndex].Name;
            if (colName == "Hang")
            {
                e.PaintBackground(e.CellBounds, true);
                string hang = e.FormattedValue?.ToString() ?? "Thường";
                Color badgeBg = hang == "VIP" ? Color.FromArgb(245, 228, 196) : Color.FromArgb(238, 240, 242);
                Color badgeFg = hang == "VIP" ? Color.FromArgb(170, 110, 35) : Color.DimGray;

                var rect = new Rectangle(e.CellBounds.X + 8, e.CellBounds.Y + 11, e.CellBounds.Width - 16, e.CellBounds.Height - 22);
                using (var brush = new SolidBrush(badgeBg))
                {
                    e.Graphics!.FillRectangle(brush, rect);
                }
                TextRenderer.DrawText(e.Graphics!, hang, new Font(Font.FontFamily, 8F, FontStyle.Bold), rect, badgeFg,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                e.Handled = true;
            }
            else if (colName == "ThaoTac")
            {
                e.PaintBackground(e.CellBounds, true);
                int gap = 6;
                int btnHistoryW = Math.Max(68, (e.CellBounds.Width - gap * 3) * 58 / 100);
                int btnEditW = Math.Max(46, e.CellBounds.Width - btnHistoryW - gap * 3);
                int btnH = 26;
                int topY = e.CellBounds.Y + (e.CellBounds.Height - btnH) / 2;

                var rectHistory = new Rectangle(e.CellBounds.X + gap, topY, btnHistoryW, btnH);
                var rectEdit = new Rectangle(rectHistory.Right + gap, topY, btnEditW, btnH);

                using (var b1 = new SolidBrush(AccentGreen))
                using (var b2 = new SolidBrush(AccentEditCoral))
                {
                    e.Graphics!.FillRectangle(b1, rectHistory);
                    e.Graphics!.FillRectangle(b2, rectEdit);
                }

                TextRenderer.DrawText(e.Graphics!, "Lịch sử mua", new Font(Font.FontFamily, 7.8F, FontStyle.Bold), rectHistory, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                TextRenderer.DrawText(e.Graphics!, "Sửa", new Font(Font.FontFamily, 7.8F, FontStyle.Bold), rectEdit, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                e.Handled = true;
            }
        }

        private void DgvKhachHang_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var kh = dgvKhachHang.Rows[e.RowIndex].Tag as KhachHangItem;
            if (kh == null) return;

            if (dgvKhachHang.Columns[e.ColumnIndex].Name == "ThaoTac")
            {
                var cellRect = dgvKhachHang.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
                var clickPoint = dgvKhachHang.PointToClient(Cursor.Position);
                int relativeX = clickPoint.X - cellRect.X;
                int splitX = (int)(cellRect.Width * 0.62);

                if (relativeX <= splitX)
                {
                    using var popup = new LichSuMuaPopupForm(kh, _bll);
                    popup.ShowDialog(FindForm());
                }
                else
                {
                    string hangMoi = _bll.DoiHangKhach(kh);
                    CapNhatThongKe();
                    RenderDanhSachKhach();
                    MessageBox.Show($"Đã cập nhật hạng của {kh.HoTen} thành {hangMoi}.", "Cập nhật khách hàng");
                }
            }
        }

        private void BtnThemKhach_Click(object? sender, EventArgs e)
        {
            _bll.ThemKhachHangNhanh();
            CapNhatThongKe();
            RenderDanhSachKhach();
        }

        private static string FormatTien(decimal soTien)
        {
            return string.Format(new CultureInfo("vi-VN"), "{0:N0}đ", soTien);
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            // 
            // UcKhachHang
            // 
            Name = "UcKhachHang";
            Size = new Size(1426, 573);
            ResumeLayout(false);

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

        private sealed class LichSuMuaPopupForm : Form
        {
            public LichSuMuaPopupForm(KhachHangItem kh, KhachHangBLL bll)
            {
                Text = $"Lịch sử mua - {kh.HoTen}";
                Size = new Size(460, 560);
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                BackColor = BgOuterCard;

                var lblTitle = new Label
                {
                    Text = "Lịch sử mua :",
                    Location = new Point(18, 14),
                    Size = new Size(220, 26),
                    Font = new Font(Font.FontFamily, 11.5F, FontStyle.Bold)
                };

                var txtInfo = new TextBox
                {
                    Location = new Point(18, 46),
                    Size = new Size(408, 76),
                    Multiline = true,
                    ReadOnly = true,
                    BackColor = Color.White,
                    Text = $"{kh.HoTen} - {kh.SoDienThoai} ({kh.Hang}){Environment.NewLine}{kh.GhiChuDiaChi}"
                };

                var txtNote = new TextBox
                {
                    Location = new Point(18, 132),
                    Size = new Size(408, 62),
                    Multiline = true,
                    BackColor = Color.White,
                    PlaceholderText = "Quick note ( thói quen đặt hàng)",
                    Text = kh.QuickNote
                };
                txtNote.TextChanged += (s, e) => bll.LuuQuickNote(kh, txtNote.Text);

                var dgvHistory = new DataGridView
                {
                    Location = new Point(18, 206),
                    Size = new Size(408, 250),
                    BackgroundColor = Color.White,
                    BorderStyle = BorderStyle.None,
                    RowHeadersVisible = false,
                    AllowUserToAddRows = false,
                    ReadOnly = true,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    RowTemplate = { Height = 36 }
                };
                dgvHistory.DefaultCellStyle.SelectionBackColor = SelectionPinkBg;
                dgvHistory.DefaultCellStyle.SelectionForeColor = SelectionPinkText;
                dgvHistory.Columns.Add("MaDon", "Mã đơn");
                dgvHistory.Columns.Add("NgayDat", "Ngày đặt");
                dgvHistory.Columns.Add("SanPham", "Sản phẩm đã mua");
                dgvHistory.Columns.Add("TongTien", "Tổng tiền");
                dgvHistory.Columns.Add("TrangThai", "Trạng thái");

                foreach (var ls in kh.LichSuMua)
                {
                    dgvHistory.Rows.Add(ls.MaDon, ls.NgayDat, ls.SanPhamDaMua, FormatTien(ls.TongTien), ls.TrangThai);
                }

                var btnDong = new Button
                {
                    Text = "Đóng",
                    Location = new Point(336, 470),
                    Size = new Size(90, 34),
                    BackColor = AccentGreen,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font(Font.FontFamily, 9F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnDong.FlatAppearance.BorderSize = 0;
                btnDong.Click += (s, e) => Close();

                Controls.AddRange(new Control[] { lblTitle, txtInfo, txtNote, dgvHistory, btnDong });
            }
        }
    }
}