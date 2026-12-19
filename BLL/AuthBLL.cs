using System.Net.Mail;
using QuanLiCuaHangHoa.DAL;

namespace QuanLiCuaHangHoa.BLL
{
    public class AuthBLL
    {
        private readonly AuthDAL _dal = new();

        // Email của người đang đăng nhập (dùng ở các trang khác nếu cần)
        public static string EmailHienTai { get; private set; } = "";

        // Trả về null nếu thành công, ngược lại trả về nội dung lỗi
        public string? DangKy(string email, string matKhau, string nhapLai)
        {
            email = email.Trim();

            if (email == "" || matKhau == "" || nhapLai == "")
                return "Vui lòng nhập đầy đủ thông tin!";
            if (!MailAddress.TryCreate(email, out _))
                return "Email không hợp lệ!";
            if (matKhau.Length < 6)
                return "Mật khẩu phải có ít nhất 6 ký tự!";
            if (matKhau != nhapLai)
                return "Mật khẩu nhập lại không khớp!";
            if (_dal.EmailTonTai(email))
                return "Email này đã được đăng ký!";

            _dal.ThemTaiKhoan(email, PasswordHasher.Hash(matKhau));
            return null;
        }

        public string? DangNhap(string email, string matKhau)
        {
            email = email.Trim();

            if (email == "" || matKhau == "")
                return "Vui lòng nhập email và mật khẩu!";

            string? hash = _dal.LayHashTheoEmail(email);
            if (hash == null || !PasswordHasher.Verify(matKhau, hash))
                return "Email hoặc mật khẩu không đúng!";

            EmailHienTai = email;
            return null;
        }
    }
}
