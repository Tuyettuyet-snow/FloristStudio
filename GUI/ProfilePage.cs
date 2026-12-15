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
        private readonly ProfileService _profileService = new();
        private string? _shownAvatarPath;                      

        public ProfilePage()
        {
            InitializeComponent();                             // ProfilePage.Designer.cs
            WireEvents();
        }

        private void WireEvents()
        {
            _btnChangeAvatar.Click += (_, _) => OnChangeAvatarClick();
            _btnSaveInfo.Click += (_, _) => OnSavePersonalInfoClick();
            _btnSavePassword.Click += (_, _) => OnSavePasswordClick();

            // Enter ở ô nào thì làm việc của nút trong thẻ đó (ô mật khẩu: Enter chuyển sang ô kế tiếp)
            _txtFullName.EnterPressed += (_, _) => OnSavePersonalInfoClick();
            _txtEmail.EnterPressed += (_, _) => OnSavePersonalInfoClick();
            _txtPhone.EnterPressed += (_, _) => OnSavePersonalInfoClick();
            _txtCurrentPassword.EnterPressed += (_, _) => _txtNewPassword.FocusAndSelect();
            _txtNewPassword.EnterPressed += (_, _) => _txtConfirmPassword.FocusAndSelect();
            _txtConfirmPassword.EnterPressed += (_, _) => OnSavePasswordClick();
        }

        
        /// và xóa mật khẩu đã gõ dở, không để mật khẩu nằm lại trên màn hình.
        
        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);
            if (Parent == null || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            ClearPasswordInputs();
            LoadProfileData();
        }

        // ----- Hiển thị -----

        public void LoadProfileData()
        {
            ProfileViewModel vm;
            try { vm = _profileService.LoadCurrentProfile(); }
            catch (Exception ex)
            {
                MessageBox.Show(FindForm(), "Không tải được hồ sơ.\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            BindProfileToControls(vm);
        }

        private void BindProfileToControls(ProfileViewModel vm)
        {
            _lblDisplayName.Text = vm.FullName;
            _lblDisplayRole.Text = vm.RoleDisplay;
            _lblEmailValue.Text = vm.Email;
            _lblPhoneValue.Text = vm.MaskedPhoneNumber;

            _txtFullName.Text = vm.FullName;
            _txtEmail.Text = vm.Email;
            _txtPhone.Text = vm.PhoneNumber;
            _txtRole.Text = vm.RoleDisplay;

            if (vm.AvatarRelativePath != _shownAvatarPath)
            {
                _shownAvatarPath = vm.AvatarRelativePath;
                _picAvatar.Image = LoadAvatarImage(vm.AvatarRelativePath);
            }
        }

        /// [ẢNH] Thiếu file hoặc file hỏng thì trả về null, ảnh đại diện hiện ô màu be, chương trình không lỗi.
        private static Image? LoadAvatarImage(string relativePath)
        {
            try { return AppTheme.LoadImageFromFile(relativePath); }
            catch (Exception) { return null; }
        }

        private void ClearPasswordInputs()
        {
            _txtCurrentPassword.Text = _txtNewPassword.Text = _txtConfirmPassword.Text = "";
        }

        // ----- Các nút -----

        private void OnChangeAvatarClick()
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Chọn ảnh đại diện mới",
                Filter = "Tệp hình ảnh (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg",
                CheckFileExists = true
            };
            if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;

            Run(() => _profileService.UpdateAvatarFromLocalFile(dialog.FileName), "Đổi ảnh đại diện", LoadProfileData);
        }

        private void OnSavePersonalInfoClick() =>
            Run(() => _profileService.SavePersonalInfo(_txtFullName.Text, _txtEmail.Text, _txtPhone.Text), "Kiểm tra thông tin", LoadProfileData);

        private void OnSavePasswordClick() =>
            Run(() => _profileService.ChangePassword(_txtCurrentPassword.Text, _txtNewPassword.Text, _txtConfirmPassword.Text),
                "Kiểm tra mật khẩu", ClearPasswordInputs);

        // ----- Báo kết quả -----

        
        private void Run(Func<OperationResult> action, string failTitle, Action onSuccess)
        {
            OperationResult result;
            try { result = action(); }
            catch (Exception ex)
            {
                MessageBox.Show(FindForm(), "Có lỗi xảy ra.\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (result.IsSuccess)
            {
                onSuccess();                                   // làm mới giao diện trước, rồi mới hiện hộp thoại
                MessageBox.Show(FindForm(), result.Message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            MessageBox.Show(FindForm(), result.Message, failTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            FieldOf(result.Field)?.FocusAndSelect();           // đưa con trỏ về đúng ô bị lỗi
        }

        private RoundedTextBox? FieldOf(ProfileField field) => field switch
        {
            ProfileField.FullName => _txtFullName,
            ProfileField.Email => _txtEmail,
            ProfileField.Phone => _txtPhone,
            ProfileField.CurrentPassword => _txtCurrentPassword,
            ProfileField.NewPassword => _txtNewPassword,
            ProfileField.ConfirmPassword => _txtConfirmPassword,
            _ => null
        };
    }
}
