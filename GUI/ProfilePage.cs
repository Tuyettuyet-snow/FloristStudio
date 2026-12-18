
#nullable enable

using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

using FloristStudio.SharedUI.Design;
using QuanLiCuaHangHoa.BLL;

namespace QuanLiCuaHangHoa.GUI
{
    public partial class ProfilePage : BasePage
    {
        // =================================================
        // 1. SERVICES VÀ TRẠNG THÁI
        // =================================================

        private readonly ProfileService _profileService = new();

        private string? _shownAvatarPath;

        private bool _eventsWired;
        private bool _isLoading;
        private bool _uiReady;
        private bool _hasLoaded;

        // =================================================
        // 2. CONSTRUCTOR
        // =================================================

        public ProfilePage()
        {
            InitializeComponent();

            WireEvents();

            _uiReady = true;
        }

        // =================================================
        // 3. ĐĂNG KÝ SỰ KIỆN
        // =================================================

        private void WireEvents()
        {
            if (_eventsWired)
                return;

            _eventsWired = true;

            _btnChangeAvatar.Click +=
                (_, _) => OnChangeAvatarClick();

            _btnSaveInfo.Click +=
                (_, _) => OnSavePersonalInfoClick();

            _btnSavePassword.Click +=
                (_, _) => OnSavePasswordClick();

            _txtFullName.EnterPressed +=
                (_, _) => OnSavePersonalInfoClick();

            _txtEmail.EnterPressed +=
                (_, _) => OnSavePersonalInfoClick();

            _txtPhone.EnterPressed +=
                (_, _) => OnSavePersonalInfoClick();

            _txtCurrentPassword.EnterPressed +=
                (_, _) => _txtNewPassword.FocusAndSelect();

            _txtNewPassword.EnterPressed +=
                (_, _) => _txtConfirmPassword.FocusAndSelect();

            _txtConfirmPassword.EnterPressed +=
                (_, _) => OnSavePasswordClick();
        }

        // =================================================
        // 4. THEO DÕI TRẠNG THÁI HIỂN THỊ
        // =================================================

        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);

            TryLoadWhenReady();
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            TryLoadWhenReady();
        }

        private void TryLoadWhenReady()
        {
            if (!_uiReady)
                return;

            if (LicenseManager.UsageMode ==
                LicenseUsageMode.Designtime)
                return;

            if (IsDisposed || Disposing)
                return;

            if (Parent == null || !Visible)
                return;

            if (_hasLoaded || _isLoading)
                return;

            ClearPasswordInputs();
            LoadProfileData();
        }

        // =================================================
        // 5. TẢI DỮ LIỆU HỒ SƠ
        // =================================================

        public void LoadProfileData()
        {
            if (!_uiReady ||
                IsDisposed ||
                Disposing ||
                _isLoading)
                return;

            _isLoading = true;

            try
            {
                ProfileViewModel vm =
                    _profileService.LoadCurrentProfile();

                if (vm == null)
                    return;

                BindProfileToControls(vm);

                _hasLoaded = true;
            }
            catch (Exception ex)
            {
                _hasLoaded = false;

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
        // 6. HIỂN THỊ DỮ LIỆU LÊN GIAO DIỆN
        // =================================================

        private void BindProfileToControls(ProfileViewModel vm)
        {
            if (IsDisposed || Disposing)
                return;

            // Thông tin khu vực đầu trang
            _lblDisplayName.Text =
                vm.FullName ?? string.Empty;

            _lblDisplayRole.Text =
                vm.RoleDisplay ?? string.Empty;

            // Thông tin liên hệ
            _lblEmailValue.Text =
                vm.Email ?? string.Empty;

            _lblPhoneValue.Text =
                vm.MaskedPhoneNumber ?? string.Empty;

            // Các trường thông tin cá nhân
            _txtFullName.Text =
                vm.FullName ?? string.Empty;

            _txtEmail.Text =
                vm.Email ?? string.Empty;

            _txtPhone.Text =
                vm.PhoneNumber ?? string.Empty;

            _txtRole.Text =
                vm.RoleDisplay ?? string.Empty;

            // Ảnh đại diện
            string? avatarPath =
                vm.AvatarRelativePath;

            bool avatarNeedsReload =
                !string.Equals(
                    avatarPath,
                    _shownAvatarPath,
                    StringComparison.OrdinalIgnoreCase
                )
                || _picAvatar.Image == null;

            if (avatarNeedsReload)
            {
                Image? avatar =
                    LoadAvatarImage(avatarPath);

                _picAvatar.Image = avatar;

                _shownAvatarPath = avatarPath;
            }
        }

        // =================================================
        // 7. TẢI ẢNH ĐẠI DIỆN
        // =================================================

        private static Image? LoadAvatarImage(
            string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                return null;

            try
            {
                return AppTheme.LoadImageFromFile(
                    relativePath
                );
            }
            catch
            {
                return null;
            }
        }

        // =================================================
        // 8. XÓA CÁC Ô NHẬP MẬT KHẨU
        // =================================================

        private void ClearPasswordInputs()
        {
            if (IsDisposed || Disposing)
                return;

            _txtCurrentPassword.Text = string.Empty;
            _txtNewPassword.Text = string.Empty;
            _txtConfirmPassword.Text = string.Empty;
        }

        // =================================================
        // 9. ĐỔI ẢNH ĐẠI DIỆN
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
                    dialog.FileName
                ),
                "Đổi ảnh đại diện",
                LoadProfileData
            );
        }

        // =================================================
        // 10. LƯU THÔNG TIN CÁ NHÂN
        // =================================================

        private void OnSavePersonalInfoClick()
        {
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
        // 11. ĐỔI MẬT KHẨU
        // =================================================

        private void OnSavePasswordClick()
        {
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
        // 12. XỬ LÝ KẾT QUẢ THAO TÁC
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
                    "Có lỗi xảy ra trong quá trình xử lý.\n\n" +
                    ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (result == null)
            {
                MessageBox.Show(
                    FindForm(),
                    "Không nhận được kết quả xử lý từ hệ thống.",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (!result.IsSuccess)
            {
                MessageBox.Show(
                    FindForm(),
                    result.Message,
                    failTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                FieldOf(result.Field)?.FocusAndSelect();

                return;
            }

            try
            {
                onSuccess();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    FindForm(),
                    "Thao tác đã thành công nhưng không thể " +
                    "cập nhật giao diện.\n\n" + ex.Message,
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
        }

        // =================================================
        // 13. XÁC ĐỊNH TRƯỜNG CẦN HIỂN THỊ LỖI
        // =================================================

        private RoundedTextBox? FieldOf(ProfileField field)
        {
            return field switch
            {
                ProfileField.FullName =>
                    _txtFullName,

                ProfileField.Email =>
                    _txtEmail,

                ProfileField.Phone =>
                    _txtPhone,

                ProfileField.CurrentPassword =>
                    _txtCurrentPassword,

                ProfileField.NewPassword =>
                    _txtNewPassword,

                ProfileField.ConfirmPassword =>
                    _txtConfirmPassword,

                _ => null
            };
        }
    }
}
