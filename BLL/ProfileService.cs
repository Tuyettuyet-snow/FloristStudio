#nullable enable
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using QuanLiCuaHangHoa.DAL;

namespace QuanLiCuaHangHoa.BLL
{
    public static class UserSession
    {
        public const string DefaultAvatar = @"Logo\Profile.png";

        
        public static int CurrentUserId { get; set; } = 1;

        ///  ProfileService cập nhật mỗi khi tải hoặc đổi ảnh
        public static string AvatarRelativePath { get; set; } = DefaultAvatar;

        /// Gọi khi Đăng xuất.
        public static void Clear()
        {
            CurrentUserId = 0;
            AvatarRelativePath = DefaultAvatar;
        }
    }

   
    public static class PasswordHasher
    {
        private const int Iterations = 100_000, SaltSize = 16, HashSize = 32;

        public static string Hash(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
            return $"PBKDF2${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        /// <summary>true nếu mật khẩu khớp chuỗi đã băm. Chuỗi lưu sai định dạng thì coi là không khớp.</summary>
        public static bool Verify(string password, string stored)
        {
            string[] parts = stored.Split('$');
            if (parts.Length != 4 || parts[0] != "PBKDF2" || !int.TryParse(parts[1], out int iterations) || iterations < 1) return false;
            try
            {
                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] expected = Convert.FromBase64String(parts[3]);
                byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
                return CryptographicOperations.FixedTimeEquals(actual, expected);      // so sánh không lộ thời gian
            }
            catch (FormatException) { return false; }
        }
    }

    public enum ProfileField { None, FullName, Email, Phone, CurrentPassword, NewPassword, ConfirmPassword }

  
    public readonly record struct OperationResult(bool IsSuccess, string Message, ProfileField Field = ProfileField.None)
    {
        public static OperationResult Ok(string message) => new(true, message);
        public static OperationResult Fail(string message, ProfileField field = ProfileField.None) => new(false, message, field);
    }

    /// <summary>Thông tin hồ sơ đã chuẩn bị sẵn để hiển thị.</summary>
    public sealed record ProfileViewModel(
        int UserId,
        string FullName,
        string RoleDisplay,
        string Email,
        string PhoneNumber,
        string MaskedPhoneNumber,
        string AvatarRelativePath);

    
    public sealed class ProfileService
    {
        // ===== CẤU HÌNH =====
        private const int MaxNameLength = 100, MaxEmailLength = 100;
        private const int MinPasswordLength = 6, MaxPasswordLength = 64;
        private const long MaxAvatarBytes = 5 * 1024 * 1024;       // file ảnh chọn tối đa 5 MB
        private const int MaxAvatarPixels = 6000;                  // cạnh dài tối đa của ảnh chọn (tránh ảnh khổng lồ làm tràn bộ nhớ)
        private const int AvatarSize = 512;                        // ảnh lưu lại được cắt vuông và thu về tối đa 512 px
        private const string AvatarFolder = "Avatars";             // Resources\Images\Avatars
        private const bool MaskPhoneOnCard = false;                // true = thẻ bên trái che số điện thoại (09********), false = hiện đủ số

        private static readonly Regex EmailPattern = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
        private static readonly Regex PhonePattern = new(@"^0\d{9}$", RegexOptions.Compiled);
        private static readonly Regex PhoneSeparators = new(@"[\s.\-]", RegexOptions.Compiled);

        private readonly ProfileDAL _dal = new();

        // ----- Xem hồ sơ -----

        public ProfileViewModel LoadCurrentProfile()
        {
            UserProfileRecord r = CurrentRecord();
            string avatar = string.IsNullOrWhiteSpace(r.AvatarRelativePath) ? UserSession.DefaultAvatar : r.AvatarRelativePath;
            UserSession.AvatarRelativePath = avatar;                       // Trang chủ đọc ảnh từ đây
            return new ProfileViewModel(r.UserId, r.FullName, RoleDisplayText(r.Role), r.Email, r.PhoneNumber, MaskPhoneOnCard ? MaskPhoneNumber(r.PhoneNumber) : PhoneOrPlaceholder(r.PhoneNumber), avatar);
        }

