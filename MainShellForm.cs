
using System;
using System.Windows.Forms;
using FloristStudio.SharedUI.Design;
using QuanLiCuaHangHoa.GUI;

namespace FloristStudio.SharedUI
{
    public class MainShellForm : BaseForm
    {
        public MainShellForm()
        {
            InitializePages();
        }

        private void InitializePages()
        {
            // Trang chủ
            RegisterPage(
                MenuPageKey.TrangChu,
                () => new HomePage()
            );

            // Trang Hồ sơ và Cài đặt
            RegisterPage(
                MenuPageKey.HoSoCaiDat,
                () => new ProfilePage()
            );

            // Mở trang chủ khi khởi động
            NavigateTo(MenuPageKey.TrangChu);
        }
    }
}
