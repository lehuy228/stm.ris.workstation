using DevExpress.XtraEditors;
using System;
using System.Reflection;
using System.Windows.Forms;

namespace STM.MedicalWorkstation.Presentation.Forms
{
    public partial class SplashForm : XtraForm
    {
        public SplashForm()
        {
            InitializeComponent();

            var version = Assembly.GetExecutingAssembly().GetName().Version;
            _lblVersion.Text = "v" + version;
        }

        public void SetStatus(string status)
        {
            if (IsDisposed)
                return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => SetStatus(status)));
                return;
            }

            _lblStatus.Text = status;
        }

        public void CloseSplash()
        {
            if (IsDisposed)
                return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action(CloseSplash));
                return;
            }

            if (!IsDisposed)
                Close();
        }
    }
}
