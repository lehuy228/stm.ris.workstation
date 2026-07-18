using DevExpress.Pdf;
using DevExpress.XtraEditors;
using DevExpress.XtraPdfViewer;
using DevExpress.XtraSplashScreen;
using STM.MedicalWorkstation.Domain.Entities;
using STM.MedicalWorkstation.Application.DTOs.BO;
using STM.MedicalWorkstation.Infrastructure.Utils;
using System;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraTab;
using STM.MedicalWorkstation.Application.DTOs.KetLuan;
using System.Collections.Generic;
using DevExpress.XtraReports.UI;
using System.Text;
using System.Threading.Tasks;
using STM.MedicalWorkstation.Domain.Constants;
using DevExpress.Utils;
using STM.MedicalWorkstation.Application.DTOs;

namespace STM.MedicalWorkstation
{
    public partial class ConclusionControl : DevExpress.XtraEditors.XtraUserControl
    {
        #region Constants
        private const string STATUS_HOAN_THANH = "Hoàn thành";
        private const string STATUS_NHAP = "Nháp";
        private const float SIGNATURE_WIDTH = 80f;
        private const float SIGNATURE_HEIGHT = 40f;
        private const string SIGNATURE_MARKER = "[Sig]";
        private const string PDF_FILENAME = "Ketqua.pdf";
        private const string PDF_SIGNED_FILENAME = "KetquaSigned.pdf";
        #endregion

        #region Private Fields
        private KetQuaChanDoanResponse _kqChanDoanResponse;
        private string _machidinh;
        private string _studyInstanceUID { get; set; }
        private string _soPhieu;
        private ChiDinhDichVuResponse _chiDinhDichVuResponse { get; set; }
        private HisUserKySoResponse _hisUserKySoResponse { get; set; }
        private List<GoiYKetLuanResponse> _listGoiYKetLuan { get; set; }
        private List<ThietBiResponse> _listThietBi { get; set; }
        private List<ReportTemplateGridViewModel> _listMauBaoCao { get; set; }
        private List<HisUserResponse> _listHisUser { get; set; }
        #endregion

        #region Constructor
        public ConclusionControl(string machidinh = null, string studyInstanceUID = null)
        {
            InitializeComponent();
            STM.MedicalWorkstation.Presentation.Theme.AppTheme.ApplyTo(this);

            var warningColor = STM.MedicalWorkstation.Presentation.Theme.AppTheme.WarningTextColor;
            _txQueQuan.Properties.Appearance.ForeColor = warningColor;
            _txPatientGender.Properties.Appearance.ForeColor = warningColor;
            _txMaBN.Properties.Appearance.ForeColor = warningColor;
            this._machidinh = machidinh;
            _studyInstanceUID = studyInstanceUID;
        }
        #endregion

        #region Event Handlers - Load
        private void ConclusionForm_Load(object sender, EventArgs e)
        {
            SetupContextMenu();
            groupControl4.Width = 0;
            InitializeDataAsync();
        }

        private void SetupContextMenu()
        {
            contextMenuRichTextBox.Items.Add("Copy", null, (s, ev) => GetCurrentBox()?.Copy());
            contextMenuRichTextBox.Items.Add("Paste", null, (s, ev) => GetCurrentBox()?.Paste());
            contextMenuRichTextBox.Items.Add("Cut", null, (s, ev) => GetCurrentBox()?.Cut());
            contextMenuRichTextBox.Items.Add("Select All", null, (s, ev) => GetCurrentBox()?.SelectAll());

            _rtKetLuan.ContextMenuStrip = contextMenuRichTextBox;
            _rtKhuyenNghi.ContextMenuStrip = contextMenuRichTextBox;
            _rtMoTa.ContextMenuStrip = contextMenuRichTextBox;
        }

        private async void InitializeDataAsync()
        {
            InitPrinters();
            await Task.WhenAll(
                InitThongTinChiDinhAsync(),
                InitDanhSachThietbiAsync(),
                InitDanhSachKTVAsync(),
                InitLayoutMauAsync()
            );
            InitCbbTemplateReport();
            await InitCheckKetQuaChanDoanAsync();
        }
        #endregion

