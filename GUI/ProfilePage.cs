
#nullable enable

using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

using FloristStudio.SharedUI.Design;
using QuanLiCuaHangHoa.BLL;

namespace QuanLiCuaHangHoa.GUI
{
    public partial class ProfilePage : BasePage
    {
        // =================================================
        // SERVICES
        // =================================================

        private readonly ProfileService _profileService = new();

        private string? _shownAvatarPath;

        private bool _eventsWired;
        private bool _isLoading;

        // =================================================
        // CONSTRUCTOR
        // =================================================

        public ProfilePage()
        {
            InitializeComponent();

            WireEvents();
        }

        // =================================================
        // ĐĂNG KÝ SỰ KIỆN
        // =================================================

        private void WireEvents()
        {
            if (_eventsWired)
                return;

            _eventsWired = true;

            // Nút chức năng
            if (_btnChangeAvatar != null)
                _btnChangeAvatar.Click +=
                    (_, _) => OnChangeAvatarClick();

            if (_btnSaveInfo != null)
                _btnSaveInfo.Click +=
                    (_, _) => OnSavePersonalInfoClick();

            if (_btnSavePassword != null)
                _btnSavePassword.Click +=
                    (_, _) => OnSavePasswordClick();

            // Thông tin cá nhân
            if (_txtFullName != null)
                _txtFullName.EnterPressed +=
                    (_, _) => OnSavePersonalInfoClick();

            if (_txtEmail != null)
                _txtEmail.EnterPressed +=
                    (_, _) => OnSavePersonalInfoClick();

            if (_txtPhone != null)
                _txtPhone.EnterPressed +=
                    (_, _) => OnSavePersonalInfoClick();

            // Mật khẩu
            if (_txtCurrentPassword != null)
                _txtCurrentPassword.EnterPressed +=
                    (_, _) => _txtNewPassword?.FocusAndSelect();

            if (_txtNewPassword != null)
                _txtNewPassword.EnterPressed +=
                    (_, _) => _txtConfirmPassword?.FocusAndSelect();

            if (_txtConfirmPassword != null)
                _txtConfirmPassword.EnterPressed +=
                    (_, _) => OnSavePasswordClick();
        }

        // =================================================
        // KHI TRANG ĐƯỢC GẮN VÀO FORM
        // =================================================

        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);

            if (Parent == null)
                return;

            if (LicenseManager.UsageMode ==
                LicenseUsageMode.Designtime)
                return;

            if (_isLoading)
                return;

            ClearPasswordInputs();

