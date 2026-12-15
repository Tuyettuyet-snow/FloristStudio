using System;
using System.ComponentModel;
using System.Windows.Forms;
using FloristStudio.SharedUI.Design;
using QuanLiCuaHangHoa.BLL;

namespace QuanLiCuaHangHoa.GUI
{
    public partial class HomePage : BasePage
    {
        private readonly DashboardService _service = new();
        private StatPeriod _period = StatPeriod.Day;
        private string? _avatarPath;                         

        public HomePage()
        {
            BuildUi();                                       
            WireEvents();
        }

        private void WireEvents()
        {
            foreach (var (period, button) in _periodButtons)
                button.Click += (_, _) => SelectPeriod(period);

            _avatar.Click += (_, _) => OnAvatarClick();
            _topProducts.ProductClicked += (_, productId) => OnProductClicked(productId);
        }

       
        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);
            if (Parent != null && LicenseManager.UsageMode != LicenseUsageMode.Designtime) RefreshDashboard();
        }

        private void SelectPeriod(StatPeriod period)
        {
            _period = period;
            HighlightPeriod(period);
            RefreshDashboard();
        }

        public void RefreshDashboard()
        {
            DashboardSnapshot snapshot;
            try
            {
                snapshot = _service.GetDashboardSnapshot(_period);      
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được dữ liệu Trang chủ.\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ShowAvatar(snapshot.AvatarImagePath);
            for (int i = 0; i < _kpiCards.Count && i < snapshot.Kpis.Count; i++)
                _kpiCards[i].Show(snapshot.Kpis[i]);
            _chart.SetData(snapshot.ChartPoints);
            _topProducts.Show(snapshot.TopProducts);
        }

        private void ShowAvatar(string path)
        {
            if (path == _avatarPath) return;
            _avatarPath = path;
            _avatar.Image = AppTheme.LoadImageFromFile(path);           
        }

        private void OnAvatarClick()
        {
            if (Navigator != null) Navigator.NavigateTo(MenuPageKey.HoSoCaiDat);
            else MessageBox.Show("Chưa liên kết trang Hồ sơ & Cài đặt trong MainShellForm.", "Thông báo");
        }

        private void OnProductClicked(int productId)
        {
            Navigator?.NavigateTo(MenuPageKey.SanPham);
        }
    }
}