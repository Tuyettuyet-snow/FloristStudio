#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using FloristStudio.SharedUI.Design;
using QuanLiCuaHangHoa.BLL;

namespace QuanLiCuaHangHoa.GUI
{
    partial class HomePage
    {
      
        private const int HeaderHeight = 52;
        private const int KpiRowHeight = 118;
        private const int Gap = 16;
        private const string FlowerFile = "kpi_flower.png";    
        private static class Look
        {
            public static readonly Color Card = Color.FromArgb(247, 243, 232);
            public static readonly Color Border = Color.FromArgb(228, 219, 202);
            public static readonly Color Line = Color.FromArgb(215, 207, 192);
            public static readonly Color Muted = Color.FromArgb(120, 112, 98);
            public static readonly Color GridDash = Color.FromArgb(214, 206, 190);
            public static readonly Color BaseLine = Color.FromArgb(185, 176, 158);
            public static readonly Color RevenueDark = Color.FromArgb(204, 152, 44);
            public static readonly Color RevenueLight = Color.FromArgb(232, 195, 110);
            public static readonly Color RevenueLegend = Color.FromArgb(201, 150, 44);
            public static readonly Color ProfitDark = Color.FromArgb(244, 234, 152);
            public static readonly Color ProfitLight = Color.FromArgb(250, 245, 198);
            public static readonly Color ProfitBorder = Color.FromArgb(215, 202, 122);
            public static readonly Color ProfitLegend = Color.FromArgb(236, 224, 130);
            public static readonly Color RankBg = Color.FromArgb(247, 232, 128);
            public static readonly Color ImageBg = Color.FromArgb(232, 225, 210);
            public static readonly Color TooltipBg = Color.FromArgb(245, 58, 48, 36);
            public static readonly Color TooltipBorder = Color.FromArgb(215, 175, 85);
            public static readonly Color TooltipGold = Color.FromArgb(250, 224, 140);
            public static readonly Color UpBg = Color.FromArgb(182, 235, 178), UpFg = Color.FromArgb(34, 92, 42);
            public static readonly Color DownBg = Color.FromArgb(246, 182, 170), DownFg = Color.FromArgb(150, 40, 30);
            public static readonly Color FlatBg = Color.FromArgb(226, 222, 212), FlatFg = Color.FromArgb(90, 82, 70);

            public static readonly Font Tab = new("Segoe UI", 9.5F, FontStyle.Bold);
            public static readonly Font KpiTitle = new("Segoe UI", 10.5F, FontStyle.Bold);
            public static readonly Font KpiValue = new("Segoe UI", 15F, FontStyle.Bold);
            public static readonly Font Badge = new("Segoe UI", 8.5F, FontStyle.Bold);
            public static readonly Font Heading = new("Segoe UI", 13.5F, FontStyle.Bold);
            public static readonly Font Legend = new("Segoe UI", 9.5F, FontStyle.Bold);
            public static readonly Font Axis = new("Segoe UI", 8.5F);
            public static readonly Font AxisBold = new("Segoe UI", 8.5F, FontStyle.Bold);
            public static readonly Font BarValue = new("Segoe UI", 7.8F, FontStyle.Bold);
            public static readonly Font Row = new("Segoe UI", 10F, FontStyle.Bold);
        }
        private readonly Dictionary<StatPeriod, Button> _periodButtons = new();
        private readonly List<KpiCard> _kpiCards = new();
        private AvatarBox _avatar = null!;
        private StatsChart _chart = null!;
        private TopProductsCard _topProducts = null!;
        private Image? _flowerImage;
        private ToolTip? _toolTip;
        private void BuildUi()
        {
            SuspendLayout();
            BackColor = AppTheme.MainContentBg;
            Padding = new Padding(Dp(24), Dp(16), Dp(24), Dp(18));
            DoubleBuffered = true;

            _flowerImage = AppTheme.LoadImageFromFile(FlowerFile);
            var root = Grid("100%", $"{HeaderHeight},{KpiRowHeight},100%");
            root.Controls.Add(BuildHeader(), 0, 0);
            root.Controls.Add(BuildKpiRow(), 0, 1);
            root.Controls.Add(BuildBottomRow(), 0, 2);
            Controls.Add(root);
            ResumeLayout(true);
        }

