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
    /// RIS worklist control – áp dụng MVP: implement IWorklistView, gọi WorklistPresenter thay vì Service trực tiếp.
    /// </summary>
    public partial class RISControl : UserControl, IWorklistView
    {
        private GridView _currentGridViewForContextMenu;
        private WorklistPresenter _worklistPresenter;

        // ---- IWorklistView events (RIS) ----
        public event EventHandler SearchRequested;           // Không dùng trong RISControl
        public event EventHandler SearchRISRequested;
        public event EventHandler<StudyOr> StudySelected;
        public event EventHandler<ChiDinhDichVuDataGridView> ChiDinhSelected;
        public event EventHandler<StudyOr> OpenViewerRequested;
        public event EventHandler<StudyOr> OpenConclusionRequested;
        public event EventHandler<StudyOr> PrintFilmRequested;
        public event EventHandler<StudyOr> EditStudyRequested;
        public event EventHandler<StudyOr> EditPatientRequested;
        public event EventHandler<string> DateRangeChanged;

        public RISControl()
        {
            InitializeComponent();
            Theme.AppTheme.ApplyTo(this);
            _worklistPresenter = DependencyConfig.CreateWorklistPresenter(this);
        }

        private void RISControl_Load(object sender, EventArgs e)
        {
            InitializeTrangThaiComboBox();
            _worklistPresenter.Initialize();
            _dtDateFromRis.DateTime = DateTime.Today;
            _dtDateToRis.DateTime = DateTime.Today;
        }

        private void InitializeTrangThaiComboBox()
        {
            _cbbTrangThai.Items.Clear();
            _cbbTrangThai.Items.AddRange(new object[] {
                "Tất cả",
                "Chưa thực hiện",
                "Đã lên lịch",
                "Đã thực hiện",
                "Đã hủy" });
            _cbbTrangThai.SelectedIndex = 0;
        }

        // ---- IWorklistView: PACS (không dùng trong RISControl) ----
        public string PatientID { get => ""; set { } }
        public string PatientName { get => ""; set { } }
        public List<string> SelectedModalities { get => new List<string>(); set { } }
        public DateTime? DateFrom { get => null; set { } }
        public DateTime? DateTo { get => null; set { } }
        public string StudyID { get => ""; set { } }
        public string AccessionNumber { get => ""; set { } }
        public string ReferringPhysicianName { get => ""; set { } }
        public int ResultCount { get => 50; set { } }

        // ---- IWorklistView: RIS search criteria ----
        public string PatientCodeRIS { get => _txPatientCodeRis?.Text?.Trim(); set { if (_txPatientCodeRis != null) _txPatientCodeRis.Text = value ?? ""; } }
        public string PatientNameRIS { get => _txPatientNameRis?.Text?.Trim(); set { if (_txPatientNameRis != null) _txPatientNameRis.Text = value ?? ""; } }
        public string SoPhieu { get => _txMaCD?.Text?.Trim(); set { if (_txMaCD != null) _txMaCD.Text = value ?? ""; } }
        public string BacSiChiDinh { get => _txBSCDRis?.Text?.Trim(); set { if (_txBSCDRis != null) _txBSCDRis.Text = value ?? ""; } }
        public string ModalityRIS { get => _cbbModalityRis?.Text?.Trim(); set { if (_cbbModalityRis != null) _cbbModalityRis.Text = value ?? ""; } }
        public string TrangThai { get => _cbbTrangThai?.Text?.Trim(); set { if (_cbbTrangThai != null) _cbbTrangThai.Text = value ?? ""; } }
        public DateTime? DateFromRIS { get => _dtDateFromRis?.EditValue != null ? _dtDateFromRis.DateTime : (DateTime?)null; set { if (_dtDateFromRis != null) _dtDateFromRis.EditValue = value; } }
        public DateTime? DateToRIS { get => _dtDateToRis?.EditValue != null ? _dtDateToRis.DateTime : (DateTime?)null; set { if (_dtDateToRis != null) _dtDateToRis.EditValue = value; } }
        public int Page { get => (int)(_nudPage?.Value ?? 1); set { if (_nudPage != null) _nudPage.Value = Math.Max(1, value); } }
        public int PageSize { get => int.TryParse(_cbPageSize?.Text, out int n) ? n : 20; set { if (_cbPageSize != null) _cbPageSize.Text = value.ToString(); } }

        // ---- IWorklistView: methods ----
        public void DisplayStudies(List<StudyOr> studies) { }
        public void DisplaySeries(List<Series> series) { }
        public void DisplayChiDinh(List<ChiDinhDichVuDataGridView> chiDinhList)
        {
            _gridControlChiDinh.DataSource = chiDinhList;
            _gridControlChiDinh.RefreshDataSource();
            Log.Information($"Đã hiển thị {chiDinhList?.Count ?? 0} chỉ định (qua Presenter)");
        }
        public void DisplayStudyListForChiDinh(List<StudyOr> studies) { }
        public void ClearStudyList() { }
        public void ClearSeriesList() { }
        public void ClearChiDinhList() { _gridControlChiDinh.DataSource = null; _gridControlChiDinh.RefreshDataSource(); }
        public void SetSearchEnabled(bool enabled) { if (_btnSearchRIS != null) _btnSearchRIS.Enabled = enabled; }
        public void InitializeModalityComboBox(List<string> modalities)
        {
            _cbbModalityRis?.Items.Clear();
            if (modalities == null) return;
            foreach (var m in modalities)
                _cbbModalityRis.Items.Add(m);
        }
        public void InitializeDateRange() { }
        public void ShowMessage(string message, string title) => XtraMessageBox.Show(this, message, title ?? "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        public void ShowError(string message, string title) => XtraMessageBox.Show(this, message, title ?? "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        public void ShowSplashScreen(string caption, string description)
        {
            SplashScreenManager.ShowForm(this.FindForm(), typeof(WaitFormLoading), true, true, false);
            SplashScreenManager.Default.SetWaitFormCaption(caption ?? "");
            SplashScreenManager.Default.SetWaitFormDescription(description ?? "");
        }
        public void HideSplashScreen() => SplashScreenManager.CloseForm(false);

        private void _btnSearchRIS_Click(object sender, EventArgs e)
        {
            SearchRISRequested?.Invoke(this, EventArgs.Empty);
        }

        private void textEditRIS_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SearchRISRequested?.Invoke(this, EventArgs.Empty);
                e.Handled = true;
            }
        }

        public static List<ChiDinhDichVuDataGridView> ConvertToGridView(List<ChiDinhDichVuResponse> dataList)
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
                    UpdatedAt = item.UpdatedAt ?? "",
                    Id = item.Id ?? ""
                };

                result.Add(gridItem);
            }

            return result;
        }

        private void _gridViewChiDinh_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            var view = sender as DevExpress.XtraGrid.Views.Grid.GridView;
            if (view == null) return;

            var obj = GetSelectedChiDinhDichVu();
            if (obj == null) return;
            LoadDanhSachAnhCaChup(obj);
        }

        private async void LoadDanhSachAnhCaChup(ChiDinhDichVuDataGridView obj)
        {
            var parentForm = this.FindForm();
            try
            {
                SplashScreenManager.ShowForm(parentForm, typeof(WaitFormLoading), true, true, false);
                SplashScreenManager.Default.SetWaitFormCaption("Đang tải dữ liệu...");
                SplashScreenManager.Default.SetWaitFormDescription("Vui lòng chờ trong giây lát...");

                _gridControlStudyListCDDV.DataSource = null;

                string patientId = string.IsNullOrWhiteSpace(_txPatientCodeRis.Text) ? null : _txPatientCodeRis.Text;
                string patientName = string.IsNullOrWhiteSpace(_txPatientNameRis.Text) ? null : _txPatientNameRis.Text;
                string acessNum = obj.MaChiDinh;
                string modality = string.IsNullOrWhiteSpace(_cbbModalityRis.Text) ? null : _cbbModalityRis.Text;

                var studies = await ServiceLocator.StudyService.FindAllStudiesAsync(
                    patientId: patientId,
                    patientName: patientName,
                    modality: modality,
                    accessionNumber: acessNum,
                    limit: 100,
                    dateFrom: _dtDateFromRis.EditValue != null ? _dtDateFromRis.DateTime : DateTime.Today,
                    dateTo: _dtDateToRis.EditValue != null ? _dtDateToRis.DateTime : DateTime.Today);

                Log.Information($"Đã load được {studies.Count} study");

                _gridControlStudyListCDDV.DataSource = studies;
                _gridControlStudyListCDDV.RefreshDataSource();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex.Message);
                SplashScreenManager.CloseForm(false);
                XtraMessageBox.Show(this, $"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SplashScreenManager.CloseForm(false);
            }
        }

        private ChiDinhDichVuDataGridView GetSelectedChiDinhDichVu()
        {
            if (_gridViewChiDinh == null) return null;

            int rowHandle = _gridViewChiDinh.FocusedRowHandle;
            if (rowHandle < 0) return null;
            return _gridViewChiDinh.GetRow(rowHandle) as ChiDinhDichVuDataGridView;
        }

        private void _gridViewChiDinh_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            LoadPopupmenuRIS(sender, e);
        }

        private void _gridViewStudyListCDDV_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            LoadPopupmenuPacs(sender, e);
        }

        private void LoadPopupmenuRIS(object sender, PopupMenuShowingEventArgs e)
        {
            if (e.MenuType == DevExpress.XtraGrid.Views.Grid.GridMenuType.Row)
            {
                var view = sender as GridView;
                var hitInfo = view.CalcHitInfo(e.Point);

                if (hitInfo.InRow)
                {
                    view.FocusedRowHandle = hitInfo.RowHandle;
                    _currentGridViewForContextMenu = view;
                    _gridContextMenuRIS.Show(view.GridControl, e.Point);
                }
            }
        }

        private void LoadPopupmenuPacs(object sender, PopupMenuShowingEventArgs e)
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

        private void _tsmMenuTaoKLRIS_Click(object sender, EventArgs e)
        {
            if (_currentGridViewForContextMenu != null)
            {
                OpenConclusionForFocusedRow(_currentGridViewForContextMenu);
            }
        }

        private void OpenConclusionForFocusedRow(GridView gridView)
        {
            if (gridView == null || gridView.FocusedRowHandle < 0) return;

            if (gridView.Name == "_gridViewChiDinh")
            {
                var studyId = gridView.GetFocusedRowCellValue("Id")?.ToString();
                var patientId = gridView.GetFocusedRowCellValue("MaBenhNhan")?.ToString();
                var patientName = gridView.GetFocusedRowCellValue("HoTen")?.ToString();
                var access = gridView.GetFocusedRowCellValue("MaChiDinh")?.ToString();

                var tabTitle = $"{patientName ?? "NA"}-{patientId ?? "NA"}";

                OnOpenConclusionTabRequested(new OpenConclusionEventArgs
                {
                    StudyId = studyId,
                    AccessionNumber = access,
                    TabTitle = tabTitle
                });
            }
            else
            {
                var studyId = gridView.GetFocusedRowCellValue("ID")?.ToString();
                var patientId = gridView.GetFocusedRowCellValue("PatientID")?.ToString();
                var patientName = gridView.GetFocusedRowCellValue("PatientName")?.ToString();
                var access = gridView.GetFocusedRowCellValue("AccessionNumber")?.ToString();
                var studyInstanceUID = gridView.GetFocusedRowCellValue("StudyInstanceUID")?.ToString();

                var tabTitle = $"{patientName ?? "NA"}-{patientId ?? "NA"}";

                OnOpenConclusionTabRequested(new OpenConclusionEventArgs
                {
                    StudyId = studyId,
                    AccessionNumber = access,
                    StudyInstanceUID = studyInstanceUID,
                    TabTitle = tabTitle
                });
            }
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

        private async void _gridViewStudyListCDDV_DoubleClick(object sender, EventArgs e)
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
                        await OpenViewerForFocusedRowAsync(sender as GridView);
                        OpenConclusionForFocusedRow(sender as GridView);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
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
                    System.Diagnostics.Process.Start(folderPath);
                }
                else
                {
                    XtraMessageBox.Show(this, "Không tìm thấy thư mục Film", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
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

                var titleForm =
                    (string.IsNullOrEmpty(study.AccessionNumber) ? "NA" : study.AccessionNumber) + " / " +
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

                var titleForm =
                    (string.IsNullOrEmpty(study.PatientID) ? "NA" : study.PatientID) + " / " +
                    (string.IsNullOrEmpty(study.PatientName) ? "NA" : study.PatientName);

                // TODO: Implement EditPatientPacs functionality
                // Using EditStudyPacs as temporary solution - need to create EditPatientPacs form
                XtraMessageBox.Show(this,
                    "Chức năng sửa thông tin bệnh nhân đang được phát triển",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
            }
        }

        public event EventHandler<OpenConclusionEventArgs> OpenConclusionTabRequested;

        protected virtual void OnOpenConclusionTabRequested(OpenConclusionEventArgs e)
        {
            OpenConclusionTabRequested?.Invoke(this, e);
        }
    }

    // Event args moved to STM.MedicalWorkstation.Presentation.Models.EventArgs
}
