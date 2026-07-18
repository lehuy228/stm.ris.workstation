using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraSplashScreen;
using STM.MedicalWorkstation.Application.DTOs.KetLuan;
using STM.MedicalWorkstation.Domain.Entities;
using STM.MedicalWorkstation.Infrastructure.Utils;
using STM.MedicalWorkstation.Presentation.Configuration;
using STM.MedicalWorkstation.Presentation.Models;
using STM.MedicalWorkstation.Presentation.Presenters;
using STM.MedicalWorkstation.Presentation.Views;
using STM.MedicalWorkstation.Presentation;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Serilog;
using System.Configuration;
using System.Net.Http;
using Newtonsoft.Json;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;

namespace STM.MedicalWorkstation.Presentation.Controls
{
    /// <summary>
    /// PACS worklist control – áp dụng MVP: implement IWorklistView, gọi WorklistPresenter thay vì Service trực tiếp.
    /// </summary>
    public partial class OrthancControl : UserControl, IWorklistView
    {
        private GridView _currentGridViewForContextMenu;
        private WorklistPresenter _worklistPresenter;

        // ---- IWorklistView events (PACS) ----
        public event EventHandler SearchRequested;
        public event EventHandler SearchRISRequested; // Không dùng trong OrthancControl; để thỏa interface
        public event EventHandler<StudyOr> StudySelected;
        public event EventHandler<ChiDinhDichVuDataGridView> ChiDinhSelected;
        public event EventHandler<StudyOr> OpenViewerRequested;
        public event EventHandler<StudyOr> OpenConclusionRequested;
        public event EventHandler<StudyOr> PrintFilmRequested;
        public event EventHandler<StudyOr> EditStudyRequested;
        public event EventHandler<StudyOr> EditPatientRequested;
        public event EventHandler<string> DateRangeChanged;

        public OrthancControl()
        {
            InitializeComponent();
            Theme.AppTheme.ApplyTo(this);
            _worklistPresenter = DependencyConfig.CreateWorklistPresenter(this);
        }

        private void OrthancControl_Load(object sender, EventArgs e)
        {
            _worklistPresenter.Initialize();
            _dateFrom.DateTime = DateTime.Today;
            _dateTo.DateTime = DateTime.Today;
            SetDateRangeEditable(_cbDateRange.Text == "Tùy chọn");
        }

        private void SetDateRangeEditable(bool editable)
        {
            if (_dateFrom != null) _dateFrom.Properties.ReadOnly = !editable;
            if (_dateTo != null) _dateTo.Properties.ReadOnly = !editable;
        }

        // ---- IWorklistView: PACS search criteria ----
        public string PatientID { get => _txPatientID?.Text?.Trim(); set { if (_txPatientID != null) _txPatientID.Text = value ?? ""; } }
        public string PatientName { get => _txPatientName?.Text?.Trim(); set { if (_txPatientName != null) _txPatientName.Text = value ?? ""; } }
        public List<string> SelectedModalities
        {
            get => _ccbModalities?.Properties.GetItems()
                ?.Where(item => item.CheckState == CheckState.Checked)
                ?.Select(item => item.Value?.ToString())
                ?.ToList() ?? new List<string>();
            set { /* optional: set checked state from list */ }
        }
        public DateTime? DateFrom { get => _dateFrom?.DateTime; set { if (_dateFrom != null) _dateFrom.DateTime = value ?? DateTime.Today; } }
        public DateTime? DateTo { get => _dateTo?.DateTime; set { if (_dateTo != null) _dateTo.DateTime = value ?? DateTime.Today; } }
       
        public string AccessionNumber { get => _txAccession?.Text?.Trim(); set { if (_txAccession != null) _txAccession.Text = value ?? ""; } }
        public int ResultCount
        {
            get => int.TryParse(_cbCountResult?.Text, out int n) ? n : 50;
            set { if (_cbCountResult != null) _cbCountResult.Text = value.ToString(); }
        }