        private Control BuildHeader()
        {
            var header = Grid("100%,100,100,100,60", "100%");
            int col = 1;
            foreach (var (period, text) in new[] { (StatPeriod.Day, "Hôm nay"), (StatPeriod.Week, "Tuần này"), (StatPeriod.Month, "Tháng này") })
            {
                var b = new Button
                {
                    Text = text,
                    Dock = DockStyle.Fill,
                    Margin = new Padding(0, Dp(9), Dp(10), Dp(9)),
                    FlatStyle = FlatStyle.Flat,
                    Font = Look.Tab,
                    Cursor = Cursors.Hand,
                    UseMnemonic = false,
                    UseVisualStyleBackColor = false,
                    TabStop = false
                };
                b.FlatAppearance.BorderSize = 0;
                Round(b, 999);                                   
                _periodButtons[period] = b;
                header.Controls.Add(b, col++, 0);
            }

            _avatar = new AvatarBox { Dock = DockStyle.Fill, Margin = new Padding(Dp(8), Dp(2), 0, Dp(2)), Cursor = Cursors.Hand };
            _toolTip = new ToolTip();
            _toolTip.SetToolTip(_avatar, "Xem Hồ sơ & Cài đặt");
            header.Controls.Add(_avatar, 4, 0);

            HighlightPeriod(StatPeriod.Day);
            return header;
        }

        private Control BuildKpiRow()
        {
            string[] titles = { "Doanh thu", "Lợi nhuận", "Đơn hàng", "Khách hàng mới" };
            var row = Grid("25%,25%,25%,25%", "100%");
            for (int i = 0; i < titles.Length; i++)
            {
                var card = new KpiCard(titles[i], _flowerImage)
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(0, 0, i < titles.Length - 1 ? Dp(Gap) : 0, Dp(8))
                };
                _kpiCards.Add(card);
                row.Controls.Add(card, i, 0);
            }
            return row;
        }

        private Control BuildBottomRow()
        {
            var row = Grid("70%,30%", "100%");
            _chart = new StatsChart { Dock = DockStyle.Fill, Margin = new Padding(0, 0, Dp(Gap), 0) };
            _topProducts = new TopProductsCard { Dock = DockStyle.Fill, Margin = Padding.Empty };
            row.Controls.Add(_chart, 0, 0);
            row.Controls.Add(_topProducts, 1, 0);
            return row;
        }

      
        private void HighlightPeriod(StatPeriod active)
        {
            foreach (var (period, b) in _periodButtons)
            {
                bool on = period == active;
                b.BackColor = on ? AppTheme.MenuActiveBg : AppTheme.MenuInactiveBg;
                b.ForeColor = on ? AppTheme.TextDark : Color.White;
                b.FlatAppearance.MouseOverBackColor = on ? AppTheme.MenuActiveBg : AppTheme.MenuHoverBg;
            }
        }

