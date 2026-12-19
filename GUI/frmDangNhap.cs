using System;
using System.Windows.Forms;
using QuanLiCuaHangHoa.BLL;

namespace QuanLiCuaHangHoa.GUI
{
    public class frmDangNhap : AuthFormBase
    {
        private readonly AuthBLL _bll = new();
        private readonly TextBox txtEmail;
        private readonly TextBox txtMatKhau;

        public frmDangNhap() : base("Đăng nhập", @"flowers\bg_dangnhap", logoOnTop: false, cardHeight: 290)
        {
            ThemTieuDe("Đăng nhập");
            txtEmail = ThemOnhap("Email:", 80, false);
            txtMatKhau = ThemOnhap("Mật khẩu:", 140, true);

            var btnLogin = ThemNut("LOGIN", 210);
            btnLogin.Click += BtnLogin_Click;

            var lnkDangKy = ThemLink("Chưa có tài khoản? Đăng ký", 255);
            lnkDangKy.LinkClicked += (s, e) =>
            {
                Hide();
                using var f = new frmDangKy();
                f.ShowDialog();
                Show();
            };
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string? loi = _bll.DangNhap(txtEmail.Text, txtMatKhau.Text);
            if (loi != null)
            {
                MessageBox.Show(loi, "Đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK; // báo cho Program.cs biết đã đăng nhập đúng
            Close();
        }
    }
}
