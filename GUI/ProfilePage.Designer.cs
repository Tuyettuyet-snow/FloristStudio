#nullable enable
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using FloristStudio.SharedUI.Design;

namespace QuanLiCuaHangHoa.GUI
{
    partial class ProfilePage
    {
  
        private const int Gap = 16, BandHeight = 40, FieldHeight = 34, ButtonHeight = 34, ButtonRowHeight = 56, SideInset = 22;

        // ---------- Điều khiển cần truy cập từ ProfilePage.cs ----------
        private AvatarPicture _picAvatar = null!;
        private Label _lblDisplayName = null!, _lblDisplayRole = null!;
        private EllipsisLabel _lblEmailValue = null!, _lblPhoneValue = null!;
        private GoldButton _btnChangeAvatar = null!, _btnSaveInfo = null!, _btnSavePassword = null!;
        private RoundedTextBox _txtFullName = null!, _txtEmail = null!, _txtPhone = null!, _txtRole = null!;
        private RoundedTextBox _txtCurrentPassword = null!, _txtNewPassword = null!, _txtConfirmPassword = null!;

        
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;                   // WS_EX_COMPOSITED
                return cp;
            }
        }


        private void InitializeComponent()
        {
            SuspendLayout();
            // 
            // ProfilePage
            // 
            BackColor = Color.FromArgb(251, 249, 244);
            Name = "ProfilePage";
            Size = new Size(1460, 620);
            ResumeLayout(false);
        }

        private Control BuildHeader()
        {
            TableLayoutPanel header = Grid("100%", "40,100%");
            header.Controls.Add(NewLabel("Hồ sơ & Cài đặt", Style.PageTitle, AppTheme.TextDark, ContentAlignment.BottomLeft), 0, 0);
            Label subtitle = NewLabel("Quản lí thông tin tài khoản", Style.PageSubtitle, Style.Muted, ContentAlignment.TopLeft);
            subtitle.Padding = new Padding(Dp(2), Dp(2), 0, 0);
            header.Controls.Add(subtitle, 0, 1);
            return header;
        }

        private Control BuildBody()
        {
            TableLayoutPanel body = Grid("36%,64%", "100%");
            Control left = BuildLeftProfileCard();
            left.Margin = new Padding(0, 0, Dp(Gap), 0);
            body.Controls.Add(left, 0, 0);

            TableLayoutPanel right = Grid("100%", "56%,44%");
            Control personal = BuildPersonalInfoCard();
            personal.Margin = new Padding(0, 0, 0, Dp(Gap));
            right.Controls.Add(personal, 0, 0);
            right.Controls.Add(BuildSecurityCard(), 0, 1);
            body.Controls.Add(right, 1, 0);
            return body;
        }

        //  Thẻ trái
        private Control BuildLeftProfileCard()
        {
            var card = new RoundedCard { Dock = DockStyle.Fill, Margin = Padding.Empty, GradientBottom = Style.CardBottom };
            TableLayoutPanel layout = Grid("100%", $"{BandHeight},100%");
            layout.Controls.Add(NewBand("Hồ Sơ cá nhân"), 0, 0);

            
            TableLayoutPanel inner = Grid("100%", "40%,120,14,34,14,28,22,24,68,60%");

            _picAvatar = new AvatarPicture { Anchor = AnchorStyles.None, Size = new Size(Dp(116), Dp(116)) };
            _btnChangeAvatar = NewButton("Đổi ảnh đại diện", 160);
            _btnChangeAvatar.Anchor = AnchorStyles.None;
            _lblDisplayName = NewLabel("", Style.DisplayName, AppTheme.TextDark, ContentAlignment.MiddleCenter);
            _lblDisplayRole = NewLabel("", Style.Small, AppTheme.TextDark, ContentAlignment.MiddleCenter);

            TableLayoutPanel info = Grid("auto,100%", "50%,50%");                        
            info.Padding = new Padding(Dp(24), 0, Dp(12), 0);
            _lblEmailValue = NewValueLabel();
            _lblPhoneValue = NewValueLabel();
            info.Controls.Add(NewCaption("Email :"), 0, 0);
            info.Controls.Add(_lblEmailValue, 1, 0);
            info.Controls.Add(NewCaption("Số điện thoại :"), 0, 1);
            info.Controls.Add(_lblPhoneValue, 1, 1);

            inner.Controls.Add(_picAvatar, 0, 1);
            inner.Controls.Add(_btnChangeAvatar, 0, 3);
            inner.Controls.Add(_lblDisplayName, 0, 5);
            inner.Controls.Add(_lblDisplayRole, 0, 6);
            inner.Controls.Add(info, 0, 8);
            layout.Controls.Add(inner, 0, 1);
            card.Controls.Add(layout);
            return card;
        }

        //  Thẻ phải trên: Thông tin cá nhân 
        private Control BuildPersonalInfoCard()
        {
            _txtFullName = new RoundedTextBox { MaxLength = 100 };
            _txtEmail = new RoundedTextBox { MaxLength = 100 };
            _txtPhone = new RoundedTextBox { MaxLength = 15 };
            _txtRole = new RoundedTextBox { IsReadOnly = true };
            _btnSaveInfo = NewButton("Lưu thay đổi", 140);
            return NewFormCard("Thông tin cá nhân",
                new[] { ("Họ và tên", _txtFullName), ("Email", _txtEmail), ("Số điện thoại", _txtPhone), ("Vai trò", _txtRole) },
                _btnSaveInfo);
        }

        // Thẻ phải dưới: Đổi mật khẩu & Bảo mật 
        private Control BuildSecurityCard()
        {
            _txtCurrentPassword = new RoundedTextBox { IsPassword = true, MaxLength = 64 };
            _txtNewPassword = new RoundedTextBox { IsPassword = true, MaxLength = 64 };
            _txtConfirmPassword = new RoundedTextBox { IsPassword = true, MaxLength = 64 };
            _btnSavePassword = NewButton("Đổi mật khẩu", 140);
            return NewFormCard("Đổi mật khẩu & Bảo mật",
                new[] { ("Mật khẩu hiện tại", _txtCurrentPassword), ("Mật khẩu mới", _txtNewPassword), ("Xác nhận mật khẩu", _txtConfirmPassword) },
                _btnSavePassword);
        }

        

        private int Dp(int value) => LogicalToDeviceUnits(value);

        private TableLayoutPanel Grid(string cols, string rows)
        {
            string[] c = cols.Split(','), r = rows.Split(',');
            var table = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, Margin = Padding.Empty, BackColor = Color.Transparent, ColumnCount = c.Length, RowCount = r.Length
            };
            foreach (string s in c)
                table.ColumnStyles.Add(s == "auto" ? new ColumnStyle(SizeType.AutoSize)
                    : s.EndsWith('%') ? new ColumnStyle(SizeType.Percent, Percent(s)) : new ColumnStyle(SizeType.Absolute, Dp(int.Parse(s))));
            foreach (string s in r)
                table.RowStyles.Add(s == "auto" ? new RowStyle(SizeType.AutoSize)
                    : s.EndsWith('%') ? new RowStyle(SizeType.Percent, Percent(s)) : new RowStyle(SizeType.Absolute, Dp(int.Parse(s))));
            return table;
        }

        private static float Percent(string s) => float.Parse(s.TrimEnd('%'), CultureInfo.InvariantCulture);

        private static Label NewLabel(string text, Font font, Color color, ContentAlignment align) => new()
        {
            Text = text, Font = font, ForeColor = color, TextAlign = align, Dock = DockStyle.Fill,
            AutoSize = false, UseMnemonic = false, BackColor = Color.Transparent       // UseMnemonic=false để dấu & hiển thị đúng
        };

        private static Label NewBand(string text)
        {
            Label band = NewLabel(text, Style.BandTitle, Color.White, ContentAlignment.MiddleCenter);
            band.BackColor = Style.Band;
            band.Margin = Padding.Empty;
            return band;
        }

        private Label NewCaption(string text) => new()
        {
            Text = text, Font = Style.Field, ForeColor = AppTheme.TextDark, AutoSize = true, UseMnemonic = false,
            Anchor = AnchorStyles.Left, Margin = new Padding(0, 0, Dp(12), 0), BackColor = Color.Transparent
        };

        private static EllipsisLabel NewValueLabel() => new()
        {
            Font = Style.Field, ForeColor = AppTheme.TextDark, Dock = DockStyle.Fill, Margin = Padding.Empty
        };

        private GoldButton NewButton(string text, int width) => new() { Text = text, Size = new Size(Dp(width), Dp(ButtonHeight)) };

        private RoundedCard NewFormCard(string title, (string Label, RoundedTextBox Box)[] rows, GoldButton button)
        {
            var card = new RoundedCard { Dock = DockStyle.Fill, Margin = Padding.Empty };
            TableLayoutPanel layout = Grid("100%", $"{BandHeight},100%,{ButtonRowHeight}");
            layout.Controls.Add(NewBand(title), 0, 0);

            TableLayoutPanel fields = Grid("34%,66%", string.Join(",", rows.Select(_ => "100%")));
            fields.Padding = new Padding(Dp(SideInset), Dp(6), Dp(SideInset), 0);
            for (int i = 0; i < rows.Length; i++)
            {
                fields.Controls.Add(NewLabel(rows[i].Label, Style.FieldLabel, AppTheme.TextDark, ContentAlignment.MiddleLeft), 0, i);
                RoundedTextBox box = rows[i].Box;
                box.Anchor = AnchorStyles.Left | AnchorStyles.Right;                   
                box.Height = Dp(FieldHeight);
                box.Margin = Padding.Empty;
                fields.Controls.Add(box, 1, i);
            }
            layout.Controls.Add(fields, 0, 1);

            button.Anchor = AnchorStyles.Right;
            button.Margin = new Padding(0, 0, Dp(SideInset), 0);
            TableLayoutPanel buttonRow = Grid("100%", "100%");
            buttonRow.Controls.Add(button, 0, 0);
            layout.Controls.Add(buttonRow, 0, 2);

            card.Controls.Add(layout);
            return card;
        }

       
        private static class Style
        {
            public static readonly Color Card = Color.FromArgb(247, 243, 232);
            public static readonly Color CardBottom = Color.FromArgb(250, 233, 212);   // đáy thẻ Hồ sơ (đỉnh thẻ dùng Card)
            public static readonly Color CardBorder = Color.FromArgb(228, 219, 202);
            public static readonly Color Band = Color.FromArgb(225, 199, 135);          // dải tiêu đề của thẻ
            public static readonly Color Muted = Color.FromArgb(120, 112, 98);
            public static readonly Color FieldFill = Color.White;
            public static readonly Color FieldReadOnly = Color.FromArgb(240, 236, 226);
            public static readonly Color FieldBorder = Color.FromArgb(226, 217, 198);
            public static readonly Color ButtonDown = Color.FromArgb(176, 132, 42);
            public static readonly Color ButtonDisabled = Color.FromArgb(214, 205, 188);

            public static readonly Font PageTitle = new("Segoe UI", 20F, FontStyle.Bold);
            public static readonly Font PageSubtitle = new("Segoe UI", 8.5F);
            public static readonly Font BandTitle = new("Segoe UI", 12.5F, FontStyle.Bold);
            public static readonly Font DisplayName = new("Segoe UI", 13F, FontStyle.Bold);
            public static readonly Font FieldLabel = new("Segoe UI", 10F, FontStyle.Bold);
            public static readonly Font Field = new("Segoe UI", 10F);
            public static readonly Font Small = new("Segoe UI", 9F);
            public static readonly Font Button = new("Segoe UI", 9.5F, FontStyle.Bold);

            
            public static GraphicsPath RoundedRect(RectangleF r, float radius)
            {
                float d = Math.Max(1f, Math.Min(radius * 2f, Math.Min(r.Width, r.Height)));
                var path = new GraphicsPath();
                path.AddArc(r.X, r.Y, d, d, 180, 90);
                path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
                return path;
            }
        }

       
        private sealed class EllipsisLabel : Control
        {
            public EllipsisLabel()
            {
                SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint
                         | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
                BackColor = Color.Transparent;
            }

            protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, ForeColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis
                    | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
            }
        }

        
        private sealed class GoldButton : Control
        {
            private bool _hot, _down;

            public GoldButton()
            {
                SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint
                         | ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.SupportsTransparentBackColor, true);
                BackColor = Color.Transparent;
                ForeColor = Color.White;
                Font = Style.Button;
                Cursor = Cursors.Hand;
                TabStop = true;
            }

            protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hot = true; Invalidate(); }
            protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hot = _down = false; Invalidate(); }
            protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); _down = true; Focus(); Invalidate(); }
            protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); _down = false; Invalidate(); }
            protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }
            protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
            protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }

            protected override bool IsInputKey(Keys keyData) => keyData is Keys.Enter or Keys.Space || base.IsInputKey(keyData);

            protected override void OnKeyUp(KeyEventArgs e)
            {
                base.OnKeyUp(e);
                if (e.KeyCode is Keys.Space or Keys.Enter) OnClick(EventArgs.Empty);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                if (Width < 6 || Height < 6) return;
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                Color fill = !Enabled ? Style.ButtonDisabled : _down ? Style.ButtonDown : _hot ? ControlPaint.Dark(AppTheme.MenuActiveBg, 0.08f) : AppTheme.MenuActiveBg;
                var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
                using (GraphicsPath path = Style.RoundedRect(rect, rect.Height / 2f))
                using (var brush = new SolidBrush(fill))
                    g.FillPath(brush, path);
                if (Focused && ShowFocusCues)                               // đường chấm trắng khi chọn bằng phím Tab
                {
                    using GraphicsPath path = Style.RoundedRect(RectangleF.Inflate(rect, -2.5f, -2.5f), (rect.Height - 5f) / 2f);
                    using var pen = new Pen(Color.FromArgb(200, 255, 255, 255), 1f) { DashStyle = DashStyle.Dot };
                    g.DrawPath(pen, path);
                }
                TextRenderer.DrawText(g, Text, Font, ClientRectangle, ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
            }
        }

            private sealed class RoundedTextBox : Control
        {
            private readonly TextBox _box = new() { BorderStyle = BorderStyle.None, Font = Style.Field, ForeColor = AppTheme.TextDark, BackColor = Style.FieldFill };
            private bool _readOnly;

            public RoundedTextBox()
            {
                SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint
                         | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
                BackColor = Color.Transparent;
                TabStop = false;                                            // phím Tab dừng ở TextBox bên trong, không dừng ở vỏ
                Controls.Add(_box);
                _box.GotFocus += (_, _) => Invalidate();
                _box.LostFocus += (_, _) => Invalidate();
                _box.TextChanged += (_, _) => OnTextChanged(EventArgs.Empty);
                _box.KeyDown += (_, e) =>
                {
                    if (e.KeyCode != Keys.Enter) return;
                    e.SuppressKeyPress = true;                              // không kêu "ting" của Windows
                    EnterPressed?.Invoke(this, EventArgs.Empty);
                };
            }

            public event EventHandler? EnterPressed;

            [System.Diagnostics.CodeAnalysis.AllowNull]
            public override string Text { get => _box.Text; set => _box.Text = value ?? ""; }

            public int MaxLength { get => _box.MaxLength; set => _box.MaxLength = value; }
            public bool IsPassword { get => _box.UseSystemPasswordChar; set => _box.UseSystemPasswordChar = value; }

            public bool IsReadOnly
            {
                get => _readOnly;
                set
                {
                    _readOnly = value;
                    _box.ReadOnly = value;
                    _box.TabStop = !value;
                    _box.BackColor = value ? Style.FieldReadOnly : Style.FieldFill;   // ReadOnly tự đổi màu nên phải gán lại
                    Cursor = value ? Cursors.Default : Cursors.IBeam;
                    Invalidate();
                }
            }

            /// <summary>Đưa con trỏ vào ô và chọn hết chữ.</summary>
            public void FocusAndSelect()
            {
                _box.Focus();
                _box.SelectAll();
            }

            protected override void OnLayout(LayoutEventArgs e)
            {
                base.OnLayout(e);
                int pad = LogicalToDeviceUnits(12);
                _box.Width = Math.Max(10, Width - 2 * pad);
                _box.Location = new Point(pad, Math.Max(0, (Height - _box.Height) / 2));
            }

            protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); if (!_readOnly) _box.Focus(); }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                if (Width < 6 || Height < 6) return;
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                bool focused = _box.Focused && !_readOnly;
                var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
                using GraphicsPath path = Style.RoundedRect(rect, LogicalToDeviceUnits(8));
                using (var fill = new SolidBrush(_readOnly ? Style.FieldReadOnly : Style.FieldFill)) g.FillPath(fill, path);
                using var pen = new Pen(focused ? AppTheme.MenuActiveBg : Style.FieldBorder, focused ? 1.6f : 1f);
                g.DrawPath(pen, path);
            }
        }

        private sealed class RoundedCard : Panel
        {
            private const int Radius = 16;

            public Color? GradientBottom { get; init; }

            public RoundedCard()
            {
                DoubleBuffered = true;
                ResizeRedraw = true;
                BackColor = Style.Card;
                Padding = new Padding(1);                                
            }

            protected override void OnPaintBackground(PaintEventArgs e)
            {
                if (GradientBottom is not { } bottom || Width < 2 || Height < 2) { base.OnPaintBackground(e); return; }
                using var brush = new LinearGradientBrush(ClientRectangle, BackColor, bottom, LinearGradientMode.Vertical);
                e.Graphics.FillRectangle(brush, ClientRectangle);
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
                using var pen = new Pen(Style.CardBorder, 1.2F);
                using GraphicsPath path = AppTheme.CreateRoundPath(new Rectangle(0, 0, Width - 1, Height - 1), Radius);
                e.Graphics.DrawPath(pen, path);
            }
        }

        
        private sealed class AvatarPicture : Control
        {
            private Image? _image;
            private Bitmap? _scaled;                                        // ảnh đã cắt vuông và thu đúng cỡ, chỉ tính lại khi đổi ảnh hoặc đổi cỡ

            public AvatarPicture()
            {
                SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint
                         | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            }

            /// Gán ảnh 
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

            private void DropCache()
            {
                _scaled?.Dispose();
                _scaled = null;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                int pen = Math.Max(2, LogicalToDeviceUnits(2));
                int d = Math.Min(Width, Height) - pen;
                if (d < 8) return;
                var rect = new Rectangle((Width - d) / 2, (Height - d) / 2, d, d);
                Graphics g = e.Graphics;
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
                    using var empty = new SolidBrush(AppTheme.MenuInactiveBg);
                    g.FillEllipse(empty, rect);
                }
                using var border = new Pen(AppTheme.MenuActiveBg, pen);
                g.DrawEllipse(border, rect);
            }

            /// Phóng ảnh phủ kín hình vuông
            private static Bitmap CoverScale(Image source, int d)
            {
                var bitmap = new Bitmap(d, d);
                using Graphics g = Graphics.FromImage(bitmap);
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                float scale = Math.Max(d / (float)source.Width, d / (float)source.Height);
                float w = source.Width * scale, h = source.Height * scale;
                g.DrawImage(source, (d - w) / 2f, (d - h) / 2f, w, h);
                return bitmap;
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing) { _image?.Dispose(); _scaled?.Dispose(); }
                base.Dispose(disposing);
            }
        }
    }
}
