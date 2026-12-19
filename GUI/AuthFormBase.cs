using System;
using System.Drawing;
using System.Windows.Forms;
using FloristStudio.SharedUI.Design;

namespace QuanLiCuaHangHoa.GUI
{
    // Khung chung cho form Đăng nhập / Đăng ký: nền hoa + logo + thẻ giữa màn hình
    public abstract class AuthFormBase : Form
    {
        protected readonly Panel Card = new();
        private readonly PictureBox _logo = new();
        private readonly bool _logoOnTop;

        protected AuthFormBase(string title, string backgroundImage, bool logoOnTop, int cardHeight)
        {
            _logoOnTop = logoOnTop;

            Text = title;
            Size = AppTheme.WindowDefaultSize;
            MinimumSize = AppTheme.WindowMinSize;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = AppTheme.MainContentBg;
            Font = AppTheme.FontBody;
            DoubleBuffered = true;

            // Ảnh nền hoa (đặt trong Resources\Images\flowers\, thiếu ảnh thì dùng nền kem)
            BackgroundImage = AppTheme.LoadImageFromFile(backgroundImage);
            BackgroundImageLayout = ImageLayout.Stretch;

            // Logo Florist Studio
            _logo.Size = new Size(110, 70);
            _logo.SizeMode = PictureBoxSizeMode.Zoom;
            _logo.BackColor = Color.Transparent;
            AppTheme.SetPictureBoxImage(_logo, @"Logo\logo_tachnen.png");
            Controls.Add(_logo);

            // Thẻ trắng kem ở giữa
            Card.Size = new Size(320, cardHeight);
            Card.BackColor = Color.FromArgb(250, 238, 218);
            Controls.Add(Card);
            Card.BringToFront();

            Resize += (s, e) => SapXepViTri();
            Load += (s, e) =>
            {
                SapXepViTri();
                AppTheme.ApplyRoundedRegion(Card, 12);
            };
        }

        private void SapXepViTri()
        {
            Card.Location = new Point((ClientSize.Width - Card.Width) / 2,
                                      (ClientSize.Height - Card.Height) / 2);
            _logo.Location = _logoOnTop
                ? new Point(ClientSize.Width - _logo.Width - 40, 30)
                : new Point(ClientSize.Width - _logo.Width - 40, ClientSize.Height - _logo.Height - 40);
        }

        // ---------- Các hàm tạo control nhanh ----------

        protected void ThemTieuDe(string text)
        {
            Card.Controls.Add(new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = AppTheme.TextDark,
                BackColor = Color.FromArgb(252, 224, 170),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(40, 20),
                Size = new Size(240, 36)
            });
        }

        protected TextBox ThemOnhap(string nhan, int top, bool laMatKhau)
        {
            Card.Controls.Add(new Label
            {
                Text = nhan,
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                ForeColor = AppTheme.TextDark,
                Location = new Point(40, top)
            });

            var txt = new TextBox
            {
                Location = new Point(40, top + 22),
                Size = new Size(240, 27),
                UseSystemPasswordChar = laMatKhau,
                BorderStyle = BorderStyle.FixedSingle
            };
            Card.Controls.Add(txt);
            return txt;
        }

        protected Button ThemNut(string text, int top)
        {
            var btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(232, 99, 107),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(110, 32),
                Location = new Point((Card.Width - 110) / 2, top),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            Card.Controls.Add(btn);
            AcceptButton = btn; // nhấn Enter = bấm nút
            return btn;
        }

        protected LinkLabel ThemLink(string text, int top)
        {
            var lnk = new LinkLabel
            {
                Text = text,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 8.5F),
                LinkColor = AppTheme.BrandGold,
                Location = new Point(0, top),
                Size = new Size(Card.Width, 22),
                Cursor = Cursors.Hand
            };
            Card.Controls.Add(lnk);
            return lnk;
        }
    }
}
