using FloristStudio.SharedUI.Design;
using QuanLiCuaHangHoa.GUI;
using QuanLiCuaHangHoa.GUI.KhachHang;
using QuanLiCuaHangHoa.GUI.KhoHang;
using QuanLiCuaHangHoa.GUI.SanPham;
using QuanLiCuaHangHoa.GUI.TaoDon;
using System;
using System.Windows.Forms;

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
            RegisterPage(MenuPageKey.TrangChu,() => new HomePage()
            );

            // Trang Hồ sơ và Cài đặt
            RegisterPage( MenuPageKey.HoSoCaiDat,() => new ProfilePage()
            );
            // Trang đơn hàng và khách hàng
            RegisterPage(MenuPageKey.DonHang, () => new UcTaoDon());
            RegisterPage(MenuPageKey.KhachHang, () => new UcKhachHang());


            // Đăng ký 2 màn hình của Giang vào khung điều hướng chung
            RegisterPage(MenuPageKey.SanPham, () => new SanPhamPage());
            RegisterPage(MenuPageKey.KhoHang, () => new KhoHangPage());


            // Mở trang chủ khi khởi động
            NavigateTo(MenuPageKey.TrangChu);
        }
    }
}
