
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
        // =========================================================
        // CẤU HÌNH GIAO DIỆN
        // =========================================================

        private const int HeaderHeight = 52;
        private const int KpiRowHeight = 118;
        private const int Gap = 16;

        private const string FlowerFile = "kpi_flower.png";

        // =========================================================
        // BẢNG MÀU LUXURY FLORAL
        // =========================================================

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

            public static readonly Color UpBg = Color.FromArgb(182, 235, 178);
            public static readonly Color UpFg = Color.FromArgb(34, 92, 42);

            public static readonly Color DownBg = Color.FromArgb(246, 182, 170);
            public static readonly Color DownFg = Color.FromArgb(150, 40, 30);

            public static readonly Color FlatBg = Color.FromArgb(226, 222, 212);
            public static readonly Color FlatFg = Color.FromArgb(90, 82, 70);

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

        // =========================================================
        // CÁC CONTROL DÙNG CHUNG
        // =========================================================

        private readonly Dictionary<StatPeriod, Button> _periodButtons = new();

        private readonly List<KpiCard> _kpiCards = new();

        private AvatarBox _avatar = null!;
        private StatsChart _chart = null!;
        private TopProductsCard _topProducts = null!;

        private Image? _flowerImage;
        private ToolTip? _toolTip;

        // =========================================================
        // DỰNG GIAO DIỆN CHÍNH
        // =========================================================

        private void BuildUi()
        {
            SuspendLayout();

            Dock = DockStyle.Fill;
            BackColor = AppTheme.MainContentBg;

            Padding = new Padding(
                Dp(24),
                Dp(16),
                Dp(24),
                Dp(18));

            DoubleBuffered = true;

            _flowerImage = AppTheme.LoadImageFromFile(FlowerFile);

            var root = Grid(
                "100%",
                $"{HeaderHeight},{KpiRowHeight},100%");

            root.Padding = Padding.Empty;
            root.Margin = Padding.Empty;

            root.Controls.Add(BuildHeader(), 0, 0);
            root.Controls.Add(BuildKpiRow(), 0, 1);
            root.Controls.Add(BuildBottomRow(), 0, 2);

            Controls.Add(root);

            ResumeLayout(true);
        }

        // =========================================================
        // HEADER
        // =========================================================

        private Control BuildHeader()
        {
            var header = Grid(
                "100%,100,100,100,60",
                "100%");

            int column = 1;

            var periods = new[]
            {
                (StatPeriod.Day, "Hôm nay"),
                (StatPeriod.Week, "Tuần này"),
                (StatPeriod.Month, "Tháng này")
            };

            foreach (var (period, text) in periods)
            {
                var button = new Button
                {
                    Text = text,
                    Dock = DockStyle.Fill,

                    Margin = new Padding(
                        0,
                        Dp(9),
                        Dp(10),
                        Dp(9)),

                    FlatStyle = FlatStyle.Flat,
                    Font = Look.Tab,
                    Cursor = Cursors.Hand,

                    UseMnemonic = false,
                    UseVisualStyleBackColor = false,
                    TabStop = false
                };

                button.FlatAppearance.BorderSize = 0;

                Round(button, 999);

                _periodButtons[period] = button;

                header.Controls.Add(button, column++, 0);
            }

            _avatar = new AvatarBox
            {
                Dock = DockStyle.Fill,

                Margin = new Padding(
                    Dp(8),
                    Dp(2),
                    0,
                    Dp(2)),

                Cursor = Cursors.Hand
            };

            _toolTip = new ToolTip();

            _toolTip.SetToolTip(
                _avatar,
                "Xem Hồ sơ & Cài đặt");

            header.Controls.Add(_avatar, 4, 0);

            HighlightPeriod(StatPeriod.Day);

            return header;
        }

        // =========================================================
        // KPI - 4 THẺ THỐNG KÊ
        // =========================================================

        private Control BuildKpiRow()
        {
            string[] titles =
            {
                "Doanh thu",
                "Lợi nhuận",
                "Đơn hàng",
                "Khách hàng mới"
            };

            var row = Grid(
                "25%,25%,25%,25%",
                "100%");

            for (int i = 0; i < titles.Length; i++)
            {
                var card = new KpiCard(
                    titles[i],
                    _flowerImage)
                {
                    Dock = DockStyle.Fill,

                    Margin = new Padding(
                        0,
                        0,
                        i < titles.Length - 1 ? Dp(Gap) : 0,
                        Dp(8))
                };

                _kpiCards.Add(card);

                row.Controls.Add(card, i, 0);
            }

            return row;
        }

        // =========================================================
        // BIỂU ĐỒ VÀ SẢN PHẨM BÁN CHẠY
        // =========================================================

        private Control BuildBottomRow()
        {
            var row = Grid(
                "70%,30%",
                "100%");

            _chart = new StatsChart
            {
                Dock = DockStyle.Fill,

                Margin = new Padding(
                    0,
                    0,
                    Dp(Gap),
                    0)
            };

            _topProducts = new TopProductsCard
            {
                Dock = DockStyle.Fill,
                Margin = Padding.Empty
            };

            row.Controls.Add(_chart, 0, 0);
            row.Controls.Add(_topProducts, 1, 0);

            return row;
        }

        // =========================================================
        // HIGHLIGHT TAB THỜI GIAN
        // =========================================================

        private void HighlightPeriod(StatPeriod active)
        {
            foreach (var item in _periodButtons)
            {
                bool selected = item.Key == active;

                Button button = item.Value;

                button.BackColor = selected
                    ? AppTheme.MenuActiveBg
                    : AppTheme.MenuInactiveBg;

                button.ForeColor = selected
                    ? AppTheme.TextDark
                    : Color.White;

                button.FlatAppearance.MouseOverBackColor =
                    selected
                        ? AppTheme.MenuActiveBg
                        : AppTheme.MenuHoverBg;
            }
        }

        // =========================================================
        // CHỐNG NHẤP NHÁY
        // =========================================================

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;

                cp.ExStyle |= 0x02000000;

                return cp;
            }
        }

        // =========================================================
        // GIẢI PHÓNG TÀI NGUYÊN
        // =========================================================

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _flowerImage?.Dispose();
                _toolTip?.Dispose();
            }

            base.Dispose(disposing);
        }

        // =========================================================
        // HÀM HỖ TRỢ
        // =========================================================

        private int Dp(int value)
        {
            return LogicalToDeviceUnits(value);
        }

        private TableLayoutPanel Grid(string cols, string rows)
        {
            var table = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                Padding = Padding.Empty,

                ColumnCount = cols.Split(',').Length,
                RowCount = rows.Split(',').Length,

                BackColor = Color.Transparent
            };

            foreach (string column in cols.Split(','))
            {
                table.ColumnStyles.Add(
                    column.EndsWith("%")
                        ? new ColumnStyle(
                            SizeType.Percent,
                            float.Parse(
                                column.TrimEnd('%'),
                                CultureInfo.InvariantCulture))
                        : new ColumnStyle(
                            SizeType.Absolute,
                            Dp(int.Parse(column))));
            }

            foreach (string row in rows.Split(','))
            {
                table.RowStyles.Add(
                    row.EndsWith("%")
                        ? new RowStyle(
                            SizeType.Percent,
                            float.Parse(
                                row.TrimEnd('%'),
                                CultureInfo.InvariantCulture))
                        : new RowStyle(
                            SizeType.Absolute,
                            Dp(int.Parse(row))));
            }

            return table;
        }

        private static void Round(Control control, int radius)
        {
            void Apply()
            {
                if (control.Width > 0 && control.Height > 0)
                    AppTheme.ApplyRoundedRegion(control, radius);
            }

            control.SizeChanged += (_, _) => Apply();

            Apply();
        }

        private static Label MakeLabel(
            string text,
            Font font,
            Color color,
            ContentAlignment alignment)
        {
            return new Label
            {
                Text = text,
                Font = font,
                ForeColor = color,
                TextAlign = alignment,

                Dock = DockStyle.Fill,
                AutoSize = false,

                UseMnemonic = false,
                BackColor = Color.Transparent
            };
        }

        // =========================================================
        // CARD PANEL - KHUNG BO GÓC
        // =========================================================

        private class CardPanel : Panel
        {
            private int _radius = 14;

            public int Radius
            {
                get => _radius;

                set
                {
                    _radius = Math.Max(0, value);

                    if (Width > 0 && Height > 0)
                        AppTheme.ApplyRoundedRegion(this, _radius);

                    Invalidate();
                }
            }

            public CardPanel()
            {
                DoubleBuffered = true;
                ResizeRedraw = true;

                BackColor = Look.Card;
                Padding = new Padding(1);

                SetStyle(
                    ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.OptimizedDoubleBuffer |
                    ControlStyles.ResizeRedraw,
                    true);
            }

            protected override void OnSizeChanged(EventArgs e)
            {
                base.OnSizeChanged(e);

                if (Width > 0 && Height > 0)
                    AppTheme.ApplyRoundedRegion(this, Radius);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);

                if (Width < 4 || Height < 4)
                    return;

                e.Graphics.SmoothingMode =
                    SmoothingMode.AntiAlias;

                using var pen = new Pen(Look.Border, 1.2F);

                using var path = AppTheme.CreateRoundPath(
                    new Rectangle(0, 0, Width - 1, Height - 1),
                    Radius);

                e.Graphics.DrawPath(pen, path);
            }
        }

        // =========================================================
        // KPI CARD
        // =========================================================

        private sealed class KpiCard : CardPanel
        {
            private readonly Label _title;
            private readonly Label _value;
            private readonly Label _badge;

            private readonly Image? _flower;

            public KpiCard(string title, Image? flower)
            {
                _flower = flower;

                var table = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,

                    ColumnCount = 1,
                    RowCount = 3,

                    BackColor = Color.Transparent,
                    Margin = Padding.Empty
                };

                table.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 100));

                table.RowStyles.Add(
                    new RowStyle(SizeType.Percent, 34));

                table.RowStyles.Add(
                    new RowStyle(SizeType.Percent, 38));

                table.RowStyles.Add(
                    new RowStyle(SizeType.Percent, 28));

                _title = MakeLabel(
                    title,
                    Look.KpiTitle,
                    AppTheme.TextDark,
                    ContentAlignment.BottomCenter);

                _value = MakeLabel(
                    "0",
                    Look.KpiValue,
                    AppTheme.TextDark,
                    ContentAlignment.MiddleCenter);

                _badge = new Label
                {
                    Anchor = AnchorStyles.None,

                    AutoSize = false,

                    Size = new Size(
                        LogicalToDeviceUnits(48),
                        LogicalToDeviceUnits(20)),

                    TextAlign = ContentAlignment.MiddleCenter,

                    Font = Look.Badge,
                    UseMnemonic = false
                };

                Round(_badge, 999);

                table.Controls.Add(_title, 0, 0);
                table.Controls.Add(_value, 0, 1);
                table.Controls.Add(_badge, 0, 2);

                Controls.Add(table);

                UpdateData(
                    new KpiItem(
                        title,
                        "0",
                        "0%",
                        Trend.Flat));
            }

            public void UpdateData(KpiItem item)
            {
                _title.Text = item.Title;
                _value.Text = item.ValueText;
                _badge.Text = item.BadgeText;

                (_badge.BackColor, _badge.ForeColor) =
                    item.Trend switch
                    {
                        Trend.Up =>
                            (Look.UpBg, Look.UpFg),

                        Trend.Down =>
                            (Look.DownBg, Look.DownFg),

                        _ =>
                            (Look.FlatBg, Look.FlatFg)
                    };
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);

                Graphics g = e.Graphics;

                g.SmoothingMode =
                    SmoothingMode.AntiAlias;

                float scale = DeviceDpi / 96f;

                if (_flower != null)
                {
                    g.DrawImage(
                        _flower,
                        new RectangleF(
                            -2 * scale,
                            -2 * scale,
                            54 * scale,
                            48 * scale));

                    return;
                }

                using var branch = new Pen(
                    Color.FromArgb(150, 175, 138, 120),
                    1.6F * scale)
                {
                    StartCap = LineCap.Round,
                    EndCap = LineCap.Round
                };

                g.DrawBezier(
                    branch,
                    new PointF(2 * scale, 34 * scale),
                    new PointF(12 * scale, 20 * scale),
                    new PointF(24 * scale, 12 * scale),
                    new PointF(44 * scale, 6 * scale));

                g.DrawLine(
                    branch,
                    16 * scale,
                    18 * scale,
                    24 * scale,
                    26 * scale);

                foreach (var (x, y, r) in new[]
                {
                    (13f, 14f, 6.5f),
                    (27f, 9f, 5.5f),
                    (9f, 27f, 5f),
                    (24f, 24f, 4.5f),
                    (39f, 7f, 4f)
                })
                {
                    DrawBlossom(
                        g,
                        x * scale,
                        y * scale,
                        r * scale);
                }
            }

            private static void DrawBlossom(
                Graphics g,
                float cx,
                float cy,
                float radius)
            {
                using var petal = new SolidBrush(
                    Color.FromArgb(195, 242, 198, 204));

                using var center = new SolidBrush(
                    Color.FromArgb(210, 224, 155, 165));

                for (int i = 0; i < 5; i++)
                {
                    double angle =
                        i * 2 * Math.PI / 5;

                    g.FillEllipse(
                        petal,
                        cx + (float)Math.Cos(angle) * radius * 0.55f
                            - radius * 0.45f,
                        cy + (float)Math.Sin(angle) * radius * 0.55f
                            - radius * 0.45f,
                        radius * 0.9f,
                        radius * 0.9f);
                }

                g.FillEllipse(
                    center,
                    cx - radius * 0.25f,
                    cy - radius * 0.25f,
                    radius * 0.5f,
                    radius * 0.5f);
            }
        }

        // =========================================================
        // BIỂU ĐỒ DOANH THU - LỢI NHUẬN
        // =========================================================

        private sealed class StatsChart : CardPanel
        {
            private static readonly CultureInfo Vi =
                new("vi-VN");

            private const TextFormatFlags Flags =
                TextFormatFlags.NoPadding |
                TextFormatFlags.NoPrefix;

            private IReadOnlyList<ChartBarPoint> _points =
                Array.Empty<ChartBarPoint>();

            private int _hover = -1;

            public StatsChart()
            {
                Radius = 16;
            }

            public void SetData(
                IReadOnlyList<ChartBarPoint> points)
            {
                _points = points ?? Array.Empty<ChartBarPoint>();

                _hover = -1;

                Invalidate();
            }

            private float S(float value)
            {
                return value * DeviceDpi / 96f;
            }

            private RectangleF PlotRect()
            {
                return RectangleF.FromLTRB(
                    S(56),
                    S(62),
                    Width - S(52),
                    Height - S(42));
            }

            protected override void OnMouseMove(MouseEventArgs e)
            {
                base.OnMouseMove(e);

                var plot = PlotRect();

                int index =
                    _points.Count > 0 && plot.Contains(e.Location)
                        ? Math.Clamp(
                            (int)((e.X - plot.Left) /
                            (plot.Width / _points.Count)),
                            0,
                            _points.Count - 1)
                        : -1;

                if (index == _hover)
                    return;

                _hover = index;

                Invalidate();
            }

            protected override void OnMouseLeave(EventArgs e)
            {
                base.OnMouseLeave(e);

                if (_hover == -1)
                    return;

                _hover = -1;

                Invalidate();
            }

            private static (double Step, double Max) NiceAxis(double peak)
            {
                if (peak <= 0)
                    return (1, 5);

                double raw = peak / 5;

                double magnitude =
                    Math.Pow(10, Math.Floor(Math.Log10(raw)));

                double step =
                    new[] { 1.0, 2.0, 2.5, 5.0, 10.0 }
                    .First(value => value * magnitude >= raw)
                    * magnitude;

                return (step, step * 5);
            }

            private static string Short(double value)
            {
                if (value >= 1e6)
                    return (value / 1e6).ToString("0.##", Vi) + "tr";

                if (value >= 1e3)
                    return (value / 1e3).ToString("0.##", Vi) + "k";

                return value.ToString("0", Vi);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);

                Graphics g = e.Graphics;

                g.SmoothingMode =
                    SmoothingMode.AntiAlias;

                DrawHeader(g);

                var plot = PlotRect();

                if (plot.Width < 80 || plot.Height < 60)
                    return;

                if (!_points.Any(
                    p => p.Revenue > 0 || p.Profit > 0))
                {
                    TextRenderer.DrawText(
                        g,
                        "Chưa có dữ liệu trong kỳ này",
                        Look.Axis,
                        Rectangle.Round(plot),
                        Look.Muted,
                        TextFormatFlags.HorizontalCenter |
                        TextFormatFlags.VerticalCenter |
                        Flags);

                    return;
                }

                var (stepA, maxA) =
                    NiceAxis(_points.Max(p => p.Revenue) * 1.08);

                var (stepB, maxB) =
                    NiceAxis(_points.Max(p => p.Profit) * 1.08);

                DrawGrid(g, plot, stepA, stepB);

                DrawBars(g, plot, maxA, maxB);
            }

            // -----------------------------------------------------
            // TIÊU ĐỀ VÀ CHÚ THÍCH
            // -----------------------------------------------------

            private void DrawHeader(Graphics g)
            {
                TextRenderer.DrawText(
                    g,
                    "Thống kê",
                    Look.Heading,
                    new Point((int)S(20), (int)S(14)),
                    AppTheme.TextDark,
                    Flags);

                int titleWidth =
                    TextRenderer.MeasureText(
                        "Thống kê",
                        Look.Heading,
                        Size.Empty,
                        Flags).Width;

                using (var gold = new SolidBrush(
                    Look.RevenueLegend))
                {
                    float x = S(20) + titleWidth + S(10);
                    float y = S(20);

                    g.FillRectangle(
                        gold,
                        x,
                        y + S(6),
                        S(4),
                        S(10));

                    g.FillRectangle(
                        gold,
                        x + S(6),
                        y,
                        S(4),
                        S(16));

                    g.FillRectangle(
                        gold,
                        x + S(12),
                        y + S(3),
                        S(4),
                        S(13));
                }

                float right = Width - S(20);
                float dot = S(11);
                float gap = S(6);
                float y0 = S(22);

                foreach (var (text, color) in new[]
                {
                    ("Lợi nhuận", Look.ProfitLegend),
                    ("Doanh thu", Look.RevenueLegend)
                })
                {
                    int width =
                        TextRenderer.MeasureText(
                            text,
                            Look.Legend,
                            Size.Empty,
                            Flags).Width;

                    TextRenderer.DrawText(
                        g,
                        text,
                        Look.Legend,
                        new Point(
                            (int)(right - width),
                            (int)y0),
                        AppTheme.TextDark,
                        Flags);

                    using var brush = new SolidBrush(color);

                    g.FillEllipse(
                        brush,
                        right - width - gap - dot,
                        y0 + S(2),
                        dot,
                        dot);

                    right -= width + gap + dot + S(18);
                }
            }

            // -----------------------------------------------------
            // ĐƯỜNG LƯỚI
            // -----------------------------------------------------

            private void DrawGrid(
                Graphics g,
                RectangleF plot,
                double stepA,
                double stepB)
            {
                using var dashed = new Pen(
                    Look.GridDash,
                    1F)
                {
                    DashStyle = DashStyle.Dash
                };

                using var baseLine = new Pen(
                    Look.BaseLine,
                    1.4F);

                for (int k = 0; k <= 5; k++)
                {
                    float y =
                        plot.Bottom - plot.Height * k / 5f;

                    g.DrawLine(
                        k == 0 ? baseLine : dashed,
                        plot.Left,
                        y,
                        plot.Right,
                        y);

                    TextRenderer.DrawText(
                        g,
                        Short(stepA * k),
                        Look.Axis,
                        new Rectangle(
                            0,
                            (int)(y - S(9)),
                            (int)(plot.Left - S(8)),
                            (int)S(18)),
                        Look.Muted,
                        TextFormatFlags.Right |
                        TextFormatFlags.VerticalCenter |
                        Flags);

                    TextRenderer.DrawText(
                        g,
                        Short(stepB * k),
                        Look.Axis,
                        new Rectangle(
                            (int)(plot.Right + S(8)),
                            (int)(y - S(9)),
                            (int)S(44),
                            (int)S(18)),
                        Look.Muted,
                        TextFormatFlags.Left |
                        TextFormatFlags.VerticalCenter |
                        Flags);
                }
            }

            // -----------------------------------------------------
            // VẼ CỘT
            // -----------------------------------------------------

            private void DrawBars(
                Graphics g,
                RectangleF plot,
                double maxA,
                double maxB)
            {
                int count = _points.Count;

                if (count == 0)
                    return;

                float slotWidth = plot.Width / count;

                float barWidth = Math.Clamp(
                    slotWidth * 0.25f,
                    S(10),
                    S(24));

                float gap = Math.Max(
                    S(3),
                    barWidth * 0.18f);

                int peak = Enumerable.Range(0, count)
                    .OrderByDescending(i => _points[i].Revenue)
                    .First();

                for (int i = 0; i < count; i++)
                {
                    var point = _points[i];

                    bool hover = i == _hover;

                    float centerX =
                        plot.Left + slotWidth * (i + 0.5f);

                    float left =
                        centerX - (barWidth + gap / 2f);

                    float heightA =
                        (float)(Math.Max(point.Revenue, 0) / maxA)
                        * plot.Height;

                    float heightB =
                        (float)(Math.Max(point.Profit, 0) / maxB)
                        * plot.Height;

                    if (hover)
                    {
                        using var bg = new SolidBrush(
                            Color.FromArgb(35, 205, 160, 65));

                        g.FillRectangle(
                            bg,
                            plot.Left + slotWidth * i + S(4),
                            plot.Top,
                            slotWidth - S(8),
                            plot.Height);
                    }

                    if (heightA > 2f)
                    {
                        FillBar(
                            g,
                            new RectangleF(
                                left,
                                plot.Bottom - heightA,
                                barWidth,
                                heightA),
                            hover
                                ? Color.FromArgb(224, 168, 46)
                                : Look.RevenueDark,
                            Look.RevenueLight,
                            null);
                    }

                    if (heightB > 2f)
                    {
                        FillBar(
                            g,
                            new RectangleF(
                                left + barWidth + gap,
                                plot.Bottom - heightB,
                                barWidth,
                                heightB),
                            hover
                                ? Color.FromArgb(245, 232, 120)
                                : Look.ProfitDark,
                            Look.ProfitLight,
                            Look.ProfitBorder);
                    }

                    if (hover || i == peak)
                    {
                        string text = Short(point.Revenue);

                        var size = TextRenderer.MeasureText(
                            text,
                            Look.BarValue,
                            Size.Empty,
                            Flags);

                        TextRenderer.DrawText(
                            g,
                            text,
                            Look.BarValue,
                            new Point(
                                (int)(centerX - size.Width / 2f),
                                (int)Math.Max(
                                    plot.Top - S(14),
                                    plot.Bottom -
                                    Math.Max(heightA, heightB) -
                                    size.Height -
                                    S(3))),
                            AppTheme.TextDark,
                            Flags);
                    }

                    TextRenderer.DrawText(
                        g,
                        point.Label,
                        hover ? Look.AxisBold : Look.Axis,
                        new Rectangle(
                            (int)(plot.Left + slotWidth * i),
                            (int)(plot.Bottom + S(6)),
                            (int)slotWidth,
                            (int)S(20)),
                        AppTheme.TextDark,
                        TextFormatFlags.HorizontalCenter |
                        TextFormatFlags.Top |
                        Flags);
                }

                if (_hover >= 0)
                    DrawTooltip(g, plot, maxA, maxB, slotWidth);
            }

            // -----------------------------------------------------
            // TÔ MÀU CỘT
            // -----------------------------------------------------

            private static void FillBar(
                Graphics g,
                RectangleF rect,
                Color top,
                Color bottom,
                Color? border)
            {
                using var brush = new LinearGradientBrush(
                    rect,
                    top,
                    bottom,
                    LinearGradientMode.Vertical);

                using var path = TopRounded(rect, 5f);

                g.FillPath(brush, path);

                if (border is { } color)
                {
                    using var pen = new Pen(color, 1F);

                    g.DrawPath(pen, path);
                }
            }

            // -----------------------------------------------------
            // TOOLTIP
            // -----------------------------------------------------

            private void DrawTooltip(
                Graphics g,
                RectangleF plot,
                double maxA,
                double maxB,
                float slotWidth)
            {
                var point = _points[_hover];

                string[] lines =
                {
                    $"Mốc: {point.Label}",
                    $"Doanh thu: {point.Revenue.ToString("N0", Vi)} đ",
                    $"Lợi nhuận: {point.Profit.ToString("N0", Vi)} đ"
                };

                int lineHeight =
                    TextRenderer.MeasureText(
                        "Ag",
                        Look.Axis,
                        Size.Empty,
                        Flags).Height + (int)S(3);

                int boxWidth =
                    lines.Max(line =>
                        TextRenderer.MeasureText(
                            line,
                            Look.AxisBold,
                            Size.Empty,
                            Flags).Width)
                    + (int)S(20);

                int boxHeight =
                    lineHeight * lines.Length + (int)S(12);

                float barTop =
                    plot.Bottom -
                    (float)(
                        Math.Max(
                            point.Revenue / maxA,
                            point.Profit / maxB)
                        * plot.Height);

                int x = (int)Math.Clamp(
                    plot.Left +
                    slotWidth * (_hover + 0.5f) -
                    boxWidth / 2f,
                    plot.Left + S(4),
                    plot.Right - boxWidth - S(4));

                int y = (int)Math.Max(
                    plot.Top,
                    barTop - boxHeight - S(8));

                var rect = new Rectangle(
                    x,
                    y,
                    boxWidth,
                    boxHeight);

                using var bg = new SolidBrush(
                    Look.TooltipBg);

                using var border = new Pen(
                    Look.TooltipBorder,
                    1.2F);

                using var path = AppTheme.CreateRoundPath(
                    rect,
                    8);

                g.FillPath(bg, path);
                g.DrawPath(border, path);

                for (int i = 0; i < lines.Length; i++)
                {
                    TextRenderer.DrawText(
                        g,
                        lines[i],
                        i == 0 ? Look.AxisBold : Look.Axis,
                        new Point(
                            x + (int)S(10),
                            y + (int)S(6) + i * lineHeight),
                        i == 0
                            ? Look.TooltipGold
                            : Color.White,
                        Flags);
                }
            }

            // -----------------------------------------------------
            // BO GÓC PHÍA TRÊN CỦA CỘT
            // -----------------------------------------------------

            private static GraphicsPath TopRounded(
                RectangleF rect,
                float radius)
            {
                var path = new GraphicsPath();

                float diameter = Math.Min(
                    radius,
                    Math.Min(rect.Width / 2f, rect.Height))
                    * 2f;

                if (diameter <= 1f)
                {
                    path.AddRectangle(rect);
                    return path;
                }

                path.AddArc(
                    rect.X,
                    rect.Y,
                    diameter,
                    diameter,
                    180,
                    90);

                path.AddArc(
                    rect.Right - diameter,
                    rect.Y,
                    diameter,
                    diameter,
                    270,
                    90);

                path.AddLine(
                    rect.Right,
                    rect.Y + diameter / 2f,
                    rect.Right,
                    rect.Bottom);

                path.AddLine(
                    rect.Right,
                    rect.Bottom,
                    rect.X,
                    rect.Bottom);

                path.CloseFigure();

                return path;
            }
        }

        // =========================================================
        // CARD SẢN PHẨM BÁN CHẠY
        // =========================================================

        private sealed class TopProductsCard : CardPanel
        {
            private readonly TopProductRow[] _rows =
                new TopProductRow[DashboardService.TopCount];

            public event Action<int>? ProductClicked;

            public TopProductsCard()
            {
                Radius = 16;

                var table = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,

                    ColumnCount = 1,
                    RowCount = 3,

                    BackColor = Color.Transparent,
                    Margin = Padding.Empty,

                    Padding = new Padding(
                        LogicalToDeviceUnits(14),
                        0,
                        LogicalToDeviceUnits(14),
                        LogicalToDeviceUnits(10))
                };

                table.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 100));

                table.RowStyles.Add(
                    new RowStyle(
                        SizeType.Absolute,
                        LogicalToDeviceUnits(52)));

                table.RowStyles.Add(
                    new RowStyle(SizeType.Absolute, 1));

                table.RowStyles.Add(
                    new RowStyle(SizeType.Percent, 100));

                var header = MakeLabel(
                    "Sản phẩm bán chạy",
                    Look.Heading,
                    AppTheme.TextDark,
                    ContentAlignment.MiddleCenter);

                var line = new Panel
                {
                    Dock = DockStyle.Fill,
                    Margin = Padding.Empty,
                    BackColor = Look.Line
                };

                var list = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,

                    ColumnCount = 1,
                    RowCount = _rows.Length,

                    BackColor = Color.Transparent,
                    Margin = Padding.Empty
                };

                list.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 100));

                for (int i = 0; i < _rows.Length; i++)
                {
                    list.RowStyles.Add(
                        new RowStyle(
                            SizeType.Percent,
                            100f / _rows.Length));

                    var row = new TopProductRow
                    {
                        Dock = DockStyle.Fill,
                        Margin = new Padding(0, 2, 0, 2)
                    };

                    row.Click += (_, _) =>
                    {
                        if (row.ProductId > 0)
                            ProductClicked?.Invoke(row.ProductId);
                    };

                    _rows[i] = row;

                    list.Controls.Add(row, 0, i);
                }

                table.Controls.Add(header, 0, 0);
                table.Controls.Add(line, 0, 1);
                table.Controls.Add(list, 0, 2);

                Controls.Add(table);
            }

            public void UpdateData(
                IReadOnlyList<TopProductItem> items)
            {
                for (int i = 0; i < _rows.Length; i++)
                {
                    TopProductItem? item =
                        i < items.Count ? items[i] : null;

                    _rows[i].UpdateData(item);
                }
            }
        }

        // =========================================================
        // MỘT DÒNG SẢN PHẨM
        // =========================================================

        private sealed class TopProductRow : TableLayoutPanel
        {
            private readonly Label _rank;
            private readonly Label _name;
            private readonly PictureBox _picture;

            public int ProductId { get; private set; }

            public TopProductRow()
            {
                ColumnCount = 3;
                RowCount = 1;

                Dock = DockStyle.Fill;

                BackColor = Color.Transparent;
                Cursor = Cursors.Hand;

                ColumnStyles.Add(
                    new ColumnStyle(
                        SizeType.Absolute,
                        LogicalToDeviceUnits(40)));

                ColumnStyles.Add(
                    new ColumnStyle(
                        SizeType.Absolute,
                        LogicalToDeviceUnits(70)));

                ColumnStyles.Add(
                    new ColumnStyle(
                        SizeType.Percent,
                        100));

                _rank = new Label
                {
                    Anchor = AnchorStyles.None,

                    AutoSize = false,

                    Size = new Size(
                        LogicalToDeviceUnits(24),
                        LogicalToDeviceUnits(24)),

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

                    Size = new Size(
                        LogicalToDeviceUnits(58),
                        LogicalToDeviceUnits(58)),

                    SizeMode = PictureBoxSizeMode.Zoom,
                    BackColor = Look.ImageBg
                };

                Round(_picture, 6);

                _name = MakeLabel(
                    "",
                    Look.Row,
                    AppTheme.TextDark,
                    ContentAlignment.MiddleLeft);

                Controls.Add(_rank, 0, 0);
                Controls.Add(_picture, 1, 0);
                Controls.Add(_name, 2, 0);

                foreach (Control control in Controls)
                {
                    control.Cursor = Cursors.Hand;

                    control.Click += (_, _) =>
                        OnClick(EventArgs.Empty);
                }
            }

            public void UpdateData(TopProductItem? item)
            {
                _picture.Image?.Dispose();
                _picture.Image = null;

                if (item is not { } product)
                {
                    ProductId = 0;

                    _rank.Text = "";
                    _name.Text = "";

                    Visible = false;

                    return;
                }

                Visible = true;

                ProductId = product.ProductId;

                _rank.Text = product.Rank.ToString();

                _name.Text = product.ProductName;

                _picture.Image =
                    AppTheme.LoadImageFromFile(product.ImagePath);
            }
        }

        // =========================================================
        // AVATAR HÌNH TRÒN
        // =========================================================

        private sealed class AvatarBox : Control
        {
            private Image? _image;
            private Bitmap? _scaled;

            public AvatarBox()
            {
                SetStyle(
                    ControlStyles.UserPaint |
                    ControlStyles.OptimizedDoubleBuffer |
                    ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.ResizeRedraw |
                    ControlStyles.SupportsTransparentBackColor,
                    true);
            }

            public Image? Image
            {
                get => _image;

                set
                {
                    if (ReferenceEquals(_image, value))
                        return;

                    _image?.Dispose();

                    _image = value;

                    DropCache();

                    Invalidate();
                }
            }

            protected override void OnResize(EventArgs e)
            {
                base.OnResize(e);

                DropCache();

                Invalidate();
            }

            private void DropCache()
            {
                _scaled?.Dispose();

                _scaled = null;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);

                int penWidth = Math.Max(
                    2,
                    LogicalToDeviceUnits(2));

                int diameter =
                    Math.Min(Width, Height) - penWidth;

                if (diameter < 8)
                    return;

                var rect = new Rectangle(
                    (Width - diameter) / 2,
                    (Height - diameter) / 2,
                    diameter,
                    diameter);

                Graphics g = e.Graphics;

                g.SmoothingMode =
                    SmoothingMode.AntiAlias;

                if (_image != null)
                {
                    _scaled ??= CoverScale(
                        _image,
                        diameter);

                    using var brush = new TextureBrush(_scaled);

                    brush.TranslateTransform(
                        rect.X,
                        rect.Y);

                    g.FillEllipse(brush, rect);
                }
                else
                {
                    using var fill = new SolidBrush(
                        AppTheme.MenuInactiveBg);

                    g.FillEllipse(fill, rect);
                }

                using var border = new Pen(
                    AppTheme.MenuActiveBg,
                    penWidth);

                g.DrawEllipse(border, rect);
            }

            private static Bitmap CoverScale(
                Image source,
                int diameter)
            {
                var bitmap = new Bitmap(
                    diameter,
                    diameter);

                using var g = Graphics.FromImage(bitmap);

                g.InterpolationMode =
                    InterpolationMode.HighQualityBicubic;

                g.PixelOffsetMode =
                    PixelOffsetMode.HighQuality;

                float scale = Math.Max(
                    diameter / (float)source.Width,
                    diameter / (float)source.Height);

                float width = source.Width * scale;
                float height = source.Height * scale;

                g.DrawImage(
                    source,
                    (diameter - width) / 2f,
                    (diameter - height) / 2f,
                    width,
                    height);

                return bitmap;
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing)
                {
                    _image?.Dispose();
                    _scaled?.Dispose();
                }

                base.Dispose(disposing);
            }
        }
    }
}