        // ---- IWorklistView: RIS (không dùng trong OrthancControl, trả về default) ----
        public string PatientCodeRIS { get => ""; set { } }
        public string PatientNameRIS { get => ""; set { } }
        public string SoPhieu { get => ""; set { } }
        public string BacSiChiDinh { get => ""; set { } }
        public string ModalityRIS { get => ""; set { } }
        public string TrangThai { get => ""; set { } }
        public DateTime? DateFromRIS { get => null; set { } }
        public DateTime? DateToRIS { get => null; set { } }
        public int Page { get => 1; set { } }
        public int PageSize { get => 20; set { } }

        // ---- IWorklistView: methods ----
        public void DisplayStudies(List<StudyOr> studies)
        {
            _gridStudyList.DataSource = studies;
            _gridStudyList.RefreshDataSource();
            Log.Information($"Đã hiển thị {studies?.Count ?? 0} study (qua Presenter)");
        }
        public void DisplaySeries(List<Series> series) { /* OrthancControl không có grid series riêng */ }
        public void DisplayChiDinh(List<ChiDinhDichVuDataGridView> chiDinhList) { }
        public void DisplayStudyListForChiDinh(List<StudyOr> studies) { }
        public void ClearStudyList() { _gridStudyList.DataSource = null; _gridStudyList.RefreshDataSource(); }
        public void ClearSeriesList() { }
        public void ClearChiDinhList() { }
        public void SetSearchEnabled(bool enabled) { if (_btnSearch != null) _btnSearch.Enabled = enabled; }
        public void InitializeModalityComboBox(List<string> modalities)
        {
            _ccbModalities?.Properties.Items.Clear();
            if (modalities == null) return;
            foreach (var m in modalities)
                _ccbModalities.Properties.Items.Add(m, false);
        }
        public void InitializeDateRange()
        {
            _cbDateRange?.Properties.Items.Clear();
            _cbDateRange?.Properties.Items.AddRange(new object[] { "Hôm nay", "Hôm qua", "3 ngày qua", "7 ngày qua", "30 ngày qua", "Tuần này", "Tuần trước", "Tháng này", "Tháng trước", "Tùy chọn" });
        }
        public void ShowMessage(string message, string title) => XtraMessageBox.Show(this, message, title ?? "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        public void ShowError(string message, string title) => XtraMessageBox.Show(this, message, title ?? "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        public void ShowSplashScreen(string caption, string description)
        {
            SplashScreenManager.ShowForm(this.FindForm(), typeof(WaitFormLoading), true, true, false);
            SplashScreenManager.Default.SetWaitFormCaption(caption ?? "");
            SplashScreenManager.Default.SetWaitFormDescription(description ?? "");
        }
        public void HideSplashScreen() => SplashScreenManager.CloseForm(false);

        private void _btnSearch_Click(object sender, EventArgs e)
        {
            SearchRequested?.Invoke(this, EventArgs.Empty);
        }

        private void _cbDateRange_SelectedIndexChanged(object sender, EventArgs e)
        {
            var today = DateTime.Today;
            DateTime startDate = today;
            DateTime endDate = today;

            bool isCustom = _cbDateRange.Text == "Tùy chọn";
            SetDateRangeEditable(isCustom);
            if (isCustom)
            {
                return;
            }

            switch (_cbDateRange.Text)
            {
                case "Hôm nay":
                    startDate = today;
                    endDate = today;
                    break;
                case "Hôm qua":
                    startDate = today.AddDays(-1);
                    endDate = today.AddDays(-1);
                    break;
                case "3 ngày qua":
                    startDate = today.AddDays(-3);
                    endDate = today;
                    break;
                case "7 ngày qua":
                    startDate = today.AddDays(-7);
                    endDate = today;
                    break;
                case "30 ngày qua":
                    startDate = today.AddDays(-30);
                    endDate = today;
                    break;
                case "Tuần này":
                    int daysUntilMonday = ((int)today.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
                    startDate = today.AddDays(-daysUntilMonday);
                    endDate = today;
                    break;
                case "Tuần trước":
                    int daysUntilLastMonday = ((int)today.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
                    startDate = today.AddDays(-daysUntilLastMonday - 7);
                    endDate = startDate.AddDays(6);
                    break;
                case "Tháng này":
                    startDate = new DateTime(today.Year, today.Month, 1);
                    endDate = startDate.AddMonths(1).AddDays(-1);
                    break;
                case "Tháng trước":
                    DateTime firstDayLastMonth = new DateTime(today.Year, today.Month, 1).AddMonths(-1);
                    startDate = firstDayLastMonth;
                    endDate = firstDayLastMonth.AddMonths(1).AddDays(-1);
                    break;
            }

            _dateFrom.EditValue = startDate;
            _dateTo.EditValue = endDate;
        }

        private void textEdit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SearchRequested?.Invoke(this, EventArgs.Empty);
                e.Handled = true;
            }
        }

        private async void _gridViewStudyList_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                GridView view = sender as GridView;
                Point pt = view.GridControl.PointToClient(Control.MousePosition);
                GridHitInfo info = view.CalcHitInfo(pt);

                if (info.InRowCell)
                {
                    int rowHandle = info.RowHandle;
                    if (rowHandle >= 0)
                    {
                        await OpenViewerForFocusedRowAsync(view);
                        OpenConclusionForFocusedRow(view);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
            }
        }

        private void _gridViewStudyList_PopupMenuShowing(object sender, DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventArgs e)
        {
            if (e.MenuType == DevExpress.XtraGrid.Views.Grid.GridMenuType.Row)
            {
                var view = sender as GridView;
                var hitInfo = view.CalcHitInfo(e.Point);

                if (hitInfo.InRow)
                {
                    view.FocusedRowHandle = hitInfo.RowHandle;
                    _currentGridViewForContextMenu = view;
                    _gridContextMenuPACS.Show(view.GridControl, e.Point);
                }
            }
        }

        private void OpenConclusionForFocusedRow(GridView gridView)
        {
            if (gridView == null || gridView.FocusedRowHandle < 0) return;

            var studyId = gridView.GetFocusedRowCellValue("ID")?.ToString();
            var patientId = gridView.GetFocusedRowCellValue("PatientID")?.ToString();
            var patientName = gridView.GetFocusedRowCellValue("PatientName")?.ToString();
            var access = gridView.GetFocusedRowCellValue("AccessionNumber")?.ToString();
            var studyInstanceUID = gridView.GetFocusedRowCellValue("StudyInstanceUID")?.ToString();

            var tabTitle = $"{patientName ?? "NA"}-{patientId ?? "NA"}";
            
            // Raise event để parent form xử lý
            OnOpenConclusionTabRequested(new OpenConclusionEventArgs
            {
                StudyId = studyId,
                AccessionNumber = access,
                StudyInstanceUID = studyInstanceUID,
                TabTitle = tabTitle
            });
        }

        private async Task OpenViewerForFocusedRowAsync(GridView gridView)
        {
            if (gridView == null || gridView.FocusedRowHandle < 0) return;

            var accessionNumber = gridView.GetFocusedRowCellValue("AccessionNumber")?.ToString();
            var patientName = gridView.GetFocusedRowCellValue("PatientName")?.ToString();
            var studyInstanceUID = gridView.GetFocusedRowCellValue("StudyInstanceUID")?.ToString();
            
            if (string.IsNullOrEmpty(studyInstanceUID))
            {
                XtraMessageBox.Show(this, "Không tồn tại StudyInstaceUID", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var titleForm = (string.IsNullOrEmpty(accessionNumber) ? "NA" : accessionNumber) + "/" +
                           (string.IsNullOrEmpty(patientName) ? "NA" : patientName);

            var url = await GenerateViewerUrlStudyAsync(studyInstanceUID);

            if (url != null)
            {
                WorkstationViewerManager.ShowViewer(url, titleForm);
            }
            else
            {
                XtraMessageBox.Show(this, "Không thể tạo Viewer", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async Task<string> GenerateViewerUrlStudyAsync(string studyInstanceUid)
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
                Log.Error(ex.Message);
                return null;
            }
        }

        private void _tsmOpenConclusion_Click(object sender, EventArgs e)
        {
            if (_currentGridViewForContextMenu != null)
            {
                OpenConclusionForFocusedRow(_currentGridViewForContextMenu);
            }
        }

        private async void _tsmOpenViewer_Click(object sender, EventArgs e)
        {
            try
            {
                if (_currentGridViewForContextMenu != null)
                {
                    await OpenViewerForFocusedRowAsync(_currentGridViewForContextMenu);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
            }
        }

        private async void _tsmPrintFilm_Click(object sender, EventArgs e)
        {
            try
            {
                var studyId = _currentGridViewForContextMenu.GetFocusedRowCellValue("ID")?.ToString();
                var folderPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Film", studyId);

                if (System.IO.Directory.Exists(folderPath))
                {
                    try
                    {
                        System.IO.Directory.Delete(folderPath, true);
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex.Message);
                    }
                }

                try
                {
                    System.IO.Directory.CreateDirectory(folderPath);
                }
                catch (Exception ex)
                {
                    Log.Error(ex.Message);
                }

                await ServiceLocator.StudyService.GetKeyImageObject(studyId, folderPath);
                
                var printerViewer = new PrinterViewer(folderPath)
                {
                    Dock = DockStyle.Fill
                };

                OnOpenPrinterViewerRequested(new OpenPrinterViewerEventArgs
                {
                    PrinterViewer = printerViewer,
                    Title = "Trình in film"
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                XtraMessageBox.Show(ex.ToString());
            }
        }

        private void _tsmSuaCaChup_Click(object sender, EventArgs e)
        {
            try
            {
                var view = _currentGridViewForContextMenu;
                var study = view.GetFocusedRow() as StudyOr;

                if (study == null || string.IsNullOrEmpty(study.StudyInstanceUID))
                {
                    XtraMessageBox.Show(this,
                        "Không tìm thấy Study hoặc thiếu StudyInstanceUID",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                var titleForm = (string.IsNullOrEmpty(study.AccessionNumber) ? "NA" : study.AccessionNumber) + " / " +
                               (string.IsNullOrEmpty(study.PatientName) ? "NA" : study.PatientName);

                using (var editForm = new EditStudyPacs(study) { Text = "Chỉnh sửa Study - " + titleForm })
                {
                    editForm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
            }
        }

        private void _tsmSuaBN_Click(object sender, EventArgs e)
        {
            try
            {
                var view = _currentGridViewForContextMenu;
                var study = view.GetFocusedRow() as StudyOr;

                if (study == null)
                {
                    XtraMessageBox.Show(this,
                        "Không tìm thấy Study",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                // TODO: Implement edit patient functionality
                XtraMessageBox.Show(this, "Chức năng sửa bệnh nhân đang được phát triển", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
            }
        }

        // Events để parent form có thể xử lý
        public event EventHandler<OpenConclusionEventArgs> OpenConclusionTabRequested;
        public event EventHandler<OpenPrinterViewerEventArgs> OpenPrinterViewerRequested;

        protected virtual void OnOpenConclusionTabRequested(OpenConclusionEventArgs e)
        {
            OpenConclusionTabRequested?.Invoke(this, e);
        }

        protected virtual void OnOpenPrinterViewerRequested(OpenPrinterViewerEventArgs e)
        {
            OpenPrinterViewerRequested?.Invoke(this, e);
        }

        private void _txAccession_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void labelControl9_Click(object sender, EventArgs e)
        {

        }
    }

    // Event args moved to STM.MedicalWorkstation.Presentation.Models.EventArgs
}
