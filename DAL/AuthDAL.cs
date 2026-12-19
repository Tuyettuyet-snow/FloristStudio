using System;
using System.Collections.Generic;
using System.Linq;
using QuanLiCuaHangHoa.BLL;

namespace QuanLiCuaHangHoa.DAL
{
    // Lưu tài khoản trên RAM (giống ProfileDAL). Sau này thay bằng SqlCommand.
    public class AuthDAL
    {
        private static readonly List<(string Email, string PasswordHash)> _users = new()
        {
            // Tài khoản mẫu: Email123@gmail.com / 123456
            ("Email123@gmail.com", PasswordHasher.Hash("123456"))
        };

        public bool EmailTonTai(string email)
        {
            return _users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }

        public void ThemTaiKhoan(string email, string passwordHash)
        {
            _users.Add((email, passwordHash));
        }

        public string? LayHashTheoEmail(string email)
        {
            var u = _users.FirstOrDefault(x => x.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
            return u.Email == null ? null : u.PasswordHash;
        }
    }
}