            LoadProfileData();
        }

        // =================================================
        // TẢI DỮ LIỆU HỒ SƠ
        // =================================================

        public void LoadProfileData()
        {
            if (IsDisposed || Disposing)
                return;

            if (_isLoading)
                return;

            _isLoading = true;

            try
            {
                ProfileViewModel vm =
                    _profileService.LoadCurrentProfile();

                BindProfileToControls(vm);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    FindForm(),
                    "Không tải được thông tin hồ sơ.\n\n" +
                    ex.Message,
                    "Lỗi tải hồ sơ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            finally
            {
                _isLoading = false;
            }
        }

        // =================================================
        // HIỂN THỊ DỮ LIỆU LÊN GIAO DIỆN
        // =================================================

        private void BindProfileToControls(ProfileViewModel vm)
        {
            if (vm == null)
                return;

            // Thông tin hiển thị
            if (_lblDisplayName != null)
                _lblDisplayName.Text = vm.FullName;

            if (_lblDisplayRole != null)
                _lblDisplayRole.Text = vm.RoleDisplay;

            if (_lblEmailValue != null)
                _lblEmailValue.Text = vm.Email;

            if (_lblPhoneValue != null)
                _lblPhoneValue.Text = vm.MaskedPhoneNumber;

            // Các ô nhập liệu
            if (_txtFullName != null)
                _txtFullName.Text = vm.FullName;

            if (_txtEmail != null)
                _txtEmail.Text = vm.Email;

            if (_txtPhone != null)
                _txtPhone.Text = vm.PhoneNumber;

            if (_txtRole != null)
                _txtRole.Text = vm.RoleDisplay;

            // Ảnh đại diện
            if (vm.AvatarRelativePath != _shownAvatarPath)
            {
                _shownAvatarPath = vm.AvatarRelativePath;

                if (_picAvatar != null)
                {
                    Image? newImage =
                        LoadAvatarImage(vm.AvatarRelativePath);

                    Image? oldImage = _picAvatar.Image;

                    _picAvatar.Image = newImage;

                    // Giải phóng ảnh cũ nếu ảnh do trang này tạo.
                    if (oldImage != null &&
                        !ReferenceEquals(oldImage, newImage))
                    {
                        oldImage.Dispose();
                    }
                }
            }
        }

        // =================================================
        // TẢI ẢNH ĐẠI DIỆN
        // =================================================

        private static Image? LoadAvatarImage(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                return null;

            try
            {
                Image? image =
                    AppTheme.LoadImageFromFile(relativePath);

                return image;
            }
            catch
            {
                return null;
            }
        }

        // =================================================
        // XÓA CÁC Ô MẬT KHẨU
        // =================================================

        private void ClearPasswordInputs()
        {
            if (_txtCurrentPassword != null)
                _txtCurrentPassword.Text = "";

            if (_txtNewPassword != null)
                _txtNewPassword.Text = "";

            if (_txtConfirmPassword != null)
                _txtConfirmPassword.Text = "";
        }

        // =================================================
        // ĐỔI ẢNH ĐẠI DIỆN
        // =================================================

        private void OnChangeAvatarClick()
        {
            using OpenFileDialog dialog = new()
            {
                Title = "Chọn ảnh đại diện mới",

                Filter =
                    "Tệp hình ảnh (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg",

                CheckFileExists = true,

                Multiselect = false
            };

            if (dialog.ShowDialog(FindForm()) !=
                DialogResult.OK)
                return;

            Run(
                () => _profileService.UpdateAvatarFromLocalFile(
                    dialog.FileName),

                "Đổi ảnh đại diện",

                LoadProfileData
            );
        }

        // =================================================
        // LƯU THÔNG TIN CÁ NHÂN
        // =================================================

        private void OnSavePersonalInfoClick()
        {
            if (_txtFullName == null ||
                _txtEmail == null ||
                _txtPhone == null)
            {
                ShowControlError();
                return;
            }

            Run(
                () => _profileService.SavePersonalInfo(
                    _txtFullName.Text,
                    _txtEmail.Text,
                    _txtPhone.Text
                ),

                "Kiểm tra thông tin",

                LoadProfileData
            );
        }

        // =================================================
        // ĐỔI MẬT KHẨU
        // =================================================

        private void OnSavePasswordClick()
        {
            if (_txtCurrentPassword == null ||
                _txtNewPassword == null ||
                _txtConfirmPassword == null)
            {
                ShowControlError();
                return;
            }

            Run(
                () => _profileService.ChangePassword(
                    _txtCurrentPassword.Text,
                    _txtNewPassword.Text,
                    _txtConfirmPassword.Text
                ),

                "Kiểm tra mật khẩu",

                ClearPasswordInputs
            );
        }

        // =================================================
        // XỬ LÝ KẾT QUẢ
        // =================================================

        private void Run(
            Func<OperationResult> action,
            string failTitle,
            Action onSuccess)
        {
            if (action == null || onSuccess == null)
                return;

            OperationResult result;

            try
            {
                result = action();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    FindForm(),
                    "Có lỗi xảy ra.\n\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (result.IsSuccess)
            {
                try
                {
                    onSuccess();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        FindForm(),
                        "Đã lưu dữ liệu nhưng không thể làm mới giao diện.\n\n" +
                        ex.Message,
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                MessageBox.Show(
                    FindForm(),
                    result.Message,
                    "Thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            MessageBox.Show(
                FindForm(),
                result.Message,
                failTitle,
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );

            FieldOf(result.Field)?.FocusAndSelect();
        }

        // =================================================
        // XÁC ĐỊNH Ô CẦN HIỂN THỊ LỖI
        // =================================================

        private RoundedTextBox? FieldOf(ProfileField field)
        {
            return field switch
            {
                ProfileField.FullName => _txtFullName,
                ProfileField.Email => _txtEmail,
                ProfileField.Phone => _txtPhone,

                ProfileField.CurrentPassword =>
                    _txtCurrentPassword,

                ProfileField.NewPassword =>
                    _txtNewPassword,

                ProfileField.ConfirmPassword =>
                    _txtConfirmPassword,

                _ => null
            };
        }

        // =================================================
        // THÔNG BÁO CONTROL THIẾU
        // =================================================

        private void ShowControlError()
        {
            MessageBox.Show(
                FindForm(),
                "Một số thành phần giao diện Hồ sơ chưa được khởi tạo.\n" +
                "Vui lòng kiểm tra ProfilePage.Designer.cs.",
                "Lỗi giao diện",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }

        // =================================================
        // GIẢI PHÓNG TÀI NGUYÊN
        // =================================================

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_picAvatar != null)
                {
                    Image? image = _picAvatar.Image;

                    _picAvatar.Image = null;

                    image?.Dispose();
                }
            }

            base.Dispose(disposing);
        }
    }
}