        private static string RoleDisplayText(string role) => role == "Quản lý" ? "Quản lí cửa hàng (admin)" : "Nhân viên cửa hàng";

        private static string PhoneOrPlaceholder(string? phone) => string.IsNullOrEmpty(phone) ? "Chưa cập nhật" : phone;

        /// <summary>09******** : giữ 2 số đầu, che phần còn lại. Chưa có số thì báo chưa cập nhật.</summary>
        public static string MaskPhoneNumber(string? phone) =>
            string.IsNullOrEmpty(phone) || phone.Length < 3 ? "Chưa cập nhật" : phone[..2] + new string('*', phone.Length - 2);

        // ----- Lưu thông tin cá nhân -----

        //Số điện thoại có thể để trống (tài khoản đăng ký chỉ có email và mật khẩu
        public OperationResult SavePersonalInfo(string fullName, string email, string phoneNumber)
        {
            string name = (fullName ?? "").Trim();
            string mail = (email ?? "").Trim();
            string phone = PhoneSeparators.Replace(phoneNumber ?? "", "");           // bỏ khoảng trắng, dấu chấm, gạch ngang

            if (name.Length == 0) return OperationResult.Fail("Vui lòng nhập họ và tên.", ProfileField.FullName);
            if (name.Length > MaxNameLength) return OperationResult.Fail($"Họ và tên tối đa {MaxNameLength} ký tự.", ProfileField.FullName);
            if (mail.Length > MaxEmailLength || !EmailPattern.IsMatch(mail)) return OperationResult.Fail("Địa chỉ Email không đúng định dạng.", ProfileField.Email);
            if (phone.Length > 0 && !PhonePattern.IsMatch(phone))
                return OperationResult.Fail("Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0.", ProfileField.Phone);

            int userId = UserSession.CurrentUserId;
            if (_dal.EmailExists(mail, userId)) return OperationResult.Fail("Email này đã được dùng bởi tài khoản khác.", ProfileField.Email);

            return _dal.UpdateBasicInfo(userId, name, mail, phone.Length == 0 ? null : phone)
                ? OperationResult.Ok("Cập nhật thông tin cá nhân thành công!")
                : OperationResult.Fail("Không thể lưu thông tin xuống cơ sở dữ liệu.");
        }

        // ----- Đổi mật khẩu -----

        public OperationResult ChangePassword(string currentPassword, string newPassword, string confirmPassword)
        {
            currentPassword ??= ""; newPassword ??= ""; confirmPassword ??= "";
            UserProfileRecord r = CurrentRecord();

            if (currentPassword.Length == 0) return OperationResult.Fail("Vui lòng nhập mật khẩu hiện tại.", ProfileField.CurrentPassword);
            if (!PasswordHasher.Verify(currentPassword, r.PasswordHash)) return OperationResult.Fail("Mật khẩu hiện tại không chính xác.", ProfileField.CurrentPassword);
            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < MinPasswordLength)
                return OperationResult.Fail($"Mật khẩu mới phải có ít nhất {MinPasswordLength} ký tự.", ProfileField.NewPassword);
            if (newPassword.Length > MaxPasswordLength) return OperationResult.Fail($"Mật khẩu mới tối đa {MaxPasswordLength} ký tự.", ProfileField.NewPassword);
            if (newPassword == currentPassword) return OperationResult.Fail("Mật khẩu mới phải khác mật khẩu hiện tại.", ProfileField.NewPassword);
            if (newPassword != confirmPassword) return OperationResult.Fail("Xác nhận mật khẩu mới không khớp.", ProfileField.ConfirmPassword);

            return _dal.UpdatePasswordHash(r.UserId, PasswordHasher.Hash(newPassword))
                ? OperationResult.Ok("Đổi mật khẩu thành công!")
                : OperationResult.Fail("Đổi mật khẩu thất bại, vui lòng thử lại.");
        }

