
using System;
using System.Windows.Forms;
using QuanLiCuaHangHoa.GUI;

namespace FloristStudio.SharedUI
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Lặp lại quy trình đăng nhập sau khi đăng xuất
            while (true)
            {
                // Bước 1: Mở màn hình đăng nhập
                using (frmDangNhap login = new frmDangNhap())
                {
                    DialogResult result = login.ShowDialog();

                    // Người dùng đóng form hoặc đăng nhập không thành công
                    if (result != DialogResult.OK)
                        return;
                }

                // Bước 2: Đăng nhập thành công, mở giao diện chính
                using (MainShellForm mainForm = new MainShellForm())
                {
                    Application.Run(mainForm);

                    // Đóng ứng dụng nếu không phải do đăng xuất
                    if (!mainForm.LogoutRequested)
                        return;
                }

                // Nếu đăng xuất, vòng lặp quay lại frmDangNhap
            }
        }
    }
}
