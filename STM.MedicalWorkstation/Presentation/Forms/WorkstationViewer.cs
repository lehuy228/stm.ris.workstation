using STM.MedicalWorkstation.Infrastructure.Utils;
using System;
using System.Linq;
using System.Windows.Forms;
using Serilog;

namespace STM.MedicalWorkstation
{
    public partial class WorkstationViewer : DevExpress.XtraEditors.XtraForm
    {
        private string urlViewer;

        public WorkstationViewer(string url)
        {
            InitializeComponent();
            statusStrip1.BackColor = Presentation.Theme.AppTheme.SurfaceColor;
            _tSSLUserName.ForeColor = Presentation.Theme.AppTheme.AccentColor;
            _tssNguoiDung.ForeColor = Presentation.Theme.AppTheme.AccentColor;
            this.urlViewer = url;
            InitializeWebView2();
        }

        private async void InitializeWebView2()
        {
            var userInfo = ServiceLocator.SessionService?.GetCurrentUser();
            string fullName = string.Join(" ", new[] { userInfo?.LastName, userInfo?.FirstName }
                .Where(s => !string.IsNullOrWhiteSpace(s)));

            _tSSLUserName.Text = $"{userInfo?.Username ?? "NA"}";
            _tssNguoiDung.Text = $"{fullName}";

            if (!Uri.TryCreate(urlViewer, UriKind.Absolute, out var viewerUri))
            {
                Log.Warning("Invalid viewer URL: {Url}", urlViewer);
                return;
            }

            try
            {
                await webView21.EnsureCoreWebView2Async(null);
                webView21.Source = viewerUri;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to initialize WebView2");
            }
        }

        public void SetUrl(string newUrl)
        {
            this.Show();
            this.BringToFront();
            if (urlViewer != newUrl)
            {
                urlViewer = newUrl;
                if (webView21.CoreWebView2 != null)
                {
                    webView21.CoreWebView2.Navigate(urlViewer);
                }
                else
                {
                    InitializeWebView2();
                }
            }
        }

        private void WorkstationViewer_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true; 
                this.Hide(); 
            }
        }
    }

}
