
#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;

namespace QuanLiCuaHangHoa.DAL
{
    // =====================================================
    // MODEL DỮ LIỆU HỒ SƠ
    // =====================================================

    public sealed record UserProfileRecord(
        int UserId,
        string FullName,
        string Role,
        string Email,
        string PhoneNumber,
        string AvatarRelativePath,
        string PasswordHash
    );

    // =====================================================
    // PROFILE DAL - KHÔNG SỬ DỤNG DATABASE
    // Dữ liệu mẫu chỉ tồn tại trong thời gian chạy ứng dụng.
    // =====================================================

    public sealed class ProfileDAL
    {
        private static readonly object _lock = new();

        // Mật khẩu demo: 123456
        private const string SampleHash123456 =
            "PBKDF2$100000$9KD3L8NuNbsfmVTKYt7k4w==$YoK/v3dCfvuOZAAsRgpuV0zILEOwjFjSU4zJD9Vt1/s=";

        // =================================================
        // DỮ LIỆU TÀI KHOẢN MẪU
        // =================================================

        private static readonly List<UserProfileRecord> _mock = new()
        {
            new UserProfileRecord(
                1,
                "Nguyễn Thị An",
                "Quản lý",
                "Email123@gmail.com",
                "0987654321",
                @"Logo\Profile.png",
                SampleHash123456
            ),

            new UserProfileRecord(
                2,
                "Trần Văn Bình",
                "Nhân viên",
                "binh@gmail.com",
                "",
                @"Logo\Profile.png",
                SampleHash123456
            )
        };

        // =================================================
        // LẤY HỒ SƠ THEO ID
        // =================================================

        public UserProfileRecord? GetProfileById(int userId)
        {
            lock (_lock)
            {
                return _mock.FirstOrDefault(
                    x => x.UserId == userId
                );
            }
        }

        // =================================================
        // KIỂM TRA EMAIL ĐÃ TỒN TẠI
        // =================================================

        public bool EmailExists(
            string email,
            int exceptUserId)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            string normalizedEmail = email.Trim();

            lock (_lock)
            {
                return _mock.Any(x =>
                    x.UserId != exceptUserId &&
                    string.Equals(
                        x.Email,
                        normalizedEmail,
                        StringComparison.OrdinalIgnoreCase
                    )
                );
            }
        }

        // =================================================
        // CẬP NHẬT THÔNG TIN CÁ NHÂN
        // =================================================

        public bool UpdateBasicInfo(
            int userId,
            string fullName,
            string email,
            string? phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(email))
                return false;

            return Replace(
                userId,
                x => x with
                {
                    FullName = fullName.Trim(),
                    Email = email.Trim(),
                    PhoneNumber = phoneNumber?.Trim() ?? ""
                }
            );
        }

        // =================================================
        // CẬP NHẬT ẢNH ĐẠI DIỆN
        // =================================================

        public bool UpdateAvatarPath(
            int userId,
            string avatarRelativePath)
        {
            if (string.IsNullOrWhiteSpace(avatarRelativePath))
                return false;

            return Replace(
                userId,
                x => x with
                {
                    AvatarRelativePath = avatarRelativePath
                }
            );
        }

        // =================================================
        // CẬP NHẬT MẬT KHẨU ĐÃ BĂM
        // =================================================

        public bool UpdatePasswordHash(
            int userId,
            string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(passwordHash))
                return false;

            return Replace(
                userId,
                x => x with
                {
                    PasswordHash = passwordHash
                }
            );
        }

        // =================================================
        // HÀM CẬP NHẬT DỮ LIỆU DÙNG CHUNG
        // =================================================

        private static bool Replace(
            int userId,
            Func<UserProfileRecord, UserProfileRecord> change)
        {
            if (change == null)
                return false;

            lock (_lock)
            {
                int index = _mock.FindIndex(
                    x => x.UserId == userId
                );

                if (index < 0)
                    return false;

                _mock[index] = change(_mock[index]);

                return true;
            }
        }
    }
}
