using System;
using System.Configuration;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Serilog;
using STM.MedicalWorkstation.Presentation.Presenters.Base;
using STM.MedicalWorkstation.Presentation.Views;

namespace STM.MedicalWorkstation.Presentation.Presenters
{
    public class StudyViewerPresenter : BasePresenter<IStudyViewerView>
    {
        public StudyViewerPresenter(IStudyViewerView view) : base(view)
        {
            WireUpEvents();
        }

        private void WireUpEvents()
        {
            View.ViewLoaded += OnViewLoaded;
            View.ViewClosing += OnViewClosing;
        }

        public override void Initialize()
        {
            base.Initialize();
        }

        private void OnViewLoaded(object sender, EventArgs e)
        {
            Initialize();
        }

        private void OnViewClosing(object sender, EventArgs e)
        {
            // Handle closing logic if needed
        }

        public async Task LoadViewerAsync(string studyInstanceUID)
        {
            if (string.IsNullOrEmpty(studyInstanceUID))
            {
                View.ShowError("StudyInstanceUID không được để trống", "Lỗi");
                return;
            }

            try
            {
                var url = await GenerateViewerUrlAsync(studyInstanceUID);
                if (url != null)
                {
                    View.ViewerUrl = url;
                    View.NavigateToUrl(url);
                }
                else
                {
                    View.ShowError("Không thể tạo Viewer URL", "Lỗi");
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Lỗi khi tải viewer");
                View.ShowError($"Lỗi khi tải viewer: {ex.Message}", "Lỗi");
            }
        }

        private async Task<string> GenerateViewerUrlAsync(string studyInstanceUid)
        {
            var client = new HttpClient();
            string tokenServiceUrl = ConfigurationManager.AppSettings["View:TOKENURL"];
            string viewerBaseUrl = ConfigurationManager.AppSettings["View:VIEWURL"];

            var requestBody = new
            {
                items = new[]
                {
                    new
                    {
                        studies = new
                        {
                            study = studyInstanceUid,
                            storage = "OrthancLocal"
                        }
                    }
                }
            };

            string json = JsonConvert.SerializeObject(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                Log.Information($"[INFO] Gửi request tới TokenService: {tokenServiceUrl}, studyInstanceUid={studyInstanceUid}");

                var response = await client.PostAsync(tokenServiceUrl, content);
                Log.Information($"[INFO] TokenService trả về status {(int)response.StatusCode} {response.ReasonPhrase}");

                response.EnsureSuccessStatusCode();
                string token = await response.Content.ReadAsStringAsync();

                if (!string.IsNullOrEmpty(token))
                {
                    string finalUrl = viewerBaseUrl + "?token=" + token;
                    Log.Information($"[INFO] GenerateViewerUrl thành công: {finalUrl}");
                    return finalUrl;
                }
                else
                {
                    Log.Information("[WARN] TokenService trả về rỗng.");
                    return null;
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Lỗi khi generate viewer URL");
                return null;
            }
        }
    }
}

