using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraSplashScreen;

namespace STM.MedicalWorkstation.Presentation.Helpers
{
    public static class FormHelper
    {
        public static void ShowSplashScreen(Form parentForm, Type waitFormType, string caption, string description)
        {
            if (parentForm != null && waitFormType != null)
            {
                SplashScreenManager.ShowForm(parentForm, waitFormType, true, true, false);
                SplashScreenManager.Default.SetWaitFormCaption(caption);
                SplashScreenManager.Default.SetWaitFormDescription(description);
            }
        }

        public static void HideSplashScreen()
        {
            SplashScreenManager.CloseForm(false);
        }

        public static void ShowMessage(Control parent, string message, string title)
        {
            XtraMessageBox.Show(parent, message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void ShowError(Control parent, string message, string title)
        {
            XtraMessageBox.Show(parent, message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void ShowWarning(Control parent, string message, string title)
        {
            XtraMessageBox.Show(parent, message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static DialogResult ShowQuestion(Control parent, string message, string title)
        {
            return XtraMessageBox.Show(parent, message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        }

        public static void CenterForm(Form form, Form parent = null)
        {
            if (parent != null)
            {
                form.StartPosition = FormStartPosition.CenterParent;
            }
            else
            {
                form.StartPosition = FormStartPosition.CenterScreen;
            }
        }
    }
}