        #region Initialization Methods
        private async Task InitThongTinChiDinhAsync()
        {
            try
            {
                var lichChup = await ServiceLocator.RisService.GetLichChupAsync(_machidinh);
                if (lichChup == null)
                {
                    lichChup = (await ServiceLocator.RisService.GetDanhSachLichChupAsync(studyInstanceUID: _studyInstanceUID)).FirstOrDefault();
                }

                if (lichChup == null) return;

                _soPhieu = lichChup.SoPhieuChiDinh;
                _chiDinhDichVuResponse = await ServiceLocator.RisService.GetChiDinhDichVuAsync(lichChup.MaChiDinh);
                if (_chiDinhDichVuResponse == null) return;

                _listGoiYKetLuan = (await ServiceLocator.RisService.GetDanhSachGoiYKetLuanResponseAsync(madichvu: _chiDinhDichVuResponse.MaDichVu)).data;
                InitComboxMauGoiY();

                PopulatePatientInfo();
                PopulateChiDinhInfo();

                if (!string.IsNullOrEmpty(_chiDinhDichVuResponse.MaBacSiChiDinh))
                {
                    _hisUserKySoResponse = await ServiceLocator.SignatureService.GetByHisUserKySoIdAsync(_chiDinhDichVuResponse.MaBacSiChiDinh);
                }

                _dateTGThucHien.DateTime = DateTime.Now;
                _dateTGKetThuc.DateTime = DateTime.Now.AddMinutes(3);
            }
            catch (Exception ex)
            {
                ShowError("Lỗi khi tải thông tin chỉ định", ex);
            }
        }

        private void PopulatePatientInfo()
        {
            var benhNhan = _chiDinhDichVuResponse?.BenhNhan;
            if (benhNhan == null) return;

            _txMaBN.Text = benhNhan.MaBenhNhan ?? "";
            _txTenBN.Text = benhNhan.HoTen ?? "";
            _dateBN.DateTime = benhNhan.NgaySinh;
            _txPatientGender.Text = GetGenderText(benhNhan.GioiTinh);
            _txQueQuan.Text = $"{benhNhan.XaPhuong ?? ""}-{benhNhan.TinhThanh ?? ""}";
        }

        private void PopulateChiDinhInfo()
        {
            if (_chiDinhDichVuResponse == null) return;

            _txMaChiDinh.Text = _chiDinhDichVuResponse.MaChiDinh ?? "";
            _dateNgayChiDinh.Text = _chiDinhDichVuResponse.CreateAt.ToString("dd/MM/yyyy");
            _txBSChiDinh.Text = _chiDinhDichVuResponse.TenBacSiChiDinh ?? "";
            _txDoiTuong.Text = string.IsNullOrWhiteSpace(_chiDinhDichVuResponse.BenhNhan.MaBHYT) ? "Viện phí" : "BHYT";
            _txDichVu.Text = _chiDinhDichVuResponse.TenDichVu ?? "";
            _txChanDoan.Text = _chiDinhDichVuResponse.ChanDoanSoBo ?? "";
            _txChanDoan.ToolTip = _chiDinhDichVuResponse.ChanDoanSoBo ?? "";

            if (ServiceLocator.KeycloakUserInfo != null)
            {
                _txBSDoc.Text = $"{ServiceLocator.KeycloakUserInfo.FirstName} {ServiceLocator.KeycloakUserInfo.LastName}";
            }
        }

        private string GetGenderText(int? gioiTinh)
        {
            if (!gioiTinh.HasValue)
                return "";

            if (gioiTinh.Value == 1)
                return "Nam";

            if (gioiTinh.Value == 0)
                return "Nữ";

            return "";
        }


        private async Task InitDanhSachKTVAsync()
        {
            try
            {
                _listHisUser = (await ServiceLocator.RisService.GetDSNguoidungAsync()).data;
                if (_listHisUser == null || _listHisUser.Count == 0) return;

                ConfigureComboBox(_cbbHisUser, _listHisUser, "full_name", "id", "Chọn KTV...");
                ConfigureComboBoxColumns(_cbbHisUser, new Dictionary<string, string>
                {
                    { "full_name", "Tên KTV" },
                    { "his_id", "Mã KTV" }
                }, new[] { "user_name", "is_synced", "id" });

                if (_listHisUser.Count > 0)
                {
                    _cbbHisUser.EditValue = _listHisUser.First().id;
                }
            }
            catch (Exception ex)
            {
                ShowError("Lỗi khi tải danh sách KTV", ex);
            }
        }

