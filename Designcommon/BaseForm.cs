using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace FloristStudio.SharedUI.Design
{
    public class BaseForm : Form, INavigator
    {
        // ================= [ĐƯỜNG DẪN ẢNH LOGO & ICON] =================
        protected virtual string LogoFileName => @"Logo\logo_tachnen.png";
        protected virtual string IconTrangChu => @"icons\Home Page.png";
        protected virtual string IconSanPham => @"icons\Lotus.png";
        protected virtual string IconKhoHang => @"icons\New Product.png";
        protected virtual string IconDonHang => @"icons\Shopping Cart.png";
        protected virtual string IconKhachHang => @"icons\Group.png";
        protected virtual string IconCaiDat => @"icons\Settings.png";

        // ================= [CÁC KHUNG BỐ CỤC CHÍNH] =================
        protected Panel PnlSidebar { get; private set; } = null!;
        protected Panel PnlContentHost { get; private set; } = null!;

        protected PictureBox PicLogo { get; private set; } = null!;
        protected Button BtnTrangChu { get; private set; } = null!;
        protected Button BtnSanPham { get; private set; } = null!;
        protected Button BtnKhoHang { get; private set; } = null!;
        protected Button BtnDonHang { get; private set; } = null!;
        protected Button BtnKhachHang { get; private set; } = null!;
        protected Button BtnHoSoCaiDat { get; private set; } = null!;
        protected Panel PnlDivider { get; private set; } = null!;
        protected Button BtnDangXuat { get; private set; } = null!;

        private readonly Dictionary<MenuPageKey, Button> _buttons = new Dictionary<MenuPageKey, Button>();
        private readonly Dictionary<MenuPageKey, Func<BasePage>> _pageFactories = new Dictionary<MenuPageKey, Func<BasePage>>();
        private readonly Dictionary<MenuPageKey, BasePage> _pageCache = new Dictionary<MenuPageKey, BasePage>();

        public BaseForm()
        {
            ConfigureForm();
            BuildLayout();
            BindMenuEvents();
            HighlightMenu(MenuPageKey.TrangChu);
        }

        private void ConfigureForm()
        {
            Text = "Florist Studio";
            ClientSize = AppTheme.WindowDefaultSize;  
            MinimumSize = AppTheme.WindowMinSize;     
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.Sizable;
            BackColor = AppTheme.MainContentBg;
            Font = AppTheme.FontBody;
            DoubleBuffered = true;
            ApplyWindowIcon();
        }

        private void ApplyWindowIcon()
        {
            // [Logo]cửa sổ
            string icoPath = Path.Combine(AppContext.BaseDirectory, "Resources", "Images", "icons", "1.ico");
            if (File.Exists(icoPath))
            {
                Icon = new Icon(icoPath);
            }
        }

        private void BuildLayout()
        {
            // 1. SIDEBAR TRÁI (240 x 720)
            PnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = AppTheme.SidebarWidth, 
                BackColor = AppTheme.SidebarBg
            };
            PicLogo = new PictureBox
            {
                Size = new Size(310, 231),
                Location = new Point(-35, 13),
                BackColor = Color.Transparent,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            AppTheme.SetPictureBoxImage(PicLogo, LogoFileName);

            // 2. CÁC NÚT MENU
            int btnX = 12;
            int btnW = AppTheme.SidebarWidth - (btnX * 2); 
            int btnH = AppTheme.MenuButtonHeight;          
            int startY = 234;
            int gapY = 54;                                
            BtnTrangChu = CreateMenuItem("Trang Chủ", IconTrangChu, new Size(btnW, btnH), true);
            BtnSanPham = CreateMenuItem("Sản phẩm", IconSanPham, new Size(btnW, btnH), false);
            BtnKhoHang = CreateMenuItem("Kho hàng", IconKhoHang, new Size(btnW, btnH), false);
            BtnDonHang = CreateMenuItem("Đơn hàng", IconDonHang, new Size(btnW, btnH), false);
            BtnKhachHang = CreateMenuItem("Khách hàng", IconKhachHang, new Size(btnW, btnH), false);
            BtnHoSoCaiDat = CreateMenuItem("Hồ sơ & Cài đặt", IconCaiDat, new Size(btnW, btnH), false);

            BtnTrangChu.Location = new Point(btnX, startY);
            BtnSanPham.Location = new Point(btnX, startY + gapY);
            BtnKhoHang.Location = new Point(btnX, startY + gapY * 2);
            BtnDonHang.Location = new Point(btnX, startY + gapY * 3);
            BtnKhachHang.Location = new Point(btnX, startY + gapY * 4);
            BtnHoSoCaiDat.Location = new Point(btnX, startY + gapY * 5);

            _buttons[MenuPageKey.TrangChu] = BtnTrangChu;
            _buttons[MenuPageKey.SanPham] = BtnSanPham;
            _buttons[MenuPageKey.KhoHang] = BtnKhoHang;
            _buttons[MenuPageKey.DonHang] = BtnDonHang;
            _buttons[MenuPageKey.KhachHang] = BtnKhachHang;
            _buttons[MenuPageKey.HoSoCaiDat] = BtnHoSoCaiDat;

            // 3. 
            PnlDivider = new Panel
            {
                Size = new Size(btnW - 24, 1), 
                BackColor = AppTheme.DividerColor
            };

            BtnDangXuat = new Button
            {
                Text = "Đăng Xuất",
                Font = AppTheme.FontMenu,
                ForeColor = AppTheme.TextDark,
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(btnW, 40),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand,
                UseMnemonic = false
            };
            BtnDangXuat.FlatAppearance.BorderSize = 0;
            BtnDangXuat.FlatAppearance.MouseOverBackColor = AppTheme.MenuInactiveBg;
            BtnDangXuat.SizeChanged += (s, e) => AppTheme.ApplyRoundedRegion(BtnDangXuat, AppTheme.MenuCornerRadius);
            AppTheme.ApplyRoundedRegion(BtnDangXuat, AppTheme.MenuCornerRadius);

            
            PnlSidebar.Controls.AddRange(new Control[]
            {
                PicLogo,
                BtnTrangChu, BtnSanPham, BtnKhoHang,
                BtnDonHang, BtnKhachHang, BtnHoSoCaiDat,
                PnlDivider, BtnDangXuat
            });
            PicLogo.SendToBack(); 

            PnlSidebar.Resize += (s, e) => LayoutBottomLogout();
            LayoutBottomLogout();

            // 4. VÙNG NỘI DUNG CHÍNH BÊN PHẢI 
            PnlContentHost = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.MainContentBg
            };

            Controls.Add(PnlContentHost);
            Controls.Add(PnlSidebar);
        }

        private Button CreateMenuItem(string text, string iconFile, Size size, bool isActive)
        {
            Button btn = AppTheme.CreateMenuButton(text, iconFile, size, isActive, iconSize: 22);
            btn.Padding = new Padding(14, 0, 10, 0);
            btn.UseMnemonic = false;
            return btn;
        }

        private void LayoutBottomLogout()
        {
            if (PnlSidebar == null || PnlDivider == null || BtnDangXuat == null) return;

            int sidebarWidth = PnlSidebar.ClientSize.Width;   
            int sidebarHeight = PnlSidebar.ClientSize.Height; 
            int btnW = sidebarWidth - 24;                     

            int minTopAfterLastMenu = BtnHoSoCaiDat.Bottom + 28;
            int desiredLogoutTop = Math.Max(minTopAfterLastMenu, sidebarHeight - 88);

            PnlDivider.Size = new Size(btnW - 24, 1);
            PnlDivider.Location = new Point((sidebarWidth - PnlDivider.Width) / 2, desiredLogoutTop - 22);

            BtnDangXuat.Size = new Size(btnW, 40);
            BtnDangXuat.Location = new Point(12, desiredLogoutTop);
        }

        private void BindMenuEvents()
        {
            BtnTrangChu.Click += (s, e) => NavigateTo(MenuPageKey.TrangChu);
            BtnSanPham.Click += (s, e) => NavigateTo(MenuPageKey.SanPham);
            BtnKhoHang.Click += (s, e) => NavigateTo(MenuPageKey.KhoHang);
            BtnDonHang.Click += (s, e) => NavigateTo(MenuPageKey.DonHang);
            BtnKhachHang.Click += (s, e) => NavigateTo(MenuPageKey.KhachHang);
            BtnHoSoCaiDat.Click += (s, e) => NavigateTo(MenuPageKey.HoSoCaiDat);

            BtnDangXuat.Click += (s, e) =>
            {
                if (FindForm() is FloristStudio.SharedUI.MainShellForm mainForm)
                {
                    mainForm.RequestLogout();
                }
                else
                {
                    MessageBox.Show(
                        "Không tìm thấy cửa sổ chính để đăng xuất.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            };
        }

        protected void RegisterPage(MenuPageKey key, Func<BasePage> factory)
        {
            _pageFactories[key] = factory;
        }

        public void NavigateTo(MenuPageKey pageKey)
        {
            HighlightMenu(pageKey);

            if (!_pageCache.TryGetValue(pageKey, out BasePage? page))
            {
                if (_pageFactories.TryGetValue(pageKey, out var factory))
                {
                    page = factory();
                    page.SetNavigator(this);
                    _pageCache[pageKey] = page;
                }
            }

            PnlContentHost.SuspendLayout();
            PnlContentHost.Controls.Clear();

            if (page != null)
            {
                page.Dock = DockStyle.Fill;
                PnlContentHost.Controls.Add(page);
            }

            PnlContentHost.ResumeLayout();
        }

        private void HighlightMenu(MenuPageKey activeKey)
        {
            foreach (var item in _buttons)
            {
                AppTheme.SetMenuButtonState(item.Value, item.Key == activeKey);
            }
        }
    }
}