        // ----- Đổi ảnh đại diện -----

       
        public OperationResult UpdateAvatarFromLocalFile(string sourceFilePath)
        {
            if (string.IsNullOrWhiteSpace(sourceFilePath) || !File.Exists(sourceFilePath))
                return OperationResult.Fail("Không tìm thấy tệp ảnh đã chọn.");
            if (Path.GetExtension(sourceFilePath).ToLowerInvariant() is not (".png" or ".jpg" or ".jpeg"))
                return OperationResult.Fail("Chỉ nhận ảnh .png, .jpg hoặc .jpeg.");

            UserProfileRecord r = CurrentRecord();
            string folder = Path.Combine(AppContext.BaseDirectory, "Resources", "Images", AvatarFolder);
            string fileName = $"avatar_{r.UserId}_{DateTime.Now:yyyyMMddHHmmssfff}.png";
            string destination = Path.Combine(folder, fileName);

            try
            {
                if (new FileInfo(sourceFilePath).Length > MaxAvatarBytes) return OperationResult.Fail("Ảnh tối đa 5 MB.");
                Directory.CreateDirectory(folder);
                string? error = SaveSquarePng(sourceFilePath, destination);
                if (error != null) return OperationResult.Fail(error);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                return OperationResult.Fail($"Không lưu được ảnh: {ex.Message}");
            }

            string relativePath = Path.Combine(AvatarFolder, fileName);
            bool saved = false;
            try { saved = _dal.UpdateAvatarPath(r.UserId, relativePath); }
            finally { if (!saved) TryDelete(destination); }                       // ghi database không được thì không để lại file thừa
            if (!saved) return OperationResult.Fail("Không thể cập nhật đường dẫn ảnh đại diện.");

            UserSession.AvatarRelativePath = relativePath;
            DeleteOldAvatar(r.AvatarRelativePath);
            return OperationResult.Ok("Đã cập nhật ảnh đại diện mới!");
        }

        
        private static string? SaveSquarePng(string source, string destination)
        {
            try
            {
                using Image image = Image.FromFile(source);                       // file đổi đuôi nhưng không phải ảnh sẽ lỗi ở đây
                if (image.Width > MaxAvatarPixels || image.Height > MaxAvatarPixels)
                    return $"Ảnh quá lớn (tối đa {MaxAvatarPixels} x {MaxAvatarPixels} điểm ảnh).";

                int side = Math.Min(image.Width, image.Height);
                int size = Math.Min(AvatarSize, side);
                var area = new Rectangle((image.Width - side) / 2, (image.Height - side) / 2, side, side);

                using var bitmap = new Bitmap(size, size);
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.DrawImage(image, new Rectangle(0, 0, size, size), area, GraphicsUnit.Pixel);
                }
                bitmap.Save(destination, ImageFormat.Png);
                return null;
            }
            catch (Exception ex) when (ex is not (IOException or UnauthorizedAccessException))
            {
                TryDelete(destination);
                return "File này không phải ảnh hợp lệ.";
            }
        }

        private static void DeleteOldAvatar(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath)) return;
            try
            {
                string root = Path.Combine(AppContext.BaseDirectory, "Resources", "Images");
                string folder = Path.GetFullPath(Path.Combine(root, AvatarFolder)) + Path.DirectorySeparatorChar;
                string full = Path.GetFullPath(Path.Combine(root, relativePath));
                if (full.StartsWith(folder, StringComparison.OrdinalIgnoreCase)) TryDelete(full);
            }
            catch (Exception) { /* đường dẫn lạ thì bỏ qua, không ảnh hưởng người dùng */ }
        }

        private static void TryDelete(string path)
        {
            try { if (File.Exists(path)) File.Delete(path); }
            catch (Exception) { /* xóa không được thì thôi */ }
        }

        // ----- Dùng chung -----

        private UserProfileRecord CurrentRecord() =>
            _dal.GetProfileById(UserSession.CurrentUserId) ?? throw new InvalidOperationException("Không tìm thấy tài khoản đang đăng nhập.");
    }
}
