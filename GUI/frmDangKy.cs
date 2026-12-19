using System;
using System.Windows.Forms;
using QuanLiCuaHangHoa.BLL;

namespace QuanLiCuaHangHoa.GUI
{
    public class frmDangKy : AuthFormBase
    {
        private readonly AuthBLL _bll = new();
        private readonly TextBox txtEmail;
        private readonly TextBox txtMatKhau;
        private readonly TextBox txtNhapLai;

        public frmDangKy() : base("Đăng ký", @"flowers\bg_dangky", logoOnTop: true, cardHeight: 370)
        {
            ThemTieuDe("Đăng ký tài khoản");
            txtEmail = ThemOnhap("Email:", 80, false);
            txtMatKhau = ThemOnhap("Mật khẩu:", 140, true);
            txtNhapLai = ThemOnhap("Nhập lại mật khẩu:", 200, true);

            var btnEnter = ThemNut("ENTER", 270);
            btnEnter.Click += BtnEnter_Click;

            var lnkDangNhap = ThemLink("Đã có tài khoản? Đăng nhập", 315);
            lnkDangNhap.LinkClicked += (s, e) => Close(); // quay lại form đăng nhập
        }

        private void BtnEnter_Click(object? sender, EventArgs e)
        {
            string? loi = _bll.DangKy(txtEmail.Text, txtMatKhau.Text, txtNhapLai.Text);
            if (loi != null)
            {
                MessageBox.Show(loi, "Đăng ký", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Đăng ký thành công! Hãy đăng nhập.", "Đăng ký");
            Close();
        }
    }
}
