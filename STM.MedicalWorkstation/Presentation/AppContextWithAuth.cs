using Serilog;
using STM.MedicalWorkstation.Connection.AuthSDK;
using STM.MedicalWorkstation.Infrastructure.Services.Auth;
using STM.MedicalWorkstation.Infrastructure.Services.Dicom;
using STM.MedicalWorkstation.Infrastructure.Utils;
using STM.MedicalWorkstation.Presentation.Forms;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STM.MedicalWorkstation
{
    public class AppContextWithAuth : ApplicationContext
    {
        private SplashForm _splash;

        public AppContextWithAuth()
        {
            _splash = new SplashForm();
            _splash.Show();

            InitializeAsync();
        }

        private async void InitializeAsync()
        {
            _splash.SetStatus("Đang kiểm tra cập nhật...");

            if (await Updater.CheckAndUpdate())
            {
                return;
            }

            Task.Run(async () =>
            {
                try
                {
                    _splash.SetStatus("Đang xác thực người dùng...");

                    var token = await Token.GetToken(30);

                    if (!string.IsNullOrEmpty(token?.access_token))
                    {
                        _splash.SetStatus("Đang khởi tạo ứng dụng...");

                        ServiceLocator.KeycloakUserInfo = await KeycloakService.GetUserInfoFromToken(token?.access_token);
                        try
                        {
                            ServiceLocator.UserInfo = await ServiceLocator.SignatureService.GetUserCert(ServiceLocator.KeycloakUserInfo.CCCD);
                        }
                        catch (Exception)
                        {

                        }
                        ServiceLocator.SessionService = new SessionService();
                        ServiceLocator.SessionService.SetToken(
                            token.access_token,
                            token.refresh_token,
                            DateTime.Now.AddSeconds(token.expires_in)
                        );

                        RunOnUiThread(() =>
                        {
                            _splash?.CloseSplash();
                            _splash = null;

                            try
                            {
                                using (var doctorConfirm = new DoctorConfirmForm())
                                {
                                    if (doctorConfirm.ShowDialog() != DialogResult.OK)
                                    {
                                        ExitThread();
                                        return;
                                    }
                                }

                                Log.Information("Creating MainForm");
                                var mainForm = new STM.MedicalWorkstation.MainForm
                                {
                                    WindowState = FormWindowState.Maximized
                                };
                                MainForm = mainForm;
                                mainForm.FormClosed += (s, e) => ExitThread();

                                Log.Information("Showing MainForm");
                                mainForm.Show();
                                mainForm.Activate();
                                Log.Information("MainForm shown");
                            }
                            catch (Exception ex)
                            {
                                Log.Fatal(ex, "Failed to open MainForm");
                                MessageBox.Show("Lỗi khi mở MainForm: " + ex.Message, "Lỗi UI",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                                ExitThread();
                            }
                        });
                    }
                    else
                    {
                        ShowMessageAndExit("Không lấy được token. Hãy thử lại.", "Lỗi xác thực");
                    }
                }
                catch (OperationCanceledException)
                {
                    ShowMessageAndExit("Đăng nhập đã bị hủy.", "Thông báo");
                }
                catch (Exception ex)
                {
                    ShowMessageAndExit("Đăng nhập thất bại: " + ex.Message, "Lỗi");
                }
                finally
                {
                    Token.Cancel();
                }
            });
        }

        private void ShowMessageAndExit(string message, string title)
        {
            RunOnUiThread(() =>
            {
                _splash?.CloseSplash();
                _splash = null;
                MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ExitThread();
            });
        }

        private void RunOnUiThread(Action action)
        {
            if (action == null)
                return;

            var splash = _splash;
            if (splash != null && !splash.IsDisposed && splash.IsHandleCreated)
            {
                splash.BeginInvoke(action);
                return;
            }

            if (MainForm != null && !MainForm.IsDisposed && MainForm.IsHandleCreated)
            {
                MainForm.BeginInvoke(action);
                return;
            }

            action();
        }
    }
}
