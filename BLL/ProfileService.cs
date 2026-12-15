
#nullable enable

using QuanLiCuaHangHoa.DAL;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace QuanLiCuaHangHoa.BLL
{
    // =====================================================
    // USER SESSION - PHIÊN ĐĂNG NHẬP DEMO
    // =====================================================

    public static class UserSession
    {
        public const string DefaultAvatar = @"Logo\Profile.png";

        // Tài khoản demo mặc định trong ProfileDAL có ID = 1.
        public static int CurrentUserId { get; set; } = 1;

        public static string AvatarRelativePath { get; set; }
            = DefaultAvatar;

        public static bool IsLoggedIn => CurrentUserId > 0;

        public static void SetUser(int userId)
        {
            CurrentUserId = userId;
        }

        public static void Clear()
        {
            CurrentUserId = 0;
            AvatarRelativePath = DefaultAvatar;
        }
    }

    // =====================================================
    // PASSWORD HASHER
    // =====================================================

    public static class PasswordHasher
    {
        private const int Iterations = 100_000;
        private const int SaltSize = 16;
        private const int HashSize = 32;

        public static string Hash(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException(
                    "Mật khẩu không được để trống.",
                    nameof(password));

            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                HashSize);

            return $"PBKDF2${Iterations}$" +
                   $"{Convert.ToBase64String(salt)}$" +
                   $"{Convert.ToBase64String(hash)}";
        }

        public static bool Verify(string? password, string? stored)
        {
            if (string.IsNullOrEmpty(password) ||
                string.IsNullOrWhiteSpace(stored))
                return false;

            try
            {
                string[] parts = stored.Split('$');

                if (parts.Length != 4 ||
                    parts[0] != "PBKDF2" ||
                    !int.TryParse(parts[1], out int iterations) ||
                    iterations < 1)
                    return false;

                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] expected = Convert.FromBase64String(parts[3]);

                if (expected.Length == 0)
                    return false;

                byte[] actual = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    iterations,
                    HashAlgorithmName.SHA256,
                    expected.Length);

                return CryptographicOperations.FixedTimeEquals(
                    actual,
                    expected);
            }
            catch (Exception ex) when (
                ex is FormatException ||
                ex is ArgumentException ||
                ex is CryptographicException)
            {
                return false;
            }
        }
    }

    // =====================================================
    // PROFILE FIELD
    // =====================================================

    public enum ProfileField
    {
        None,
        FullName,
        Email,
        Phone,
        CurrentPassword,
        NewPassword,
        ConfirmPassword
    }

    // =====================================================
    // OPERATION RESULT
    // =====================================================

    public readonly record struct OperationResult(
        bool IsSuccess,
        string Message,
        ProfileField Field = ProfileField.None)
    {
        public static OperationResult Ok(string message)
            => new(true, message);

        public static OperationResult Fail(
            string message,
            ProfileField field = ProfileField.None)
            => new(false, message, field);
    }

    // =====================================================
    // PROFILE VIEW MODEL
    // =====================================================

    public sealed record ProfileViewModel(
        int UserId,
        string FullName,
        string RoleDisplay,
        string Email,
        string PhoneNumber,
        string MaskedPhoneNumber,
        string AvatarRelativePath);

    // =====================================================
    // PROFILE SERVICE
    // Không truy cập SQL.
    // Chỉ sử dụng ProfileDAL dữ liệu mẫu.
    // =====================================================

    public sealed class ProfileService
    {
        // ---------------- CẤU HÌNH ----------------

        private const int MaxNameLength = 100;
        private const int MaxEmailLength = 100;

        private const int MinPasswordLength = 6;
        private const int MaxPasswordLength = 64;

        private const long MaxAvatarBytes = 5 * 1024 * 1024;

        private const int MaxAvatarPixels = 6000;
        private const int AvatarSize = 512;

        private const string AvatarFolder = "Avatars";

        private const bool MaskPhoneOnCard = false;

        private static readonly Regex EmailPattern =
            new(
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                RegexOptions.Compiled);

        private static readonly Regex PhonePattern =
            new(
                @"^0\d{9}$",
                RegexOptions.Compiled);

        private static readonly Regex PhoneSeparators =
            new(
                @"[\s.\-]",
                RegexOptions.Compiled);

        // DAL chỉ sử dụng dữ liệu mẫu trong bộ nhớ.
        private readonly ProfileDAL _dal = new();

        // =================================================
        // LẤY TÀI KHOẢN HIỆN TẠI
        // =================================================

        private UserProfileRecord CurrentRecord()
        {
            int userId = UserSession.CurrentUserId;

            // Chưa đăng nhập hoặc phiên bị mất:
            // sử dụng tài khoản demo ID = 1.
            if (userId <= 0)
            {
                userId = 1;
                UserSession.CurrentUserId = userId;
            }

            UserProfileRecord? record =
                _dal.GetProfileById(userId);

            if (record == null)
            {
                throw new InvalidOperationException(
                    $"Không tìm thấy tài khoản mẫu có ID = {userId}.");
            }

            return record;
        }

        // =================================================
        // XEM HỒ SƠ
        // =================================================

        public ProfileViewModel LoadCurrentProfile()
        {
            UserProfileRecord record = CurrentRecord();

            string avatar =
                string.IsNullOrWhiteSpace(record.AvatarRelativePath)
                ? UserSession.DefaultAvatar
                : record.AvatarRelativePath;

            UserSession.AvatarRelativePath = avatar;

            string phone = record.PhoneNumber ?? "";

            return new ProfileViewModel(
                record.UserId,
                record.FullName ?? "",
                RoleDisplayText(record.Role),
                record.Email ?? "",
                phone,
                MaskPhoneOnCard
                    ? MaskPhoneNumber(phone)
                    : PhoneOrPlaceholder(phone),
                avatar);
        }

        // =================================================
        // HIỂN THỊ VAI TRÒ
        // =================================================

        private static string RoleDisplayText(string? role)
        {
            return role == "Quản lý"
                ? "Quản lí cửa hàng (admin)"
                : "Nhân viên cửa hàng";
        }

        // =================================================
        // HIỂN THỊ SỐ ĐIỆN THOẠI
        // =================================================

        private static string PhoneOrPlaceholder(string? phone)
        {
            return string.IsNullOrWhiteSpace(phone)
                ? "Chưa cập nhật"
                : phone;
        }

        public static string MaskPhoneNumber(string? phone)
        {
            if (string.IsNullOrWhiteSpace(phone) ||
                phone.Length < 3)
                return "Chưa cập nhật";

            return phone[..2] +
                   new string('*', phone.Length - 2);
        }

        // =================================================
        // CẬP NHẬT THÔNG TIN CÁ NHÂN
        // =================================================

        public OperationResult SavePersonalInfo(
            string fullName,
            string email,
            string phoneNumber)
        {
            UserProfileRecord record = CurrentRecord();

            string name = (fullName ?? "").Trim();
            string mail = (email ?? "").Trim();

            string phone = PhoneSeparators.Replace(
                phoneNumber ?? "",
                "");

            if (name.Length == 0)
            {
                return OperationResult.Fail(
                    "Vui lòng nhập họ và tên.",
                    ProfileField.FullName);
            }

            if (name.Length > MaxNameLength)
            {
                return OperationResult.Fail(
                    $"Họ và tên tối đa {MaxNameLength} ký tự.",
                    ProfileField.FullName);
            }

            if (mail.Length > MaxEmailLength ||
                !EmailPattern.IsMatch(mail))
            {
                return OperationResult.Fail(
                    "Địa chỉ Email không đúng định dạng.",
                    ProfileField.Email);
            }

            if (phone.Length > 0 &&
                !PhonePattern.IsMatch(phone))
            {
                return OperationResult.Fail(
                    "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0.",
                    ProfileField.Phone);
            }

            if (_dal.EmailExists(mail, record.UserId))
            {
                return OperationResult.Fail(
                    "Email này đã được dùng bởi tài khoản khác.",
                    ProfileField.Email);
            }

            bool saved = _dal.UpdateBasicInfo(
                record.UserId,
                name,
                mail,
                phone.Length == 0 ? null : phone);

            if (!saved)
            {
                return OperationResult.Fail(
                    "Không thể cập nhật thông tin hồ sơ.");
            }

            return OperationResult.Ok(
                "Cập nhật thông tin cá nhân thành công!");
        }

        // =================================================
        // ĐỔI MẬT KHẨU
        // =================================================

        public OperationResult ChangePassword(
            string currentPassword,
            string newPassword,
            string confirmPassword)
        {
            currentPassword ??= "";
            newPassword ??= "";
            confirmPassword ??= "";

            UserProfileRecord record = CurrentRecord();

            if (currentPassword.Length == 0)
            {
                return OperationResult.Fail(
                    "Vui lòng nhập mật khẩu hiện tại.",
                    ProfileField.CurrentPassword);
            }

            if (!PasswordHasher.Verify(
                currentPassword,
                record.PasswordHash))
            {
                return OperationResult.Fail(
                    "Mật khẩu hiện tại không chính xác.",
                    ProfileField.CurrentPassword);
            }

            if (string.IsNullOrWhiteSpace(newPassword) ||
                newPassword.Length < MinPasswordLength)
            {
                return OperationResult.Fail(
                    $"Mật khẩu mới phải có ít nhất {MinPasswordLength} ký tự.",
                    ProfileField.NewPassword);
            }

            if (newPassword.Length > MaxPasswordLength)
            {
                return OperationResult.Fail(
                    $"Mật khẩu mới tối đa {MaxPasswordLength} ký tự.",
                    ProfileField.NewPassword);
            }

            if (newPassword == currentPassword)
            {
                return OperationResult.Fail(
                    "Mật khẩu mới phải khác mật khẩu hiện tại.",
                    ProfileField.NewPassword);
            }

            if (newPassword != confirmPassword)
            {
                return OperationResult.Fail(
                    "Xác nhận mật khẩu mới không khớp.",
                    ProfileField.ConfirmPassword);
            }

            bool saved = _dal.UpdatePasswordHash(
                record.UserId,
                PasswordHasher.Hash(newPassword));

            return saved
                ? OperationResult.Ok("Đổi mật khẩu thành công!")
                : OperationResult.Fail(
                    "Đổi mật khẩu thất bại, vui lòng thử lại.");
        }

        // =================================================
        // ĐỔI ẢNH ĐẠI DIỆN
        // =================================================

        public OperationResult UpdateAvatarFromLocalFile(
            string sourceFilePath)
        {
            if (string.IsNullOrWhiteSpace(sourceFilePath) ||
                !File.Exists(sourceFilePath))
            {
                return OperationResult.Fail(
                    "Không tìm thấy tệp ảnh đã chọn.");
            }

            string extension =
                Path.GetExtension(sourceFilePath).ToLowerInvariant();

            if (extension is not (".png" or ".jpg" or ".jpeg"))
            {
                return OperationResult.Fail(
                    "Chỉ nhận ảnh .png, .jpg hoặc .jpeg.");
            }

            UserProfileRecord record = CurrentRecord();

            string folder = Path.Combine(
                AppContext.BaseDirectory,
                "Resources",
                "Images",
                AvatarFolder);

            string fileName =
                $"avatar_{record.UserId}_{DateTime.Now:yyyyMMddHHmmssfff}.png";

            string destination =
                Path.Combine(folder, fileName);

            try
            {
                FileInfo info = new(sourceFilePath);

                if (info.Length > MaxAvatarBytes)
                {
                    return OperationResult.Fail(
                        "Ảnh tối đa 5 MB.");
                }

                Directory.CreateDirectory(folder);

                string? error = SaveSquarePng(
                    sourceFilePath,
                    destination);

                if (error != null)
                    return OperationResult.Fail(error);
            }
            catch (Exception ex) when (
                ex is IOException ||
                ex is UnauthorizedAccessException ||
                ex is ArgumentException)
            {
                return OperationResult.Fail(
                    $"Không lưu được ảnh: {ex.Message}");
            }

            string relativePath =
                Path.Combine(AvatarFolder, fileName);

            bool saved = false;

            try
            {
                // Cập nhật đường dẫn trong dữ liệu mẫu.
                saved = _dal.UpdateAvatarPath(
                    record.UserId,
                    relativePath);
            }
            finally
            {
                if (!saved)
                    TryDelete(destination);
            }

            if (!saved)
            {
                return OperationResult.Fail(
                    "Không thể cập nhật đường dẫn ảnh đại diện.");
            }

            UserSession.AvatarRelativePath = relativePath;

            DeleteOldAvatar(record.AvatarRelativePath);

            return OperationResult.Ok(
                "Đã cập nhật ảnh đại diện mới!");
        }

        // =================================================
        // CẮT ẢNH VUÔNG VÀ LƯU PNG
        // =================================================

        private static string? SaveSquarePng(
            string source,
            string destination)
        {
            try
            {
                using Image image = Image.FromFile(source);

                if (image.Width > MaxAvatarPixels ||
                    image.Height > MaxAvatarPixels)
                {
                    return
                        $"Ảnh quá lớn (tối đa {MaxAvatarPixels} x {MaxAvatarPixels} điểm ảnh).";
                }

                int side = Math.Min(
                    image.Width,
                    image.Height);

                int size = Math.Min(
                    AvatarSize,
                    side);

                Rectangle area = new(
                    (image.Width - side) / 2,
                    (image.Height - side) / 2,
                    side,
                    side);

                using Bitmap bitmap = new(size, size);

                using (Graphics graphics =
                    Graphics.FromImage(bitmap))
                {
                    graphics.InterpolationMode =
                        InterpolationMode.HighQualityBicubic;

                    graphics.PixelOffsetMode =
                        PixelOffsetMode.HighQuality;

                    graphics.SmoothingMode =
                        SmoothingMode.HighQuality;

                    graphics.DrawImage(
                        image,
                        new Rectangle(0, 0, size, size),
                        area,
                        GraphicsUnit.Pixel);
                }

                bitmap.Save(destination, ImageFormat.Png);

                return null;
            }
            catch (Exception ex) when (
                ex is ArgumentException ||
                ex is ExternalException ||
                ex is OutOfMemoryException)
            {
                TryDelete(destination);

                return "File này không phải ảnh hợp lệ.";
            }
        }

        // =================================================
        // XÓA ẢNH ĐẠI DIỆN CŨ
        // =================================================

        private static void DeleteOldAvatar(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                return;

            try
            {
                string root = Path.Combine(
                    AppContext.BaseDirectory,
                    "Resources",
                    "Images");

                string folder = Path.GetFullPath(
                    Path.Combine(root, AvatarFolder))
                    + Path.DirectorySeparatorChar;

                string full = Path.GetFullPath(
                    Path.Combine(root, relativePath));

                if (full.StartsWith(
                    folder,
                    StringComparison.OrdinalIgnoreCase))
                {
                    TryDelete(full);
                }
            }
            catch
            {
                // Không để lỗi xóa ảnh ảnh hưởng ứng dụng.
            }
        }

       
        private static void TryDelete(string path)
        {
            try
            {
                if (File.Exists(path))
                    File.Delete(path);
            }
            catch
            {
                // Bỏ qua nếu không xóa được file.
            }
        }
    }
}
