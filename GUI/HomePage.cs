
#nullable enable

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

        private bool _isRefreshing;

        

        public HomePage()
        {
            BuildUi();
            WireEvents();
        }

       
        private void WireEvents()
        {
            // Sự kiện chuyển đổi kỳ thống kê
            foreach (var item in _periodButtons)
            {
                StatPeriod period = item.Key;
                Button button = item.Value;

                button.Click += (_, _) =>
                {
                    SelectPeriod(period);
                };
            }

            // Sự kiện nhấn avatar
            _avatar.Click += (_, _) =>
            {
                OnAvatarClick();
            };

            // Sự kiện chọn sản phẩm bán chạy
            _topProducts.ProductClicked += productId =>
            {
                OnProductClicked(productId);
            };
        }

     
        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);

            if (Parent == null)
                return;

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            if (!IsDisposed && !Disposing)
            {
                RefreshDashboard();
            }
        }

       

        public void RefreshDashboard()
        {
            if (IsDisposed || Disposing || _isRefreshing)
                return;

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            _isRefreshing = true;

            try
            {
                // Lấy dữ liệu từ tầng nghiệp vụ BLL
                DashboardSnapshot snapshot =
                    _service.GetDashboardSnapshot(_period);

                if (snapshot == null)
                    return;

                 ShowAvatar(snapshot.AvatarImagePath);

                                int count = Math.Min(
                    _kpiCards.Count,
                    snapshot.Kpis.Count);

                for (int i = 0; i < count; i++)
                {
                    _kpiCards[i].UpdateData(snapshot.Kpis[i]);
                }

                              _chart.SetData(snapshot.ChartPoints);

                _topProducts.UpdateData(snapshot.TopProducts);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    FindForm(),
                    "Không thể tải dữ liệu Trang chủ.\n\n" + ex.Message,
                    "Lỗi tải dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            finally
            {
                _isRefreshing = false;
            }
        }

       

        private void SelectPeriod(StatPeriod period)
        {
            if (_period == period)
                return;

            _period = period;

            // Đổi màu nút đang được chọn
            HighlightPeriod(period);

            // Tải lại thống kê theo kỳ mới
            RefreshDashboard();
        }

      
        private void ShowAvatar(string? path)
        {
            if (string.Equals(
                path,
                _avatarPath,
                StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            _avatarPath = path;

            if (string.IsNullOrWhiteSpace(path))
            {
                _avatar.Image = null;
                return;
            }

            // AvatarBox tự quản lý và giải phóng ảnh cũ
            _avatar.Image = AppTheme.LoadImageFromFile(path);
        }

              private void OnAvatarClick()
        {
            if (Navigator != null)
            {
                Navigator.NavigateTo(MenuPageKey.HoSoCaiDat);
                return;
            }

            MessageBox.Show(
                FindForm(),
                "Chưa liên kết trang Hồ sơ & Cài đặt trong MainShellForm.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

                private void OnProductClicked(int productId)
        {
            if (Navigator != null)
            {
                Navigator.NavigateTo(MenuPageKey.SanPham);
                return;
            }

            MessageBox.Show(
                FindForm(),
                $"Bạn đã chọn sản phẩm có mã: {productId}.",
                "Thông tin sản phẩm",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
