using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STM.MedicalWorkstation.Infrastructure.Utils
{
    public static class WorkstationViewerManager
    {
        private static WorkstationViewer _instance;
        private static string _currentUrl;

        public static void ShowViewer(string url, string titleForm)
        {
            if (_instance == null || _instance.IsDisposed)
            {
                _instance = new WorkstationViewer(url);
                _currentUrl = url;
                _instance.FormClosed += (s, e) =>
                {
                    _instance = null;
                    _currentUrl = null;
                };
                _instance.Text = titleForm;
                _instance.Show();
                _instance.BringToFront();
            }
            else
            {
                if (_currentUrl != url)
                {
                    _currentUrl = url;
                    _instance.Text = titleForm;
                    _instance.SetUrl(url);
                    _instance.BringToFront();
                }
                else
                {
                    // URL không đổi, chỉ cần đưa form lên trước
                    _instance.BringToFront();
                }
            }
        }

        public static void ShowOnOtherScreen(XtraForm form)
        {
            if (Screen.AllScreens.Length < 2)
            {
                form.StartPosition = FormStartPosition.CenterScreen;
                form.Show();
                return;
            }

            var currentScreen = Screen.FromControl(System.Windows.Forms.Application.OpenForms[0]);

            var otherScreen = Screen.AllScreens.FirstOrDefault(s => s != currentScreen);
            if (otherScreen == null) otherScreen = Screen.PrimaryScreen;

            form.StartPosition = FormStartPosition.Manual;
            form.Location = otherScreen.WorkingArea.Location;
            form.WindowState = FormWindowState.Normal;

            form.Show();
        }
    }
}
