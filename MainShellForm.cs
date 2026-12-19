
using System;
using System.Windows.Forms;

using FloristStudio.SharedUI.Design;
using QuanLiCuaHangHoa.GUI;
using QuanLiCuaHangHoa.GUI.KhachHang;
using QuanLiCuaHangHoa.GUI.KhoHang;
using QuanLiCuaHangHoa.GUI.SanPham;
using QuanLiCuaHangHoa.GUI.TaoDon;

namespace FloristStudio.SharedUI
{
    public class MainShellForm : BaseForm
    {
        // Xác định người dùng có yêu cầu đăng xuất hay không
        public bool LogoutRequested { get; private set; } = false;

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

            // Hồ sơ và cài đặt
            RegisterPage(
                MenuPageKey.HoSoCaiDat,
                () => new ProfilePage()
            );

            // Đơn hàng
            RegisterPage(
                MenuPageKey.DonHang,
                () => new UcTaoDon()
            );

            // Khách hàng
            RegisterPage(
                MenuPageKey.KhachHang,
                () => new UcKhachHang()
            );

            // Sản phẩm
            RegisterPage(
                MenuPageKey.SanPham,
                () => new SanPhamPage()
            );

            // Kho hàng
            RegisterPage(
                MenuPageKey.KhoHang,
                () => new KhoHangPage()
            );

            // Mở trang chủ
            NavigateTo(MenuPageKey.TrangChu);
        }

        // Hàm xử lý đăng xuất
        public void RequestLogout()
        {
            if (LogoutRequested)
                return;

            DialogResult result = MessageBox.Show(
                this,
                "Bạn có chắc chắn muốn đăng xuất không?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            LogoutRequested = true;

            // Đóng MainShellForm để Program mở lại frmDangNhap
            Close();
        }
    }
}
