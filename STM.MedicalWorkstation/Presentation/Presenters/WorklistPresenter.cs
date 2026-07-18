using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using STM.MedicalWorkstation.Application.DTOs.KetLuan;
using STM.MedicalWorkstation.Application.Interfaces;
using STM.MedicalWorkstation.Domain.Entities;
using STM.MedicalWorkstation.Infrastructure.Utils;
using STM.MedicalWorkstation.Presentation.Presenters.Base;
using STM.MedicalWorkstation.Presentation.Views;
using System.Net.Http;
using System.Configuration;
using System.Text;
using Newtonsoft.Json;
using Serilog;

namespace STM.MedicalWorkstation.Presentation.Presenters
{
    public class WorklistPresenter : BasePresenter<IWorklistView>
    {
        private readonly IStudyService _studyService;
        private readonly IRisService _risService;

        public WorklistPresenter(IWorklistView view) : base(view)
        {
            _studyService = ServiceLocator.StudyService;
            _risService = ServiceLocator.RisService;
            WireUpEvents();
        }

        private void WireUpEvents()
        {
            View.SearchRequested += OnSearchRequested;
            View.SearchRISRequested += OnSearchRISRequested;
            View.StudySelected += OnStudySelected;
            View.DateRangeChanged += OnDateRangeChanged;
        }

        private async void OnSearchRISRequested(object sender, EventArgs e)
        {
            await SearchChiDinhAsync();
        }

        public override void Initialize()
        {
            base.Initialize();
            View.InitializeModalityComboBox(DicomModalities.All);
            View.InitializeDateRange();
        }

        private async void OnSearchRequested(object sender, EventArgs e)
        {
            await SearchStudiesAsync();
        }

        private void OnStudySelected(object sender, StudyOr study)
        {
            if (study == null) return;
            // Handle study selection - can load series or other related data
            // This will be implemented based on requirements
        }

        private async Task SearchStudiesAsync()
        {
            try
            {
                View.SetSearchEnabled(false);
                View.ShowSplashScreen("Đang tải dữ liệu...", "Vui lòng chờ trong giây lát...");
                View.ClearStudyList();
                View.ClearSeriesList();

                // Nối nhiều modality bằng "\\" (Orthanc format) nếu có
                string modality = null;
                if (View.SelectedModalities != null && View.SelectedModalities.Count > 0)
                    modality = string.Join("\\\\", View.SelectedModalities);

                var studies = await _studyService.FindAllStudiesAsync(
                    patientId: string.IsNullOrWhiteSpace(View.PatientID) ? null : View.PatientID,
                    patientName: string.IsNullOrWhiteSpace(View.PatientName) ? null : View.PatientName,
                    modality: modality,
                    accessionNumber: string.IsNullOrWhiteSpace(View.AccessionNumber) ? null : View.AccessionNumber,
                    limit: View.ResultCount > 0 ? View.ResultCount : 100,
                    dateFrom: View.DateFrom,
                    dateTo: View.DateTo
                );

                View.DisplayStudies(studies);
            }
            catch (Exception ex)
            {
                View.ShowError($"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi");
            }
            finally
            {
                View.SetSearchEnabled(true);
                View.HideSplashScreen();
            }
        }

        private async void OnChiDinhSelected(object sender, ChiDinhDichVuDataGridView chiDinh)
        {
            if (chiDinh == null) return;

            try
            {
                View.ShowSplashScreen("Đang tải danh sách ca chụp...", "Vui lòng chờ...");

                var studies = await _studyService.FindAllStudiesAsync(
                    patientId: string.IsNullOrWhiteSpace(View.PatientCodeRIS) ? null : View.PatientCodeRIS,
                    patientName: string.IsNullOrWhiteSpace(View.PatientNameRIS) ? null : View.PatientNameRIS,
                    modality: string.IsNullOrWhiteSpace(View.ModalityRIS) ? null : View.ModalityRIS,
                    accessionNumber: chiDinh.MaChiDinh,
                    limit: 100,
                    dateFrom: View.DateFromRIS,
                    dateTo: View.DateToRIS
                );

                View.DisplayStudyListForChiDinh(studies);
            }
            catch (Exception ex)
            {
                View.ShowError($"Lỗi khi tải danh sách ca chụp: {ex.Message}", "Lỗi");
            }
            finally
            {
                View.HideSplashScreen();
            }
        }

        private async void OnOpenViewerRequested(object sender, StudyOr study)
        {
            if (study == null || string.IsNullOrEmpty(study.StudyInstanceUID))
            {
                View.ShowMessage("Không tồn tại StudyInstanceUID", "Thông báo");
                return;
            }

            try
            {
                var url = await GenerateViewerUrlAsync(study.StudyInstanceUID);
                if (url != null)
                {
                    var title = $"{study.AccessionNumber ?? "NA"}/{study.PatientName ?? "NA"}";
                    WorkstationViewerManager.ShowViewer(url, title);
                }
                else
                {
                    View.ShowError("Không thể tạo Viewer", "Lỗi");
                }
            }
            catch (Exception ex)
            {
                View.ShowError($"Lỗi khi mở viewer: {ex.Message}", "Lỗi");
            }
        }

        private void OnOpenConclusionRequested(object sender, StudyOr study)
        {
            // This will be handled by MainPresenter
        }

        private void OnPrintFilmRequested(object sender, StudyOr study)
        {
            // Print film logic
        }

        private void OnEditStudyRequested(object sender, StudyOr study)
        {
            // Edit study logic
        }

        private void OnEditPatientRequested(object sender, StudyOr study)
        {
            // Edit patient logic
        }

