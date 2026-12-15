using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace FloristStudio.SharedUI.Design
{
    public static class AppTheme
    {
        // ================= [KÍCH THƯỚC & BỐ CỤC CHUNG] =================
        public static readonly Size WindowDefaultSize = new Size(1280, 720); 
        public static readonly Size WindowMinSize = new Size(1024, 640);     
        public const int SidebarWidth = 240;
        public const int MenuButtonHeight = 42;
        public const int MenuCornerRadius = 15;

        // ================= [BẢNG MÀU] =================
        public static readonly Color MainContentBg = Color.FromArgb(251, 249, 244); 
        public static readonly Color SidebarBg = Color.FromArgb(245, 235, 220);    
        public static readonly Color DividerColor = Color.FromArgb(182, 168, 146); 

        public static readonly Color MenuActiveBg = Color.FromArgb(200, 155, 60); 
        public static readonly Color MenuInactiveBg = Color.FromArgb(223, 197, 136); 
        public static readonly Color MenuHoverBg = Color.FromArgb(210, 174, 92);  

        public static readonly Color TextDark = Color.FromArgb(36, 32, 26);    
        public static readonly Color TextLight = Color.White;                   
        public static readonly Color BrandGold = Color.FromArgb(196, 152, 58);     

        // ================= [FONT CHỮ CHUNG] =================
        public static readonly Font FontBrand = new Font("Georgia", 18F, FontStyle.Italic | FontStyle.Bold);
        public static readonly Font FontMenu = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        public static readonly Font FontPageTitle = new Font("Segoe UI", 18F, FontStyle.Bold);
        public static readonly Font FontBody = new Font("Segoe UI", 10F, FontStyle.Regular);

        // ================= [BO GÓC MƯỢT] =================
        public static void ApplyRoundedRegion(Control control, int radius)
        {
            if (control == null || control.Width <= 0 || control.Height <= 0) return;

            int r = Math.Min(radius, Math.Min(control.Width, control.Height) / 2);
            if (r <= 0) return;

            using GraphicsPath path = CreateRoundPath(new Rectangle(0, 0, control.Width, control.Height), r);
            control.Region = new Region(path);
        }

        public static GraphicsPath CreateRoundPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = Math.Max(2, radius * 2);
            d = Math.Min(d, Math.Min(Math.Max(2, rect.Width), Math.Max(2, rect.Height)));

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // ================= [NẠP ẢNH TỪ FILE] =================
        public static Image? LoadImageFromFile(string? fileNameOrPath, Size? resizeTo = null)
        {
            if (string.IsNullOrWhiteSpace(fileNameOrPath)) return null;

            string? path = ResolveFilePath(fileNameOrPath.Trim());
            if (path == null) return null;

            using Image raw = Image.FromFile(path);
            if (resizeTo.HasValue && resizeTo.Value.Width > 0 && resizeTo.Value.Height > 0)
            {
                Bitmap bmp = new Bitmap(resizeTo.Value.Width, resizeTo.Value.Height);
                using Graphics g = Graphics.FromImage(bmp);
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.Clear(Color.Transparent);
                g.DrawImage(raw, new Rectangle(0, 0, bmp.Width, bmp.Height));
                return bmp;
            }

            return new Bitmap(raw);
        }

        private static string? ResolveFilePath(string input)
        {
            if (File.Exists(input)) return input;

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string[] exts = { "", ".png", ".jpg", ".jpeg", ".webp", ".bmp", ".ico" };

            foreach (string ext in exts)
            {
                string file = input.EndsWith(ext, StringComparison.OrdinalIgnoreCase) ? input : input + ext;
                string[] candidates =
                {
                    Path.Combine(baseDir, "Resources", "Images", file),
                    Path.Combine(baseDir, "Resources", "Images", "Logo", file),
                    Path.Combine(baseDir, "Resources", "Images", "icons", file),
                    Path.Combine(baseDir, "Resources", "Images", "flowers", file),
                    Path.Combine(baseDir, "Resources", file),
                    Path.Combine(baseDir, file)
                };

                foreach (string c in candidates)
                {
                    if (File.Exists(c)) return c;
                }
            }

            return null;
        }

        public static void SetPictureBoxImage(PictureBox pic, string? fileNameOrPath)
        {
            if (pic == null) return;
            Image? img = LoadImageFromFile(fileNameOrPath);
            if (img != null)
            {
                pic.Image?.Dispose();
                pic.Image = img;
                pic.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        public static void SetButtonIcon(Button btn, string? iconFileName, int iconSize = 20)
        {
            if (btn == null) return;
            Image? img = LoadImageFromFile(iconFileName, new Size(iconSize, iconSize));
            if (img != null)
            {
                btn.Image?.Dispose();
                btn.Image = img;
                btn.ImageAlign = ContentAlignment.MiddleLeft;
                btn.TextImageRelation = TextImageRelation.ImageBeforeText;
            }
        }

        // ================= [TẠO NÚT MENU CÓ ẢNH ICON] =================
        public static Button CreateMenuButton(string text, string? iconFile, Size size, bool isActive = false, int iconSize = 20)
        {
            Color bg = isActive ? MenuActiveBg : MenuInactiveBg;
            Color fg = isActive ? TextDark : TextLight;

            Button btn = new Button
            {
                Text = text,
                Size = size,
                FlatStyle = FlatStyle.Flat,
                Font = FontMenu,
                TextAlign = ContentAlignment.MiddleLeft,
                ImageAlign = ContentAlignment.MiddleLeft,
                TextImageRelation = TextImageRelation.ImageBeforeText,
                Padding = new Padding(12, 0, 8, 0),
                BackColor = bg,
                ForeColor = fg,
                Cursor = Cursors.Hand,
                UseMnemonic = false
            };

            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = isActive ? MenuActiveBg : MenuHoverBg;

            SetButtonIcon(btn, iconFile, iconSize);

            btn.SizeChanged += (s, e) => ApplyRoundedRegion(btn, MenuCornerRadius);
            ApplyRoundedRegion(btn, MenuCornerRadius);
            return btn;
        }

        public static void SetMenuButtonState(Button btn, bool isActive)
        {
            if (btn == null) return;
            Color bg = isActive ? MenuActiveBg : MenuInactiveBg;
            Color fg = isActive ? TextDark : TextLight;

            btn.BackColor = bg;
            btn.ForeColor = fg;
            btn.FlatAppearance.MouseOverBackColor = isActive ? MenuActiveBg : MenuHoverBg;
            ApplyRoundedRegion(btn, MenuCornerRadius);
        }
    }
}