        private async Task InitLayoutMauAsync()
        {
            try
            {
                _listMauBaoCao = (await ServiceLocator.RisService.GetReportTemplateAsync()).data;
                if (_listMauBaoCao == null || _listMauBaoCao.Count == 0) return;

                _cbbLayout.Properties.Items.Clear();
                foreach (var item in _listMauBaoCao)
                {
                    _cbbLayout.Properties.Items.Add(item);
                }

                if (_cbbLayout.Properties.Items.Count > 0)
                {
                    string modality = _chiDinhDichVuResponse?.Modality;
                    int index = _listMauBaoCao.FindIndex(x =>
                        string.Equals(x.Modality, modality, StringComparison.OrdinalIgnoreCase));
                    _cbbLayout.SelectedIndex = index >= 0 ? index : 0;
                }
            }
            catch (Exception ex)
            {
                ShowError("Lỗi khi tải layout mẫu", ex);
            }
        }

        private async Task InitDanhSachThietbiAsync()
        {
            try
            {
                _listThietBi = (await ServiceLocator.RisService.GetDSThietBiAsync(loaiThietBi: "Máy chụp")).data;
                if (_listThietBi == null || _listThietBi.Count == 0) return;

                ConfigureComboBox(_cbbDSThietBi, _listThietBi, "tenThietBi", "id", "Chọn thiết bị...");
                ConfigureComboBoxColumns(_cbbDSThietBi, new Dictionary<string, string>
                {
                    { "tenThietBi", "Tên thiết bị" }
                }, new[] { "id", "loaiThietBi", "trangThaiThietBi", "maThietBi" });

                if (_listThietBi.Count > 0)
                {
                    _cbbDSThietBi.EditValue = _listThietBi.First().id;
                }
            }
            catch (Exception ex)
            {
                ShowError("Lỗi khi tải danh sách thiết bị", ex);
            }
        }

        private void ConfigureComboBox<T>(LookUpEdit comboBox, List<T> dataSource, string displayMember, string valueMember, string nullText)
        {
            comboBox.Properties.DataSource = dataSource;
            comboBox.Properties.DisplayMember = displayMember;
            comboBox.Properties.ValueMember = valueMember;
            comboBox.Properties.NullText = nullText;
            comboBox.Properties.SearchMode = DevExpress.XtraEditors.Controls.SearchMode.AutoFilter;
            comboBox.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            comboBox.Properties.PopupFilterMode = DevExpress.XtraEditors.PopupFilterMode.Contains;
            comboBox.Properties.PopulateColumns();
        }

        private void ConfigureComboBoxColumns(LookUpEdit comboBox, Dictionary<string, string> visibleColumns, string[] hiddenColumns)
        {
            foreach (var kvp in visibleColumns)
            {
                if (comboBox.Properties.Columns[kvp.Key] != null)
                {
                    comboBox.Properties.Columns[kvp.Key].Caption = kvp.Value;
                }
            }

            foreach (var colName in hiddenColumns)
            {
                if (comboBox.Properties.Columns[colName] != null)
                {
                    comboBox.Properties.Columns[colName].Visible = false;
                }
            }
        }

        private void InitPrinters()
        {
            _cbbPrinters.Properties.Items.Clear();
            foreach (string printer in PrinterSettings.InstalledPrinters)
            {
                _cbbPrinters.Properties.Items.Add(printer);
            }
            if (_cbbPrinters.Properties.Items.Count > 0)
            {
                if (string.IsNullOrEmpty(ServiceLocator.ShortcutAndFontSetting.PrintSettings.Printer))
                {

                    _cbbPrinters.SelectedIndex = 0;
                }
                else
                {
                    _cbbPrinters.Text = ServiceLocator.ShortcutAndFontSetting.PrintSettings.Printer;
                }
            }
        }

        private void InitComboxMauGoiY()
        {
            if (_listGoiYKetLuan == null) return;

            _cbbMauGoiY.Properties.Items.Clear();
            foreach (var item in _listGoiYKetLuan)
            {
                _cbbMauGoiY.Properties.Items.Add(item);
            }

            if (_cbbMauGoiY.Properties.Items.Count > 0 && _kqChanDoanResponse == null)
            {
                _cbbMauGoiY.SelectedIndex = 0;
            }
        }

