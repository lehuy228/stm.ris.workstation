using DevExpress.XtraEditors;
using Serilog;
using STM.MedicalWorkstation.Infrastructure.Services.Auth;
using STM.MedicalWorkstation.Infrastructure.Utils;
using System;
using System.Windows.Forms;

namespace STM.MedicalWorkstation.Presentation.Configuration
{
    public partial class ChangePasswordControl : XtraUserControl
    {
        public ChangePasswordControl()
        {
            InitializeComponent();
        }

        private async void _btnChangePassword_Click(object sender, EventArgs e)
        {
            var oldPassword = _txtOldPassword.Text;
            var newPassword = _txtNewPassword.Text;
            var confirmPassword = _txtConfirmPassword.Text;

            if (string.IsNullOrEmpty(oldPassword) || string.IsNullOrEmpty(newPassword) || string.IsNullOrEmpty(confirmPassword))
            {
                XtraMessageBox.Show(this, "Vui lòng nhập đầy đủ thông tin.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPassword != confirmPassword)
            {
                XtraMessageBox.Show(this, "Mật khẩu mới và mật khẩu nhập lại không khớp.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPassword.Length < 6)
            {
                XtraMessageBox.Show(this, "Mật khẩu mới phải có ít nhất 6 ký tự.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var currentUser = ServiceLocator.SessionService?.GetCurrentUser();
            if (currentUser == null)
            {
                XtraMessageBox.Show(this, "Không xác định được người dùng hiện tại.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _btnChangePassword.Enabled = false;
            try
            {
                string error = await KeycloakService.ChangePasswordAsync(currentUser.AccessToken, oldPassword, newPassword);

                if (string.IsNullOrEmpty(error))
                {
                    _txtOldPassword.Text = string.Empty;
                    _txtNewPassword.Text = string.Empty;
                    _txtConfirmPassword.Text = string.Empty;

                    XtraMessageBox.Show(this, "Đổi mật khẩu thành công.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    XtraMessageBox.Show(this, error, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                XtraMessageBox.Show(this, "Đổi mật khẩu thất bại: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _btnChangePassword.Enabled = true;
            }
        }
    }
}
