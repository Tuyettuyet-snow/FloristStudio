// ĐƯỜNG DẪN: DAL/ProfileDAL.cs     (1 file DAL duy nhất cho màn Hồ sơ; thay DAL/ProfileDAL.cs cũ)
// VAI TRÒ   : đọc / ghi bảng TaiKhoan cho màn Hồ sơ & Cài đặt. Chỉ có SQL, KHÔNG có luật nghiệp vụ (luật nằm ở BLL/ProfileService.cs).
// HIỆN TẠI  : chưa có database nên dữ liệu lưu TẠM TRONG BỘ NHỚ (danh sách _mock ở cuối lớp), tắt chương trình là mất.
//
// ====================== KHI CÓ DATABASE, LÀM ĐÚNG 5 BƯỚC ======================
//   1. Cài NuGet:  Microsoft.Data.SqlClient   (Tools > NuGet Package Manager). Thêm ở đầu file:  using Microsoft.Data.SqlClient;
//   2. Chạy script tạo CSDL (01_TaoCSDL.sql) trong SSMS. Bảng TaiKhoan cần các cột:
//        MaTK (khóa chính), Email (duy nhất), MatKhau, HoTen, SoDienThoai (cho phép NULL), VaiTro, AnhDaiDien (cho phép NULL)
//   3. Sửa ConnectionString ở lớp Db bên dưới cho đúng máy (nhìn ô "Server name" lúc mở SSMS):
//        Server=.\SQLEXPRESS            -> SQL Express
//        Server=(localdb)\MSSQLLocalDB  -> LocalDB đi kèm Visual Studio
//        Server=localhost               -> bản đầy đủ
//      Mỗi thành viên tự sửa dòng Server= trên máy mình. Nếu nhóm đã có lớp kết nối dùng chung (ví dụ DbHelper) thì XOÁ lớp Db ở đây
//      và dùng lớp của nhóm.
//   4. Trong mỗi hàm bên dưới: XOÁ dòng dùng _mock và BỎ DẤU // ở khối [DB] ngay phía trên nó.
//   5. XOÁ danh sách _mock và hàm Replace. BLL và GUI KHÔNG phải sửa gì.
//
// LƯU Ý     : - Luôn truyền giá trị bằng tham số (@maTK, @hoTen...), không nối chuỗi SQL, để tránh SQL injection.
//             - Cột cho phép NULL: khi ghi dùng (object?)x ?? DBNull.Value; khi đọc kiểm tra IsDBNull.
//             - Cột Email nên có ràng buộc UNIQUE. Hàm EmailExists chỉ để báo lỗi thân thiện trước khi ghi.
//             - Mật khẩu luôn là chuỗi ĐÃ BĂM (xem PasswordHasher ở BLL). DAL không bao giờ nhận mật khẩu gốc.
using System;
using System.Collections.Generic;
using System.Linq;

namespace QuanLiCuaHangHoa.DAL
{
    /// <summary>Một dòng của bảng TaiKhoan (đủ cho màn Hồ sơ). Role là giá trị cột VaiTro ("Quản lý" hoặc "Nhân viên").</summary>
    public sealed record UserProfileRecord(
        int UserId,
        string FullName,
        string Role,
        string Email,
        string PhoneNumber,              // chưa có số thì là chuỗi rỗng
        string AvatarRelativePath,       // tính từ Resources\Images, chưa có thì là chuỗi rỗng
        string PasswordHash);

    /// <summary>[DB] Chuỗi kết nối. Chưa cần dùng khi còn chạy bằng dữ liệu mẫu.</summary>
    internal static class Db
    {
        public const string ConnectionString =
            @"Server=.\SQLEXPRESS;Database=FloristStudio;Trusted_Connection=True;TrustServerCertificate=True;";
    }

    public sealed class ProfileDAL
    {
        /// <summary>Lấy hồ sơ theo mã tài khoản, null nếu không có.</summary>
        public UserProfileRecord? GetProfileById(int userId)
        {
            // [DB] BỎ DẤU // khối dưới, xoá dòng return _mock:
            // using var conn = new SqlConnection(Db.ConnectionString);
            // using var cmd = new SqlCommand(
            //     "SELECT MaTK, HoTen, VaiTro, Email, SoDienThoai, AnhDaiDien, MatKhau FROM TaiKhoan WHERE MaTK = @userId", conn);
            // cmd.Parameters.AddWithValue("@userId", userId);
            // conn.Open();
            // using var rd = cmd.ExecuteReader();
            // if (!rd.Read()) return null;
            // return new UserProfileRecord(rd.GetInt32(0), rd.GetString(1), rd.GetString(2), rd.GetString(3),
            //                              rd.IsDBNull(4) ? "" : rd.GetString(4), rd.IsDBNull(5) ? "" : rd.GetString(5), rd.GetString(6));
            return _mock.FirstOrDefault(r => r.UserId == userId);
        }