        private void InitCbbTemplateReport()
        {
            try
            {
                _cbbMauGoiY.Properties.Items.Clear();
                if (ServiceLocator.ReportTemplates?.data == null) return;

                foreach (var tpl in ServiceLocator.ReportTemplates.data)
                {
                    _cbbMauGoiY.Properties.Items.Add(tpl);
                }

                if (_cbbMauGoiY.Properties.Items.Count > 0)
                {
                    if (_kqChanDoanResponse == null)
                    {
                        _cbbMauGoiY.SelectedIndex = 0;
                    }
                    else
                    {
                        int index = ServiceLocator.ReportTemplates.data.FindIndex(t => t.Id == _kqChanDoanResponse.TemplateId);
                        if (index >= 0) _cbbMauGoiY.SelectedIndex = index;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("Lỗi khi tải template báo cáo", ex);
            }
        }

        private async Task InitCheckKetQuaChanDoanAsync()
        {
            try
            {
                _kqChanDoanResponse = await ServiceLocator.RisService.GetKetQuaChanDoanAsync(_machidinh);
                if (_kqChanDoanResponse != null)
                {
                    LoadKetQuaChanDoanData();
                    UpdateUIForKetQuaStatus();
                }
                else
                {
                    DisableActionButtons();
                }
            }
            catch (Exception ex)
            {
                ShowError("Lỗi khi kiểm tra kết quả chẩn đoán", ex);
            }
        }

        private void LoadKetQuaChanDoanData()
        {
            _rtMoTa.Text = _kqChanDoanResponse.Kqcls_MoTa ?? "";
            _rtKetLuan.Text = _kqChanDoanResponse.Kqcls_KetLuan ?? "";
            _rtKhuyenNghi.Text = _kqChanDoanResponse.Kqcls_DeNghi ?? "";
        }

        private void UpdateUIForKetQuaStatus()
        {
            bool isNhap = _kqChanDoanResponse.TrangThai != null && 
                          _kqChanDoanResponse.TrangThai.Equals(TrangThaiKetLuan.NHAP);

            _btnSave.Enabled = isNhap;
            _btnPrint.Enabled = true;
            _rtMoTa.Enabled = isNhap;
            _rtKetLuan.Enabled = isNhap;
            _rtKhuyenNghi.Enabled = isNhap;
            _btnSignature.Text = isNhap ? "Ký số" : "Hủy ký số";
        }

        private void DisableActionButtons()
        {
            _btnPreviewPdf.Enabled = false;
            _btnPrint.Enabled = false;
            _btnSignature.Enabled = false;
        }
        #endregion

        #region Event Handlers - Actions
        private async void _btnSave_Click(object sender, EventArgs e)
        {
            using (ShowSplashScreen("Đang lưu dữ liệu..."))
            {
                try
                {
                    _btnSave.Enabled = false;
                    var ketQuaChanDoan = await TaoKetQuaChanDoanAsync();

                    if (ketQuaChanDoan != null)
                    {
                        _btnSignature.Enabled = true;
                        _btnPreviewPdf.Enabled = true;
                        _kqChanDoanResponse = ketQuaChanDoan;
                        ShowSuccess("Lưu Kết Luận Chẩn Đoán Thành Công!");
                    }
                    else
                    {
                        ShowWarning("Lưu thất bại!");
                    }
                }
                catch (Exception ex)
                {
                    ShowError("Lỗi khi lưu dữ liệu", ex);
                }
                finally
                {
                    _btnSave.Enabled = true;
                }
            }
        }

        private void _btnCancel_Click(object sender, EventArgs e)
        {
            var parentTab = this.Parent as XtraTabPage;
            if (parentTab?.Parent is XtraTabControl tabControl)
            {
                tabControl.TabPages.Remove(parentTab);
                parentTab.Dispose();
            }
        }

        private void _btnPrint_Click(object sender, EventArgs e)
        {
            PrintPdfAsync();
        }

        private async void PrintPdfAsync()
        {
            if (!ValidateBeforePdfOperation()) return;

            using (ShowSplashScreen("Đang tải dữ liệu..."))
            {
                try
                {
                    byte[] pdfBytes = await GetPdfBytesAsync();
                    if (pdfBytes == null || pdfBytes.Length == 0)
                    {
                        ShowError("Không tải được file kết quả!", null);
                        return;
                    }

                    PrintPdfFromBytes(pdfBytes);
                }
                catch (Exception ex)
                {
                    ShowError("Lỗi khi in PDF", ex);
                }
            }
        }
        private async void _btnAsyncHis_Click(object sender, EventArgs e)
        {
        }
        private async void _btnEditPatientInfo_Click(object sender, EventArgs e)
        {
        }
        private async void _btnSupportAI_Click(object sender, EventArgs e)
        {
        }
        private async void _btnPreviewPdf_Click(object sender, EventArgs e)
        {
            if (!ValidateBeforePdfOperation()) return;

            using (ShowSplashScreen("Đang tải dữ liệu..."))
            {
                try
                {
                    byte[] pdfBytes = await GetPdfBytesAsync();
                    if (pdfBytes == null || pdfBytes.Length == 0)
                    {
                        ShowError("Không tải được file kết quả!", null);
                        return;
                    }

                    ShowPdfViewerAsync(pdfBytes);
                }
                catch (Exception ex)
                {
                    ShowError("Lỗi khi xem PDF", ex);
                }
            }
        }

        private bool ValidateBeforePdfOperation()
        {
            if (string.IsNullOrWhiteSpace(_machidinh))
            {
                ShowWarning("Chưa chọn mã chỉ định!");
                return false;
            }

            if (_kqChanDoanResponse == null)
            {
                return false;
            }

            return true;
        }

        private async Task<byte[]> GetPdfBytesAsync()
        {
            if (_kqChanDoanResponse.TrangThai == STATUS_HOAN_THANH)
            {
                return await ServiceLocator.RisService.TaiFileKetQuaChanDoanAsync(_machidinh);
            }
            else
            {
                return await GeneratePdfFromTemplateAsync();
            }
        }

        private async Task<byte[]> GeneratePdfFromTemplateAsync()
        {
            string templateId = GetSelectedTemplateId();
            if (string.IsNullOrEmpty(templateId))
            {
                ShowWarning("Vui lòng chọn layout báo cáo!");
                return null;
            }

            var template = await ServiceLocator.RisService.GetReportTemplateByIdAsync(templateId);
            var reportData = CreateBaoCaoKetLuan();
            return await ExportReportToPdfBytesAsync(template.XmlTemplate, reportData);
        }

        private string GetSelectedTemplateId()
        {
            return (_cbbLayout.SelectedItem as ReportTemplateGridViewModel)?.Id;
        }

        private void PrintPdfFromBytes(byte[] pdfBytes)
        {
            try
            {
                using (var ms = new MemoryStream(pdfBytes))
                using (PdfViewer viewer = new PdfViewer())
                {
                    viewer.LoadDocument(ms);
                    var settings = new PrinterSettings { PrinterName = _cbbPrinters.Text };
                    viewer.Print(settings);
                }
            }
            catch (Exception ex)
            {
                ShowError("Lỗi khi mở hoặc in PDF", ex);
            }
        }

        /// <summary>
        /// Hiển thị PDF viewer
        /// </summary>
        private void ShowPdfViewerAsync(byte[] pdfBytes)
        {
            

            try
            {
                if (_kqChanDoanResponse.TrangThai == STATUS_HOAN_THANH)
                {
                    string saveFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "BenhNhan", _machidinh, "KQChanDoan");
                    if (!Directory.Exists(saveFolder))
                    {
                        Directory.CreateDirectory(saveFolder);
                    }

                    string filePath = Path.Combine(saveFolder, PDF_SIGNED_FILENAME);
                    File.WriteAllBytes(filePath, pdfBytes);

                    var pdfViewer = new FormPdfViewer(pdfBytes);
                    pdfViewer.ShowDialog();
                    pdfViewer.Dispose();
                }
                else
                {
                    using (FormPdfViewer pdfViewer = new FormPdfViewer(pdfBytes))
                    {
                        pdfViewer.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("Lỗi khi mở PDF", ex);
            }
        }


        private async void _btnSignature_Click(object sender, EventArgs e)
        {
            _btnSignature.Enabled = false;
            try
            {
                if (_kqChanDoanResponse == null)
                {
                    ShowWarning("Không có dữ liệu kết quả để ký.");
                    return;
                }

                if (ServiceLocator.KeycloakUserInfo.HISCode != _kqChanDoanResponse.MaBacSiKetLuan)
                {
                    await HandleUnauthorizedUserAsync();
                    return;
                }

                if (_kqChanDoanResponse.TrangThai == TrangThaiKetLuan.NHAP)
                {
                    await HandleSignDraftAsync();
                }
                else
                {
                    using (ShowSplashScreen())
                    {
                        await HandleAlreadySignedAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("Lỗi khi ký số", ex);
            }
            finally
            {
                _btnSignature.Enabled = true;
            }
        }

        private async Task HandleSignDraftAsync()
        {
            string templateId = GetSelectedTemplateId();
            if (string.IsNullOrEmpty(templateId))
            {
                ShowWarning("Vui lòng chọn layout báo cáo trước khi ký số.");
                return;
            }

            using (ShowSplashScreen("Đang ký số..."))
            {
                try
                {
                    var template = await ServiceLocator.RisService.GetReportTemplateByIdAsync(templateId);
                    var reportData = CreateBaoCaoKetLuan();
                    byte[] pdfBytes = await ExportReportToPdfBytesAsync(template.XmlTemplate, reportData);

                    var request = BuildSignRequest(pdfBytes);
                    var signedResult = await ServiceLocator.SignatureService.SignHashPdf(request);

                    if (string.IsNullOrEmpty(signedResult))
                    {
                        ShowWarning("Quá trình ký số không thành công. Vui lòng thử lại.");
                        return;
                    }

                    byte[] signedPdfBytes = Convert.FromBase64String(signedResult);
                    await ServiceLocator.RisService.UploadSignedFileAsync(_machidinh, "pdf", "", signedPdfBytes);

                    UpdateUIAfterSigning();
                    ShowSuccess("Báo cáo đã được ký số thành công và lưu vào hệ thống.");
                }
                catch (Exception ex)
                {
                    ShowError("Đã xảy ra lỗi trong quá trình ký số", ex);
                }
            }
        }

        private void UpdateUIAfterSigning()
        {
            _rtKetLuan.Enabled = false;
            _rtKhuyenNghi.Enabled = false;
            _rtMoTa.Enabled = false;
            _btnPrint.Enabled = true;
            _btnPreviewPdf.Enabled = true;
            _btnSave.Enabled = false;
            _btnSignature.Text = "Hủy Ký số";
            _kqChanDoanResponse.TrangThai = STATUS_HOAN_THANH;
        }

        private async Task HandleAlreadySignedAsync()
        {
            var dialogResult = XtraMessageBox.Show(
                this,
                "Kết quả đã được ký số. Bạn có muốn hủy ký số để tạo lại không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (dialogResult != DialogResult.Yes) return;

            string lyDoHuy = XtraInputBox.Show("Nhập lý do hủy ký số:", "Lý do hủy", "");
            if (string.IsNullOrWhiteSpace(lyDoHuy))
            {
                ShowWarning("Bạn phải nhập lý do hủy ký số!");
                return;
            }

            bool huyOk = await ServiceLocator.RisService.HuyKetQuaChanDoanAsync(_machidinh, lyDoHuy);
            if (!huyOk)
            {
                ShowError("Hủy ký số thất bại!", null);
                return;
            }

            UpdateUIAfterCancelSigning();
        }

        private void UpdateUIAfterCancelSigning()
        {
            _rtKetLuan.Enabled = true;
            _rtKhuyenNghi.Enabled = true;
            _rtMoTa.Enabled = true;
            _btnSave.Enabled = true;
            _btnPrint.Enabled = true;
            _btnSignature.Text = "Ký số";
            _kqChanDoanResponse.TrangThai = TrangThaiKetLuan.NHAP;
        }

        private Task HandleUnauthorizedUserAsync()
        {
            if (_kqChanDoanResponse.TrangThai != TrangThaiKetLuan.NHAP)
            {
                ShowWarning("Bạn không có quyền ký hoặc hủy kết quả này.\n" +
                          "Vui lòng đăng nhập bằng tài khoản bác sĩ đã kết luận để thực hiện.");
            }
            else
            {
                ShowInfo("Bạn không phải là bác sĩ kết luận ban đầu.\n" +
                        "Hệ thống sẽ lưu kết quả dưới dạng NHÁP với thông tin bác sĩ hiện tại.");
            }
            return Task.CompletedTask;
        }

        private void _btnSyncInfo_Click(object sender, EventArgs e)
        {
            _machidinh = _txMaChiDinh.Text;
            if (string.IsNullOrWhiteSpace(_machidinh))
            {
                ShowWarning("Vui lòng nhập mã chỉ định hợp lệ!");
                return;
            }
            InitThongTinChiDinhAsync();
        }


        private void _cbbReportTemplate_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_cbbMauGoiY.SelectedItem is GoiYKetLuanResponse selected)
            {
                _rtMoTa.Text = selected.kqcls_mota;
                _rtKhuyenNghi.Text = selected.kqcls_denghi;
                _rtKetLuan.Text = selected.kqcls_ketluan;
            }
        }
        #endregion

        #region Business Logic Methods
        private async Task<KetQuaChanDoanResponse> TaoKetQuaChanDoanAsync()
        {
            var (maThietBi, tenThietBi) = GetSelectedThietBi();
            var (maKTV, tenKTV) = GetSelectedKTV();

            var request = new KetQuaChanDoanRequest()
            {
                kqcls_mota = GetTextOrDefault(_rtMoTa.Text),
                kqcls_denghi = GetTextOrDefault(_rtKhuyenNghi.Text),
                kqcls_ketluan = GetTextOrDefault(_rtKetLuan.Text),
                mabacsiketluan = ServiceLocator.KeycloakUserInfo.HISCode,
                machidinh = _machidinh,
                sophieu = _soPhieu,
                bacsiketluan = $"{ServiceLocator.KeycloakUserInfo.FirstName} {ServiceLocator.KeycloakUserInfo.LastName}",
                trangthai = STATUS_NHAP,
                kythuatvien = tenKTV,
                makythuatvien = maKTV,
                mathietbi = maThietBi,
                tenthietbi = tenThietBi,
                thoigianketthuc = _dateTGThucHien.DateTime,
                thoigianthuchien = _dateTGKetThuc.DateTime,
            };

            return await ServiceLocator.RisService.TaoKetQuaChanDoanAsync(request);
        }

        private (string maThietBi, string tenThietBi) GetSelectedThietBi()
        {
            var selectedValue = _cbbDSThietBi.EditValue;
            if (selectedValue == null) return (null, null);

            var thietBi = _cbbDSThietBi.Properties.GetDataSourceRowByKeyValue(selectedValue) as ThietBiResponse;
            return thietBi != null ? (thietBi.maThietBi, thietBi.tenThietBi) : (null, null);
        }

        private (string maKTV, string tenKTV) GetSelectedKTV()
        {
            var selectedValue = _cbbHisUser.EditValue;
            if (selectedValue == null) return (null, null);

            var ktv = _cbbHisUser.Properties.GetDataSourceRowByKeyValue(selectedValue) as HisUserResponse;
            return ktv != null ? (ktv.his_id, ktv.full_name) : (null, null);
        }

        private string GetTextOrDefault(string text)
        {
            return string.IsNullOrWhiteSpace(text) ? "_" : text;
        }

        private ThongTinKetLuanBaoCaoThuong CreateBaoCaoKetLuan()
        {
            var now = DateTime.Now;
            var ketluan = new ThongTinKetLuanBaoCaoThuong
            {
                TGBacSiChiDinh = FormatDateTime(now),
                TGBacSiKetLuan = FormatDateTime(now),
                MoTa = _kqChanDoanResponse.Kqcls_MoTa,
                KetLuan = _kqChanDoanResponse.Kqcls_KetLuan,
                KhuyenNghi = _kqChanDoanResponse.Kqcls_DeNghi,
                ChiDinhDichVu = _chiDinhDichVuResponse,
                TenBacSiKetLuan = $"{ServiceLocator.KeycloakUserInfo.FirstName} {ServiceLocator.KeycloakUserInfo.LastName}"
            };

            if (_hisUserKySoResponse != null)
            {
                ketluan.AnhChuKy = !string.IsNullOrEmpty(_hisUserKySoResponse.AnhChuKy)
                    ? _hisUserKySoResponse.AnhChuKy
                    : null;
            }

            if (ketluan.ChiDinhDichVu?.BenhNhan != null)
            {
                ketluan.GioiTinhConvert = GetGenderText(ketluan.ChiDinhDichVu.BenhNhan.GioiTinh);
            }

            return ketluan;
        }

        private string FormatDateTime(DateTime dateTime)
        {
            return $"{dateTime.Hour} giờ {dateTime.Minute} phút, Ngày {dateTime.Day} Tháng {dateTime.Month} Năm {dateTime.Year}";
        }

        private SignhashRequest BuildSignRequest(byte[] pdfBytes)
        {
            var request = new SignhashRequest
            {
                FileName = PDF_FILENAME,
                FileBase64 = Convert.ToBase64String(pdfBytes),
                UserID = ServiceLocator.KeycloakUserInfo.CCCD
            };

            using (PdfDocumentProcessor processor = new PdfDocumentProcessor())
            using (var ms = new MemoryStream(pdfBytes))
            {
                processor.LoadDocument(ms);
                var searchResults = processor.FindText(SIGNATURE_MARKER);

                if (searchResults != null && searchResults.Rectangles.Count > 0)
                {
                    var rect = searchResults.Rectangles[0];
                    request.numberPageSign = searchResults.PageIndex + 1;
                    request.coorX = (float)rect.Left - SIGNATURE_WIDTH / 4;
                    request.coorY = (float)rect.Top - SIGNATURE_HEIGHT / 2;
                    request.width = SIGNATURE_WIDTH;
                    request.height = SIGNATURE_HEIGHT;
                }
            }

            return request;
        }

        public async Task ExportReportToPdfAsync(string repxContent, object dataSource, string outputFile)
        {
            var report = CreateReportFromContent(repxContent);
            report.DataSource = new[] { dataSource };
            report.ExportToPdf(outputFile);
        }

        public async Task<byte[]> ExportReportToPdfBytesAsync(string repxContent, object dataSource)
        {
            var report = CreateReportFromContent(repxContent);
            report.DataSource = new[] { dataSource };

            using (var ms = new MemoryStream())
            {
                report.ExportToPdf(ms);
                return ms.ToArray();
            }
        }

        private XtraReport CreateReportFromContent(string repxContent)
        {
            if (string.IsNullOrEmpty(repxContent))
            {
                return new XtraReport();
            }

            using (var ms = new MemoryStream(Encoding.UTF8.GetBytes(repxContent)))
            {
                return XtraReport.FromStream(ms, true);
            }
        }
        #endregion

        #region Helper Methods
        private RichTextBox GetCurrentBox()
        {
            return ActiveControl as RichTextBox;
        }

        private IDisposable ShowSplashScreen(string caption = "Đang tải dữ liệu...", string description = "Vui lòng chờ trong giây lát...")
        {
            var parentForm = this.FindForm();
            SplashScreenManager.ShowForm(parentForm, typeof(WaitFormLoading), true, true, false);
            SplashScreenManager.Default.SetWaitFormCaption(caption);
            SplashScreenManager.Default.SetWaitFormDescription(description);
            return new SplashScreenDisposable();
        }

        private void ShowError(string message, Exception ex)
        {
            string fullMessage = ex != null ? $"{message}: {ex.Message}" : message;
            XtraMessageBox.Show(this, fullMessage, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ShowWarning(string message)
        {
            XtraMessageBox.Show(this, message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ShowSuccess(string message)
        {
            XtraMessageBox.Show(this, message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowInfo(string message)
        {
            XtraMessageBox.Show(this, message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private class SplashScreenDisposable : IDisposable
        {
            public void Dispose()
            {
                if (SplashScreenManager.Default != null && SplashScreenManager.Default.IsSplashFormVisible)
                {
                    SplashScreenManager.CloseForm(false);
                }
            }
        }
        #endregion

        #region Keyboard Shortcuts
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.F2:
                    _btnPreviewPdf.PerformClick();
                    return true;
                case Keys.F3:
                    _btnSignature.PerformClick();
                    return true;
                case Keys.F6:
                    _btnPrint.PerformClick();
                    return true;
                case Keys.F7:
                    _btnSave.PerformClick();
                    return true;
                case Keys.F12:
                    _btnCancel.PerformClick();
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        #endregion

        #region Unused Event Handlers
        private void _rtMoTa_TextChanged(object sender, EventArgs e)
        {
            // Reserved for future use
        }

        private void _btnGetImage_Click(object sender, EventArgs e)
        {
            // Reserved for future use
        }
        #endregion
    }
}