        private void OnDateRangeChanged(object sender, string dateRange)
        {
            // Handle date range change
        }

        public async Task SearchChiDinhAsync()
        {
            try
            {
                View.SetSearchEnabled(false);
                View.ShowSplashScreen("Đang tải dữ liệu...", "Vui lòng chờ trong giây lát...");
                View.ClearChiDinhList();

                string trangThai = View.TrangThai;
                if (trangThai == "Tất cả")
                {
                    trangThai = null;
                }

                var result = await _risService.GetDSChiDinhDichVuAsync(
                    page: View.Page,
                    pageSize: View.PageSize,
                    mabenhnhan: string.IsNullOrWhiteSpace(View.PatientCodeRIS) ? null : View.PatientCodeRIS,
                    maChiDinh: string.IsNullOrWhiteSpace(View.SoPhieu) ? null : View.SoPhieu,
                    trangThai: trangThai,
                    modality: string.IsNullOrWhiteSpace(View.ModalityRIS) ? null : View.ModalityRIS,
                    tenBacSiChiDinh: string.IsNullOrWhiteSpace(View.BacSiChiDinh) ? null : View.BacSiChiDinh,
                    tenBenhNhan: string.IsNullOrWhiteSpace(View.PatientNameRIS) ? null : View.PatientNameRIS,
                    dateTimeFrom: View.DateFromRIS,
                    dateTimeTo: View.DateToRIS
                );

                var chiDinhList = ConvertToGridView(result.data);
                View.DisplayChiDinh(chiDinhList);
            }
            catch (Exception ex)
            {
                View.ShowError($"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi");
            }
            finally
            {
                View.SetSearchEnabled(true);
                View.HideSplashScreen();
            }
        }

        private List<ChiDinhDichVuDataGridView> ConvertToGridView(List<ChiDinhDichVuResponse> dataList)
        {
            var result = new List<ChiDinhDichVuDataGridView>();

            foreach (var item in dataList)
            {
                if (item == null) continue;

                var bn = item.BenhNhan;

                var gridItem = new ChiDinhDichVuDataGridView
                {
                    MaBenhNhan = bn?.MaBenhNhan ?? "",
                    HoTen = bn?.HoTen ?? "",
                    NgaySinh = bn?.NgaySinh ?? DateTime.MinValue,
                    GioiTinh = bn?.GioiTinh ?? 0,
                    TuNgayBHYT = bn?.TuNgayBHYT ?? DateTime.MinValue,
                    DenNgayBHYT = bn?.DenNgayBHYT ?? DateTime.MinValue,
                    MaBHYT = bn?.MaBHYT ?? "",
                    XaPhuong = bn?.XaPhuong ?? "",
                    TinhThanh = bn?.TinhThanh ?? "",
                    DanToc = bn?.DanToc ?? "",
                    Sovaovien = item.Sovaovien ?? "",
                    MaChiDinh = item.MaChiDinh ?? "",
                    SoPhieuChiDinh = item.SoPhieuChiDinh ?? "",
                    MaDichVu = item.MaDichVu ?? "",
                    TenDichVu = item.TenDichVu ?? "",
                    Modality = item.Modality ?? "",
                    MaBacSiChiDinh = item.MaBacSiChiDinh ?? "",
                    TenBacSiChiDinh = item.TenBacSiChiDinh ?? "",
                    Thoigianthuchien = item.Thoigianthuchien,
                    MaNoiChiDinh = item.MaNoiChiDinh ?? "",
                    TenNoiChiDinh = item.TenNoiChiDinh ?? "",
                    TrangThai = item.TrangThai ?? "",
                    //CreateAt = item.CreateAt,
                    UpdatedAt = item.UpdatedAt ?? "",
                    Id = item.Id ?? ""
                };

                result.Add(gridItem);
            }

            return result;
        }

        private async Task<string> GenerateViewerUrlAsync(string studyInstanceUid)
        {
            try
            {
                var client = new System.Net.Http.HttpClient();
                string tokenServiceUrl = System.Configuration.ConfigurationManager.AppSettings["View:TOKENURL"];
                string viewerBaseUrl = System.Configuration.ConfigurationManager.AppSettings["View:VIEWURL"];

                if (string.IsNullOrEmpty(tokenServiceUrl) || string.IsNullOrEmpty(viewerBaseUrl))
                {
                    Serilog.Log.Warning("View:TOKENURL or View:VIEWURL not configured in App.config");
                    return null;
                }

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

                string json = Newtonsoft.Json.JsonConvert.SerializeObject(requestBody);
                var content = new System.Net.Http.StringContent(json, System.Text.Encoding.UTF8, "application/json");

                Serilog.Log.Information($"[INFO] Gửi request tới TokenService: {tokenServiceUrl}, studyInstanceUid={studyInstanceUid}");

                var response = await client.PostAsync(tokenServiceUrl, content);
                Serilog.Log.Information($"[INFO] TokenService trả về status {(int)response.StatusCode} {response.ReasonPhrase}");

                response.EnsureSuccessStatusCode();
                string token = await response.Content.ReadAsStringAsync();

                if (!string.IsNullOrEmpty(token))
                {
                    string finalUrl = viewerBaseUrl + "?token=" + token;
                    Serilog.Log.Information($"[INFO] GenerateViewerUrl thành công: {finalUrl}");
                    return finalUrl;
                }
                else
                {
                    Serilog.Log.Warning("[WARN] TokenService trả về rỗng.");
                    return null;
                }
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "Lỗi khi generate viewer URL");
                return null;
            }
        }
    }
}