        /// <summary>CHỐNG NHẤP NHÁY
        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;      // WS_EX_COMPOSITED
                return cp;
            }
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _flowerImage?.Dispose();
                _toolTip?.Dispose();
            }
            base.Dispose(disposing);
        }

        // ----- Hàm dựng nhỏ -----

        private int Dp(int value) => LogicalToDeviceUnits(value);   

      
        private TableLayoutPanel Grid(string cols, string rows)
        {
            var table = new TableLayoutPanel { Dock = DockStyle.Fill, Margin = Padding.Empty, ColumnCount = cols.Split(',').Length, RowCount = rows.Split(',').Length };
            foreach (var c in cols.Split(','))
                table.ColumnStyles.Add(c.EndsWith('%') ? new ColumnStyle(SizeType.Percent, float.Parse(c.TrimEnd('%'), CultureInfo.InvariantCulture))
                                                       : new ColumnStyle(SizeType.Absolute, Dp(int.Parse(c))));
            foreach (var r in rows.Split(','))
                table.RowStyles.Add(r.EndsWith('%') ? new RowStyle(SizeType.Percent, float.Parse(r.TrimEnd('%'), CultureInfo.InvariantCulture))
                                                    : new RowStyle(SizeType.Absolute, Dp(int.Parse(r))));
            return table;
        }

        
        private static void Round(Control c, int radius)
        {
            c.SizeChanged += (_, _) => AppTheme.ApplyRoundedRegion(c, radius);
            AppTheme.ApplyRoundedRegion(c, radius);
        }

        private static Label MakeLabel(string text, Font font, Color color, ContentAlignment align) => new()
        {
            Text = text,
            Font = font,
            ForeColor = color,
            TextAlign = align,
            Dock = DockStyle.Fill,
            AutoSize = false,
            UseMnemonic = false,
            BackColor = Color.Transparent
        };

        private class CardPanel : Panel
        {
            public int Radius { get; init; } = 14;

            public CardPanel()
            {
                DoubleBuffered = true;
                ResizeRedraw = true;
                BackColor = Look.Card;
                Padding = new Padding(1);                     
            }

            protected override void OnSizeChanged(EventArgs e)
            {
                base.OnSizeChanged(e);
                if (Width > 0 && Height > 0) AppTheme.ApplyRoundedRegion(this, Radius);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                if (Width < 4 || Height < 4) return;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(Look.Border, 1.2F);
                using var path = AppTheme.CreateRoundPath(new Rectangle(0, 0, Width - 1, Height - 1), Radius);
                e.Graphics.DrawPath(pen, path);
            }
        }

        private sealed class KpiCard : CardPanel
        {
            private readonly Label _title, _value, _badge;
            private readonly Image? _flower;

            public KpiCard(string title, Image? flower)
            {
                _flower = flower;
                var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = Color.Transparent, Margin = Padding.Empty };
                table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                table.RowStyles.Add(new RowStyle(SizeType.Percent, 34));
                table.RowStyles.Add(new RowStyle(SizeType.Percent, 38));
                table.RowStyles.Add(new RowStyle(SizeType.Percent, 28));

                _title = MakeLabel(title, Look.KpiTitle, AppTheme.TextDark, ContentAlignment.BottomCenter);
                _value = MakeLabel("0", Look.KpiValue, AppTheme.TextDark, ContentAlignment.MiddleCenter);
                _badge = new Label
                {
                    Anchor = AnchorStyles.None,
                    AutoSize = false,
                    Size = new Size(LogicalToDeviceUnits(48), LogicalToDeviceUnits(20)),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = Look.Badge,
                    UseMnemonic = false
                };
                Round(_badge, 999);
                table.Controls.Add(_title, 0, 0);
                table.Controls.Add(_value, 0, 1);
                table.Controls.Add(_badge, 0, 2);
                Controls.Add(table);
                Show(new KpiItem(title, "0", "0%", Trend.Flat));
            }

            public void Show(KpiItem item)
            {
                _title.Text = item.Title;
                _value.Text = item.ValueText;
                _badge.Text = item.BadgeText;
                (_badge.BackColor, _badge.ForeColor) = item.Trend switch
                {
                    Trend.Up => (Look.UpBg, Look.UpFg),
                    Trend.Down => (Look.DownBg, Look.DownFg),
                    _ => (Look.FlatBg, Look.FlatFg)
                };
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                float s = DeviceDpi / 96f;
                if (_flower != null)
                {
                    g.DrawImage(_flower, new RectangleF(-2 * s, -2 * s, 54 * s, 48 * s));
                    return;
                }
                // Chưa có file hoa: tự vẽ cành hoa đào đơn giản
                using var branch = new Pen(Color.FromArgb(150, 175, 138, 120), 1.6F * s) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                g.DrawBezier(branch, new PointF(2 * s, 34 * s), new PointF(12 * s, 20 * s), new PointF(24 * s, 12 * s), new PointF(44 * s, 6 * s));
                g.DrawLine(branch, 16 * s, 18 * s, 24 * s, 26 * s);
                foreach (var (x, y, r) in new[] { (13f, 14f, 6.5f), (27f, 9f, 5.5f), (9f, 27f, 5f), (24f, 24f, 4.5f), (39f, 7f, 4f) })
                    DrawBlossom(g, x * s, y * s, r * s);
            }

            private static void DrawBlossom(Graphics g, float cx, float cy, float r)
            {
                using var petal = new SolidBrush(Color.FromArgb(195, 242, 198, 204));
                using var center = new SolidBrush(Color.FromArgb(210, 224, 155, 165));
                for (int i = 0; i < 5; i++)
                {
                    double a = i * 2 * Math.PI / 5;
                    g.FillEllipse(petal, cx + (float)Math.Cos(a) * r * 0.55f - r * 0.45f, cy + (float)Math.Sin(a) * r * 0.55f - r * 0.45f, r * 0.9f, r * 0.9f);
                }
                g.FillEllipse(center, cx - r * 0.25f, cy - r * 0.25f, r * 0.5f, r * 0.5f);
            }
        }

       
        private sealed class StatsChart : CardPanel
        {
            private static readonly CultureInfo Vi = new("vi-VN");
            private const TextFormatFlags Flags = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;
            private IReadOnlyList<ChartBarPoint> _points = Array.Empty<ChartBarPoint>();
            private int _hover = -1;

            public StatsChart() { Radius = 16; }

            public void SetData(IReadOnlyList<ChartBarPoint> points)
            {
                _points = points;
                _hover = -1;
                Invalidate();
            }

            private float S(float v) => v * DeviceDpi / 96f;
            private RectangleF PlotRect() => RectangleF.FromLTRB(S(56), S(62), Width - S(52), Height - S(42));

            protected override void OnMouseMove(MouseEventArgs e)
            {
                base.OnMouseMove(e);
                var plot = PlotRect();
                int idx = _points.Count > 0 && plot.Contains(e.Location)
                    ? Math.Clamp((int)((e.X - plot.Left) / (plot.Width / _points.Count)), 0, _points.Count - 1)
                    : -1;
                if (idx == _hover) return;
                _hover = idx;
                Invalidate();
            }

            protected override void OnMouseLeave(EventArgs e)
            {
                base.OnMouseLeave(e);
                if (_hover == -1) return;
                _hover = -1;
                Invalidate();
            }

          
            private static (double Step, double Max) NiceAxis(double peak)
            {
                if (peak <= 0) return (1, 5);
                double raw = peak / 5, mag = Math.Pow(10, Math.Floor(Math.Log10(raw)));
                double step = new[] { 1.0, 2.0, 2.5, 5.0, 10.0 }.First(m => m * mag >= raw) * mag;
                return (step, step * 5);
            }

            private static string Short(double v) =>
                v >= 1e6 ? (v / 1e6).ToString("0.##", Vi) + "tr" : v >= 1e3 ? (v / 1e3).ToString("0.##", Vi) + "k" : v.ToString("0", Vi);

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                DrawHeader(g);

                var plot = PlotRect();
                if (plot.Width < 80 || plot.Height < 60) return;
                if (!_points.Any(p => p.Revenue > 0 || p.Profit > 0))              
                {
                    TextRenderer.DrawText(g, "Chưa có dữ liệu trong kỳ này", Look.Axis, Rectangle.Round(plot), Look.Muted,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | Flags);
                    return;
                }

                var (stepA, maxA) = NiceAxis(_points.Max(p => p.Revenue) * 1.08);
                var (stepB, maxB) = NiceAxis(_points.Max(p => p.Profit) * 1.08);
                DrawGrid(g, plot, stepA, stepB);
                DrawBars(g, plot, maxA, maxB);
            }

            private void DrawHeader(Graphics g)
            {
                TextRenderer.DrawText(g, "Thống kê", Look.Heading, new Point((int)S(20), (int)S(14)), AppTheme.TextDark, Flags);
                int titleW = TextRenderer.MeasureText("Thống kê", Look.Heading, Size.Empty, Flags).Width;
                using (var gold = new SolidBrush(Look.RevenueLegend))                 
                {
                    float x = S(20) + titleW + S(10), y = S(20);
                    g.FillRectangle(gold, x, y + S(6), S(4), S(10));
                    g.FillRectangle(gold, x + S(6), y, S(4), S(16));
                    g.FillRectangle(gold, x + S(12), y + S(3), S(4), S(13));
                }

                // Chú thích căn phải: [● Doanh thu]   [● Lợi nhuận]
                float right = Width - S(20), dot = S(11), gap = S(6), y0 = S(22);
                foreach (var (text, color) in new[] { ("Lợi nhuận", Look.ProfitLegend), ("Doanh thu", Look.RevenueLegend) })
                {
                    int w = TextRenderer.MeasureText(text, Look.Legend, Size.Empty, Flags).Width;
                    TextRenderer.DrawText(g, text, Look.Legend, new Point((int)(right - w), (int)y0), AppTheme.TextDark, Flags);
                    using var brush = new SolidBrush(color);
                    g.FillEllipse(brush, right - w - gap - dot, y0 + S(2), dot, dot);
                    right -= w + gap + dot + S(18);
                }
            }

            private void DrawGrid(Graphics g, RectangleF plot, double stepA, double stepB)
            {
                using var dashed = new Pen(Look.GridDash, 1F) { DashStyle = DashStyle.Dash };
                using var baseLine = new Pen(Look.BaseLine, 1.4F);
                for (int k = 0; k <= 5; k++)
                {
                    float y = plot.Bottom - plot.Height * k / 5f;
                    g.DrawLine(k == 0 ? baseLine : dashed, plot.Left, y, plot.Right, y);
                    TextRenderer.DrawText(g, Short(stepA * k), Look.Axis, new Rectangle(0, (int)(y - S(9)), (int)(plot.Left - S(8)), (int)S(18)),
                        Look.Muted, TextFormatFlags.Right | TextFormatFlags.VerticalCenter | Flags);
                    TextRenderer.DrawText(g, Short(stepB * k), Look.Axis, new Rectangle((int)(plot.Right + S(8)), (int)(y - S(9)), (int)S(44), (int)S(18)),
                        Look.Muted, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | Flags);
                }
            }

            private void DrawBars(Graphics g, RectangleF plot, double maxA, double maxB)
            {
                int n = _points.Count;
                float slotW = plot.Width / n;
                float barW = Math.Clamp(slotW * 0.25f, S(10), S(24));
                float gap = Math.Max(S(3), barW * 0.18f);
                int peak = Enumerable.Range(0, n).OrderByDescending(i => _points[i].Revenue).First();   // nhóm cột doanh thu cao nhất

                for (int i = 0; i < n; i++)
                {
                    var p = _points[i];
                    bool hover = i == _hover;
                    float centerX = plot.Left + slotW * (i + 0.5f);
                    float left = centerX - (barW + gap / 2f);
                    float hA = (float)(Math.Max(p.Revenue, 0) / maxA) * plot.Height;
                    float hB = (float)(Math.Max(p.Profit, 0) / maxB) * plot.Height;

                    if (hover)
                    {
                        using var bg = new SolidBrush(Color.FromArgb(35, 205, 160, 65));
                        g.FillRectangle(bg, plot.Left + slotW * i + S(4), plot.Top, slotW - S(8), plot.Height);
                    }
                    if (hA > 2f) FillBar(g, new RectangleF(left, plot.Bottom - hA, barW, hA),
                                         hover ? Color.FromArgb(224, 168, 46) : Look.RevenueDark, Look.RevenueLight, null);
                    if (hB > 2f) FillBar(g, new RectangleF(left + barW + gap, plot.Bottom - hB, barW, hB),
                                         hover ? Color.FromArgb(245, 232, 120) : Look.ProfitDark, Look.ProfitLight, Look.ProfitBorder);

                    if (hover || i == peak)                                              // số trên đỉnh cột cao nhất và cột đang rê chuột
                    {
                        string text = Short(p.Revenue);
                        var size = TextRenderer.MeasureText(text, Look.BarValue, Size.Empty, Flags);
                        TextRenderer.DrawText(g, text, Look.BarValue,
                            new Point((int)(centerX - size.Width / 2f), (int)Math.Max(plot.Top - S(14), plot.Bottom - Math.Max(hA, hB) - size.Height - S(3))),
                            AppTheme.TextDark, Flags);
                    }
                    TextRenderer.DrawText(g, p.Label, hover ? Look.AxisBold : Look.Axis,
                        new Rectangle((int)(plot.Left + slotW * i), (int)(plot.Bottom + S(6)), (int)slotW, (int)S(20)),
                        AppTheme.TextDark, TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | Flags);
                }
                if (_hover >= 0) DrawTooltip(g, plot, maxA, maxB, slotW);
            }

            private static void FillBar(Graphics g, RectangleF rect, Color top, Color bottom, Color? border)
            {
                using var brush = new LinearGradientBrush(rect, top, bottom, LinearGradientMode.Vertical);
                using var path = TopRounded(rect, 5f);
                g.FillPath(brush, path);
                if (border is { } c)
                {
                    using var pen = new Pen(c, 1F);
                    g.DrawPath(pen, path);
                }
            }

            private void DrawTooltip(Graphics g, RectangleF plot, double maxA, double maxB, float slotW)
            {
                var p = _points[_hover];
                string[] lines = { $"Mốc: {p.Label}", $"Doanh thu: {p.Revenue.ToString("N0", Vi)} đ", $"Lợi nhuận: {p.Profit.ToString("N0", Vi)} đ" };
                int lineH = TextRenderer.MeasureText("Ag", Look.Axis, Size.Empty, Flags).Height + (int)S(3);
                int boxW = lines.Max(l => TextRenderer.MeasureText(l, Look.AxisBold, Size.Empty, Flags).Width) + (int)S(20);
                int boxH = lineH * lines.Length + (int)S(12);

                float barTop = plot.Bottom - (float)(Math.Max(p.Revenue / maxA, p.Profit / maxB) * plot.Height);
                int x = (int)Math.Clamp(plot.Left + slotW * (_hover + 0.5f) - boxW / 2f, plot.Left + S(4), plot.Right - boxW - S(4));
                int y = (int)Math.Max(plot.Top, barTop - boxH - S(8));
                var rect = new Rectangle(x, y, boxW, boxH);

                using var bg = new SolidBrush(Look.TooltipBg);
                using var border = new Pen(Look.TooltipBorder, 1.2F);
                using var path = AppTheme.CreateRoundPath(rect, 8);
                g.FillPath(bg, path);
                g.DrawPath(border, path);
                for (int i = 0; i < lines.Length; i++)
                    TextRenderer.DrawText(g, lines[i], i == 0 ? Look.AxisBold : Look.Axis, new Point(x + (int)S(10), y + (int)S(6) + i * lineH),
                        i == 0 ? Look.TooltipGold : Color.White, Flags);
            }

            /// <summary>Hình chữ nhật chỉ bo hai góc trên.</summary>
            private static GraphicsPath TopRounded(RectangleF r, float radius)
            {
                var path = new GraphicsPath();
                float d = Math.Min(radius, Math.Min(r.Width / 2f, r.Height)) * 2f;
                if (d <= 1f) { path.AddRectangle(r); return path; }
                path.AddArc(r.X, r.Y, d, d, 180, 90);
                path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                path.AddLine(r.Right, r.Y + d / 2f, r.Right, r.Bottom);
                path.AddLine(r.Right, r.Bottom, r.X, r.Bottom);
                path.CloseFigure();
                return path;
            }
        }

        // =====================================================================================
        //  SẢN PHẨM BÁN CHẠY: tiêu đề + đường kẻ + các dòng [số thứ tự tròn] [ảnh] [tên]. Dòng được tạo một lần, chỉ đổi nội dung.
        // =====================================================================================
        private sealed class TopProductsCard : CardPanel
        {
            private readonly TopProductRow[] _rows = new TopProductRow[DashboardService.TopCount];

            /// <summary>Phát ra mã sản phẩm của dòng được bấm.</summary>
            public event EventHandler<int>? ProductClicked;

            public TopProductsCard()
            {
                Radius = 16;
                var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = Color.Transparent, Margin = Padding.Empty };
                table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                table.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(52)));
                table.RowStyles.Add(new RowStyle(SizeType.Absolute, 1));
                table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                table.Padding = new Padding(LogicalToDeviceUnits(14), 0, LogicalToDeviceUnits(14), LogicalToDeviceUnits(10));

                var header = MakeLabel("Sản phẩm bán chạy", Look.Heading, AppTheme.TextDark, ContentAlignment.MiddleCenter);
                var line = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty, BackColor = Look.Line };
                var list = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = _rows.Length, BackColor = Color.Transparent, Margin = Padding.Empty };
                list.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                for (int i = 0; i < _rows.Length; i++)
                {
                    list.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / _rows.Length));
                    var row = new TopProductRow { Dock = DockStyle.Fill, Margin = new Padding(0, 2, 0, 2) };
                    row.Click += (_, _) => { if (row.ProductId > 0) ProductClicked?.Invoke(this, row.ProductId); };
                    _rows[i] = row;
                    list.Controls.Add(row, 0, i);
                }
                table.Controls.Add(header, 0, 0);
                table.Controls.Add(line, 0, 1);
                table.Controls.Add(list, 0, 2);
                Controls.Add(table);
            }

            public void Show(IReadOnlyList<TopProductItem> items)
            {
                for (int i = 0; i < _rows.Length; i++) _rows[i].Show(i < items.Count ? items[i] : null);
            }
        }

        private sealed class TopProductRow : TableLayoutPanel
        {
            private readonly Label _rank, _name;
            private readonly PictureBox _picture;
            public int ProductId { get; private set; }

            public TopProductRow()
            {
                ColumnCount = 3;
                RowCount = 1;
                BackColor = Color.Transparent;
                Cursor = Cursors.Hand;
                ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, LogicalToDeviceUnits(40)));
                ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, LogicalToDeviceUnits(70)));
                ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

                _rank = new Label
                {
                    Anchor = AnchorStyles.None,
                    AutoSize = false,
                    Size = new Size(LogicalToDeviceUnits(24), LogicalToDeviceUnits(24)),
                    BackColor = Look.RankBg,
                    ForeColor = AppTheme.TextDark,
                    Font = Look.Tab,
                    TextAlign = ContentAlignment.MiddleCenter,
                    UseMnemonic = false
                };
                Round(_rank, 999);
                _picture = new PictureBox
                {
                    Anchor = AnchorStyles.None,
                    Size = new Size(LogicalToDeviceUnits(58), LogicalToDeviceUnits(58)),   // ảnh vuông, nằm giữa dòng
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BackColor = Look.ImageBg
                };
                Round(_picture, 6);
                _name = MakeLabel("", Look.Row, AppTheme.TextDark, ContentAlignment.MiddleLeft);

                Controls.Add(_rank, 0, 0);
                Controls.Add(_picture, 1, 0);
                Controls.Add(_name, 2, 0);
                foreach (Control c in Controls)                       // bấm vào số, ảnh hay tên đều tính là bấm dòng
                {
                    c.Cursor = Cursors.Hand;
                    c.Click += (_, _) => OnClick(EventArgs.Empty);
                }
            }

            /// <summary>item = null thì ẩn dòng (chưa đủ sản phẩm bán chạy).</summary>
            public void Show(TopProductItem? item)
            {
                Visible = item != null;
                _picture.Image?.Dispose();                           // bỏ ảnh của sản phẩm trước đó
                _picture.Image = null;
                if (item is not { } it) { ProductId = 0; return; }

                ProductId = it.ProductId;
                _rank.Text = it.Rank.ToString();
                _name.Text = it.ProductName;
                _picture.Image = AppTheme.LoadImageFromFile(it.ImagePath);   
            }
        }

        private sealed class AvatarBox : Control
        {
            private Image? _image;
            private Bitmap? _scaled;

            public AvatarBox()
            {
                SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint
                         | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            }

            /// <summary>Gán ảnh (AvatarBox giữ và tự giải phóng ảnh cũ). null = hiện ô màu be.</summary>
            public Image? Image
            {
                get => _image;
                set
                {
                    if (ReferenceEquals(_image, value)) return;
                    _image?.Dispose();
                    _image = value;
                    DropCache();
                    Invalidate();
                }
            }

            protected override void OnResize(EventArgs e) { base.OnResize(e); DropCache(); }
            private void DropCache() { _scaled?.Dispose(); _scaled = null; }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                int pen = Math.Max(2, LogicalToDeviceUnits(2));
                int d = Math.Min(Width, Height) - pen;
                if (d < 8) return;
                var rect = new Rectangle((Width - d) / 2, (Height - d) / 2, d, d);
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                if (_image != null)
                {
                    _scaled ??= CoverScale(_image, d);
                    using var brush = new TextureBrush(_scaled);
                    brush.TranslateTransform(rect.X, rect.Y);
                    g.FillEllipse(brush, rect);
                }
                else
                {
                    using var fill = new SolidBrush(AppTheme.MenuInactiveBg);
                    g.FillEllipse(fill, rect);
                }
                using var border = new Pen(AppTheme.MenuActiveBg, pen);
                g.DrawEllipse(border, rect);
            }

            /// <summary>Phóng ảnh phủ kín hình vuông d x d (cắt phần thừa ở giữa).</summary>
            private static Bitmap CoverScale(Image src, int d)
            {
                var bmp = new Bitmap(d, d);
                using var g = Graphics.FromImage(bmp);
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                float scale = Math.Max(d / (float)src.Width, d / (float)src.Height);
                float w = src.Width * scale, h = src.Height * scale;
                g.DrawImage(src, (d - w) / 2f, (d - h) / 2f, w, h);
                return bmp;
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing) { _image?.Dispose(); _scaled?.Dispose(); }
                base.Dispose(disposing);
            }
        }
    }
}