        /// <summary>true nếu đã có tài khoản KHÁC (khác exceptUserId) dùng email này.</summary>
        public bool EmailExists(string email, int exceptUserId)
        {
            // [DB] return Scalar("SELECT COUNT(1) FROM TaiKhoan WHERE Email = @email AND MaTK <> @userId",
            //                    ("@email", email), ("@userId", exceptUserId)) > 0;
            return _mock.Any(r => r.UserId != exceptUserId && string.Equals(r.Email, email, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>Sửa họ tên, email, số điện thoại (phoneNumber null = xóa số).</summary>
        public bool UpdateBasicInfo(int userId, string fullName, string email, string? phoneNumber)
        {
            // [DB] return Execute("UPDATE TaiKhoan SET HoTen = @hoTen, Email = @email, SoDienThoai = @phone WHERE MaTK = @userId",
            //                     ("@userId", userId), ("@hoTen", fullName), ("@email", email), ("@phone", phoneNumber));
            return Replace(userId, r => r with { FullName = fullName, Email = email, PhoneNumber = phoneNumber ?? "" });
        }

        /// <summary>Lưu đường dẫn ảnh đại diện (tương đối, ví dụ Avatars\avatar_1_20261215120000000.png).</summary>
        public bool UpdateAvatarPath(int userId, string avatarRelativePath)
        {
            // [DB] return Execute("UPDATE TaiKhoan SET AnhDaiDien = @avatar WHERE MaTK = @userId",
            //                     ("@userId", userId), ("@avatar", avatarRelativePath));
            return Replace(userId, r => r with { AvatarRelativePath = avatarRelativePath });
        }

        /// <summary>Lưu mật khẩu mới (ĐÃ BĂM).</summary>
        public bool UpdatePasswordHash(int userId, string passwordHash)
        {
            // [DB] return Execute("UPDATE TaiKhoan SET MatKhau = @hash WHERE MaTK = @userId",
            //                     ("@userId", userId), ("@hash", passwordHash));
            return Replace(userId, r => r with { PasswordHash = passwordHash });
        }

        // [DB] BỎ DẤU // 2 hàm dùng chung cho các lệnh ở trên:
        // private static bool Execute(string sql, params (string Name, object? Value)[] args)
        // {
        //     using var conn = new SqlConnection(Db.ConnectionString);
        //     using var cmd = Build(conn, sql, args);
        //     conn.Open();
        //     return cmd.ExecuteNonQuery() == 1;                 // đúng 1 dòng được sửa
        // }
        // private static int Scalar(string sql, params (string Name, object? Value)[] args)
        // {
        //     using var conn = new SqlConnection(Db.ConnectionString);
        //     using var cmd = Build(conn, sql, args);
        //     conn.Open();
        //     return (int)cmd.ExecuteScalar()!;
        // }
        // private static SqlCommand Build(SqlConnection conn, string sql, (string Name, object? Value)[] args)
        // {
        //     var cmd = new SqlCommand(sql, conn);
        //     foreach (var (name, value) in args) cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        //     return cmd;
        // }

        // =================================================================================
        // [DB] XOÁ phần dưới đây khi đã nối database thật.
        // Dữ liệu mẫu: 2 tài khoản, mật khẩu thử đều là 123456 (đã băm sẵn bằng PasswordHasher nên DAL không phải gọi BLL).
        // =================================================================================
        private const string SampleHash123456 = "PBKDF2$100000$9KD3L8NuNbsfmVTKYt7k4w==$YoK/v3dCfvuOZAAsRgpuV0zILEOwjFjSU4zJD9Vt1/s=";

        private static readonly List<UserProfileRecord> _mock = new()
        {
            new(1, "Nguyễn Thị An", "Quản lý", "Email123@gmail.com", "0987654321", @"Logo\Profile.png", SampleHash123456),
            new(2, "Trần Văn Bình", "Nhân viên", "binh@gmail.com", "", @"Logo\Profile.png", SampleHash123456)
        };

        private static bool Replace(int userId, Func<UserProfileRecord, UserProfileRecord> change)
        {
            int i = _mock.FindIndex(r => r.UserId == userId);
            if (i < 0) return false;
            _mock[i] = change(_mock[i]);
            return true;
        }
    }
}
