using DevExpress.XtraEditors;
using DevExpress.XtraSplashScreen;
using DevExpress.XtraTab;
using DevExpress.XtraTab.ViewInfo;
using Dicom;
using Microsoft.WindowsAPICodePack.Dialogs;
using Newtonsoft.Json;
using STM.MedicalWorkstation.Infrastructure.Utils;
using System;
using System.IO;
using System.Text.Json;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;
using STM.MedicalWorkstation.Connection.AuthSDK;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraGrid.Views.Grid;
using System.Drawing;
using System.Collections.Generic;
using System.Configuration;
using Serilog;
using System.Net.Http.Headers;
using DevExpress.XtraRichEdit.UI;
using DevExpress.XtraReports.UI;
using System.Data;
using STM.MedicalWorkstation.Domain.Entities;
using STM.MedicalWorkstation.Application.DTOs.KetLuan;
using STM.MedicalWorkstation.Presentation.Configuration;
using STM.MedicalWorkstation.Presentation.Controls;
using STM.MedicalWorkstation.Presentation.Views;
using STM.MedicalWorkstation.Presentation;
using STM.MedicalWorkstation.Presentation.Presenters;

namespace STM.MedicalWorkstation
{
    /// <summary>
    /// Main form áp dụng MVP: implement IMainView, tab đầu tiên chứa OrthancControl.
    /// </summary>
    public partial class MainForm : Form, IMainView
    {
        private GridView _currentGridViewForContextMenu;
        private MainPresenter _mainPresenter;
        private OrthancControl _orthancControl;
        private RISControl _risControl;
        private Panel _mainContentPanel;
        private Panel _worklistHomePanel;
        private System.Windows.Forms.Timer _uiHeartbeatTimer;

        // ---- IMainView events ----
        public event EventHandler ViewLoaded;
        public event EventHandler ViewClosing;
        public event EventHandler ViewClosed;
        public event EventHandler<string> TabPageRequested;
        public event EventHandler<string> TabPageClosed;

        public MainForm()
        {
            InitializeComponent();
            ApplyOriginalLayoutTheme();
            InitializeOriginalWorklistTabs();

            // Tab đầu tiên: gắn OrthancControl (PACS worklist)
            
            // Tab thứ hai: gắn RISControl (RIS worklist)
            // Xóa các controls cũ trong tab (tableLayoutPanel5, panelControl11)
            
            // MVP: tạo presenter và gắn View (this)
            _mainPresenter = DependencyConfig.CreateMainPresenter(this);
            FormClosing += MainForm_FormClosing_View;
            FormClosed += MainForm_FormClosed_View;
        }

        private void ApplyOriginalLayoutTheme()
        {
            Presentation.Theme.AppTheme.ApplyTo(this);
            NormalizeOriginalLayout();
            Resize += (s, e) => NormalizeOriginalLayout();
        }

        private void NormalizeOriginalLayout()
        {
            if (menuStrip1 == null || panelControl20 == null || _tabControlMain == null)
                return;

            SuspendLayout();

            menuStrip1.Dock = DockStyle.Top;
            panelControl20.Dock = DockStyle.Bottom;
            panelControl20.Height = 55;
            _tabControlMain.Dock = DockStyle.Fill;

            Controls.SetChildIndex(_tabControlMain, 0);
            Controls.SetChildIndex(panelControl20, 1);
            Controls.SetChildIndex(menuStrip1, 2);

            statusStrip1.Dock = DockStyle.Fill;
            panelControl21.Dock = DockStyle.Right;
            panelControl21.Width = 321;

            _tabControlMain.Margin = Padding.Empty;
            _tabStudyList.Margin = Padding.Empty;
            _tabDSChiDinh.Margin = Padding.Empty;

            if (_orthancControl != null)
                _orthancControl.Dock = DockStyle.Fill;
            if (_risControl != null)
                _risControl.Dock = DockStyle.Fill;

            ResumeLayout(true);
        }

        private void InitializeOriginalWorklistTabs()
        {
            EnsureOrthancControl();
            EnsureRisControl();
            _tabControlMain.SelectedTabPage = _tabStudyList;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            Log.Information("MainForm Load started");
            NormalizeOriginalLayout();
            StartUiHeartbeat();
            ViewLoaded?.Invoke(this, EventArgs.Empty);
            Log.Information("MainForm Load completed");
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            NormalizeOriginalLayout();
            Log.Information("MainForm OnShown completed");
        }

        private void StartUiHeartbeat()
        {
            if (_uiHeartbeatTimer != null)
                return;

            _uiHeartbeatTimer = new System.Windows.Forms.Timer
            {
                Interval = 5000
            };
            _uiHeartbeatTimer.Tick += (s, e) => Log.Information("MainForm UI heartbeat");
            _uiHeartbeatTimer.Start();
        }

        private void BuildStableShell()
        {
            SuspendLayout();
            Controls.Clear();

            menuStrip1 = new MenuStrip
            {
                Dock = DockStyle.Top,
                BackColor = Presentation.Theme.AppTheme.SurfaceColor,
                ForeColor = Presentation.Theme.AppTheme.TextColor,
                ImageScalingSize = new Size(20, 20),
                Padding = new Padding(10, 3, 0, 3)
            };

            toolStripMenuItem1 = new ToolStripMenuItem("&Cai dat")
            {
                ForeColor = Presentation.Theme.AppTheme.TextColor
            };
            toolStripMenuItem1.Click += _tsmSetting_Click;

            dICOMToolStripMenuItem = new ToolStripMenuItem("DICOM")
            {
                ForeColor = Presentation.Theme.AppTheme.TextColor
            };
            _tsmiOpenPet = new ToolStripMenuItem("Open PET/CT");
            _tsmiOpenPet.Click += _tsmiOpenPet_Click;
            dICOMToolStripMenuItem.DropDownItems.Add(_tsmiOpenPet);

            hỗTrợToolStripMenuItem = new ToolStripMenuItem("Ho tro")
            {
                ForeColor = Presentation.Theme.AppTheme.TextColor
            };
            _tsmInstructionsUse = new ToolStripMenuItem("Huong dan su dung");
            _tsmAboutSoftware = new ToolStripMenuItem("Ve phan mem");
            hỗTrợToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[]
            {
                _tsmInstructionsUse,
                _tsmAboutSoftware
            });

            _tsmiLogout = new ToolStripMenuItem("&Dang xuat")
            {
                Alignment = ToolStripItemAlignment.Right,
                ForeColor = Presentation.Theme.AppTheme.TextColor
            };
            _tsmiLogout.Click += _tsmiLogout_Click;

            menuStrip1.Items.AddRange(new ToolStripItem[]
            {
                toolStripMenuItem1,
                dICOMToolStripMenuItem,
                hỗTrợToolStripMenuItem,
                _tsmiLogout
            });

            statusStrip1 = new StatusStrip
            {
                Dock = DockStyle.Bottom,
                BackColor = Presentation.Theme.AppTheme.SurfaceColor,
                ForeColor = Presentation.Theme.AppTheme.TextColor,
                ImageScalingSize = new Size(20, 20),
                Padding = new Padding(0, 0, 24, 0)
            };
            toolStripStatusLabel1 = new ToolStripStatusLabel("Ten dang nhap:")
            {
                ForeColor = Presentation.Theme.AppTheme.TextColor,
                Font = new Font("Segoe UI", 10.2F, FontStyle.Bold)
            };
            _tSSLUserName = new ToolStripStatusLabel("NA")
            {
                ForeColor = Presentation.Theme.AppTheme.AccentColor,
                Font = new Font("Segoe UI", 10.2F, FontStyle.Bold)
            };
            toolStripStatusLabel2 = new ToolStripStatusLabel("Nguoi dung:")
            {
                ForeColor = Presentation.Theme.AppTheme.TextColor,
                Font = new Font("Segoe UI", 10.2F, FontStyle.Bold),
                Padding = new Padding(20, 0, 0, 0)
            };
            _tssNguoiDung = new ToolStripStatusLabel("NA")
            {
                ForeColor = Presentation.Theme.AppTheme.AccentColor,
                Font = new Font("Segoe UI", 10.2F, FontStyle.Bold)
            };
            statusStrip1.Items.AddRange(new ToolStripItem[]
            {
                toolStripStatusLabel1,
                _tSSLUserName,
                toolStripStatusLabel2,
                _tssNguoiDung
            });

            _gridContextMenuPACS = CreatePacsContextMenu();
            _gridContextMenuRIS = CreateRisContextMenu();

            _mainContentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Presentation.Theme.AppTheme.SurfaceColor
            };

            Controls.Add(_mainContentPanel);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            BackColor = Presentation.Theme.AppTheme.SurfaceColor;
            Font = new Font("Tahoma", 10.2F, FontStyle.Regular);
            Text = "STM Workstation";
            WindowState = FormWindowState.Maximized;
            FormClosing += MainForm_FormClosing;
            FormClosed += MainForm_FormClosed;
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private ContextMenuStrip CreatePacsContextMenu()
        {
            var menu = new ContextMenuStrip();
            _tsmOpenConclusion = new ToolStripMenuItem("Tao ket luan");
            _tsmOpenConclusion.Click += _tsmOpenConclusion_Click;
            _tsmOpenViewer = new ToolStripMenuItem("Mo trinh xem anh");
            _tsmOpenViewer.Click += _tsmOpenViewer_Click;
            _tsmPrintFilm = new ToolStripMenuItem("In Film");
            _tsmPrintFilm.Click += _tsmPrintFilm_Click;
            _tsmSuaCaChup = new ToolStripMenuItem("Sua ca chup");
            _tsmSuaCaChup.Click += _tsmSuaCaChup_Click;
            menu.Items.AddRange(new ToolStripItem[]
            {
                _tsmOpenConclusion,
                _tsmOpenViewer,
                _tsmPrintFilm,
                _tsmSuaCaChup
            });
            return menu;
        }

        private ContextMenuStrip CreateRisContextMenu()
        {
            var menu = new ContextMenuStrip();
            _tsmMenuTaoKLRIS = new ToolStripMenuItem("Tao ket luan");
            _tsmMenuTaoKLRIS.Click += _tsmMenuTaoKLRIS_Click;
            menu.Items.Add(_tsmMenuTaoKLRIS);
            return menu;
        }

        private void ShowWorklistPlaceholders()
        {
            if (_mainContentPanel == null)
                return;

            _mainContentPanel.Controls.Clear();
            _worklistHomePanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Presentation.Theme.AppTheme.SurfaceColor
            };

            _worklistHomePanel.Controls.Add(CreateWorklistButton("Tai danh sach PACS", EnsureOrthancControl));
            _worklistHomePanel.Controls.Add(CreateWorklistButton("Tai danh sach RIS", EnsureRisControl));
            _worklistHomePanel.Controls.Add(CreateTitleLabel("STM Workstation"));
            _worklistHomePanel.Resize += (s, e) => LayoutWorklistHome();
            _mainContentPanel.Controls.Add(_worklistHomePanel);
            LayoutWorklistHome();
        }

        private Label CreateTitleLabel(string text)
        {
            return new Label
            {
                AutoSize = false,
                Name = "_homeTitle",
                Size = new Size(420, 40),
                ForeColor = Presentation.Theme.AppTheme.TextColor,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                BackColor = Presentation.Theme.AppTheme.SurfaceColor,
                Text = text,
                TextAlign = ContentAlignment.MiddleCenter
            };
        }

        private Button CreateWorklistButton(string buttonText, Action loadAction)
        {
            var button = new Button
            {
                AutoSize = false,
                Size = new Size(240, 48),
                BackColor = Color.FromArgb(63, 63, 70),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Presentation.Theme.AppTheme.TextColor,
                Text = buttonText,
                Padding = new Padding(16, 8, 16, 8),
                UseVisualStyleBackColor = false
            };
            button.FlatAppearance.BorderColor = Color.FromArgb(104, 104, 104);
            button.Click += (s, e) => loadAction();
            return button;
        }

        private void LayoutWorklistHome()
        {
            if (_worklistHomePanel == null)
                return;

            var title = _worklistHomePanel.Controls.Find("_homeTitle", false).FirstOrDefault();
            var buttons = _worklistHomePanel.Controls.OfType<Button>().ToList();
            var centerX = _worklistHomePanel.ClientSize.Width / 2;
            var centerY = _worklistHomePanel.ClientSize.Height / 2;

            if (title != null)
                title.Location = new Point(Math.Max(0, centerX - title.Width / 2), Math.Max(0, centerY - 90));

            for (var i = 0; i < buttons.Count; i++)
            {
                var x = centerX - buttons[i].Width - 8 + i * (buttons[i].Width + 16);
                buttons[i].Location = new Point(Math.Max(0, x), Math.Max(0, centerY - buttons[i].Height / 2));
            }
        }

        private void EnsureOrthancControl()
        {
            if (_orthancControl != null)
            {
                if (_tabStudyList != null)
                    ShowControlInTab(_tabStudyList, _orthancControl);
                else
                    ShowSingleControl(_orthancControl);
                return;
            }

            Log.Information("Initializing PACS worklist control");
            _orthancControl = new OrthancControl { Dock = DockStyle.Fill };
            if (_tabStudyList != null)
                ShowControlInTab(_tabStudyList, _orthancControl);
            else
                ShowSingleControl(_orthancControl);
            Log.Information("PACS worklist control initialized");
        }

        private void EnsureRisControl()
        {
            if (_risControl != null)
            {
                if (_tabDSChiDinh != null)
                    ShowControlInTab(_tabDSChiDinh, _risControl);
                else
                    ShowSingleControl(_risControl);
                return;
            }

            Log.Information("Initializing RIS worklist control");
            _risControl = new RISControl { Dock = DockStyle.Fill };
            if (_tabDSChiDinh != null)
                ShowControlInTab(_tabDSChiDinh, _risControl);
            else
                ShowSingleControl(_risControl);
            Log.Information("RIS worklist control initialized");
        }

        private void ShowControlInTab(XtraTabPage tabPage, Control control)
        {
            if (tabPage == null || control == null)
                return;

            tabPage.SuspendLayout();
            tabPage.Controls.Clear();
            control.Dock = DockStyle.Fill;
            tabPage.Controls.Add(control);
            tabPage.ResumeLayout(true);
        }

        private void ShowSingleControl(Control control)
        {
            if (_mainContentPanel == null || control == null)
                return;

            _mainContentPanel.SuspendLayout();
            _mainContentPanel.Controls.Clear();
            control.Dock = DockStyle.Fill;
            _mainContentPanel.Controls.Add(control);
            _mainContentPanel.ResumeLayout(true);
        }

        private void MainForm_FormClosing_View(object sender, FormClosingEventArgs e)
        {
            ViewClosing?.Invoke(this, EventArgs.Empty);
        }

        private void MainForm_FormClosed_View(object sender, FormClosedEventArgs e)
        {
            ViewClosed?.Invoke(this, EventArgs.Empty);
        }

        // ---- IMainView properties ----
        public string Username
        {
            get => _tSSLUserName?.Text ?? string.Empty;
            set { if (_tSSLUserName != null) _tSSLUserName.Text = value ?? string.Empty; }
        }

        public string FullName
        {
            get => _tssNguoiDung?.Text ?? string.Empty;
            set { if (_tssNguoiDung != null) _tssNguoiDung.Text = value ?? string.Empty; }
        }

        public int SelectedTabIndex
        {
            get => _tabControlMain?.SelectedTabPageIndex ?? 0;
            set { if (_tabControlMain != null && value >= 0 && value < _tabControlMain.TabPages.Count) _tabControlMain.SelectedTabPageIndex = value; }
        }

        // ---- IMainView methods ----
        public void ShowView() => Show();
        public void CloseView() => Close();
        public void ShowMessage(string message, string title) => XtraMessageBox.Show(this, message, title ?? "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        public void ShowError(string message, string title) => XtraMessageBox.Show(this, message, title ?? "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        public void ShowSplashScreen(string caption, string description) { SplashScreenManager.ShowForm(this, typeof(WaitFormLoading), true, true, false); SplashScreenManager.Default.SetWaitFormCaption(caption ?? ""); SplashScreenManager.Default.SetWaitFormDescription(description ?? ""); }
        public void HideSplashScreen() => SplashScreenManager.CloseForm(false);
        public void AddTabPage(string title, object control, string tag = null)
        {
            var ctrl = control as Control;
            if (ctrl == null) return;
            if (_tabControlMain == null)
            {
                ShowSingleControl(ctrl);
                return;
            }

            var page = new XtraTabPage { Text = title ?? "", Tag = tag, ShowCloseButton = DevExpress.Utils.DefaultBoolean.True };
            ctrl.Dock = DockStyle.Fill;
            page.Controls.Add(ctrl);
            _tabControlMain.TabPages.Add(page);
            _tabControlMain.SelectedTabPage = page;
        }
        public void RemoveTabPage(string tag)
        {
            if (_tabControlMain == null)
                return;

            if (string.IsNullOrEmpty(tag)) return;
            for (int i = 0; i < _tabControlMain.TabPages.Count; i++)
            {
                if (_tabControlMain.TabPages[i].Tag?.ToString() == tag) { _tabControlMain.TabPages.RemoveAt(i); return; }
            }
        }
        public void SelectTabPage(string tag)
        {
            if (_tabControlMain == null)
                return;

            if (string.IsNullOrEmpty(tag)) return;
            for (int i = 0; i < _tabControlMain.TabPages.Count; i++)
                if (_tabControlMain.TabPages[i].Tag?.ToString() == tag) { _tabControlMain.SelectedTabPage = _tabControlMain.TabPages[i]; return; }
        }
        public void SetTabCloseButtonVisibility(int tabIndex, bool visible) { if (_tabControlMain != null && tabIndex >= 0 && tabIndex < _tabControlMain.TabPages.Count) _tabControlMain.TabPages[tabIndex].ShowCloseButton = visible ? DevExpress.Utils.DefaultBoolean.True : DevExpress.Utils.DefaultBoolean.False; }

        //private void InitializeDateRange()
        //{
        //    var userInfo = ServiceLocator.SessionService.GetCurrentUser();
        //    string fullName = string.Join(" ", new[] {userInfo.LastName, userInfo.FirstName }
        //        .Where(s => !string.IsNullOrWhiteSpace(s)));

        //    _tSSLUserName.Text = $"{userInfo.Username}";
        //    _tssNguoiDung.Text = $"{fullName}";

        //    // Cấu hình nút đóng tab: Hiện trên tất cả tab ngoại trừ tab đầu
        //    _tabControlMain.ClosePageButtonShowMode = ClosePageButtonShowMode.InAllTabPageHeaders;
        //    _tabControlMain.TabPages[0].ShowCloseButton = DevExpress.Utils.DefaultBoolean.False;
        //    _tabControlMain.TabPages[1].ShowCloseButton = DevExpress.Utils.DefaultBoolean.False;

        //    _dateFrom.DateTime = DateTime.Today;
        //    _dateTo.DateTime = DateTime.Today;

        //    _dtDateFromRis.DateTime = DateTime.Today;
        //    _dtDateToRis.DateTime = DateTime.Today;
        //    _cbbTrangThai.SelectedIndex = 0;
                
        //}

        //private void InitializeModalityComboBox()
        //{
        //    _ccbModalities.Properties.Items.Clear();
        //    foreach (var modality in DicomModalities.All)
        //    {
        //        _ccbModalities.Properties.Items.Add(modality, false);
        //    }
        //}

        //private async void LoadStudyDataAsync()
        //{
        //    try
        //    {
        //        _btnSearch.Enabled = false;
        //        SplashScreenManager.ShowForm(this, typeof(WaitFormLoading), true, true, false);
        //        SplashScreenManager.Default.SetWaitFormCaption("Đang tải dữ liệu...");
        //        SplashScreenManager.Default.SetWaitFormDescription("Vui lòng chờ trong giây lát...");

        //        _gridStudyList.DataSource = null;
        //        _gridSeriesList.DataSource = null;

        //        string patientId = string.IsNullOrWhiteSpace(_txPatientID.Text) ? null : _txPatientID.Text;
        //        string patientName = string.IsNullOrWhiteSpace(_txPatientName.Text) ? null : _txPatientName.Text;

        //        var selectedModalities = _ccbModalities.Properties.GetItems()
        //            .Where(item => item.CheckState == CheckState.Checked)
        //            .Select(item => item.Value?.ToString())
        //            .ToList();

        //        string modalities = selectedModalities.Any()
        //            ? string.Join("\\\\", selectedModalities)
        //            : null;

        //        var studies = await ServiceLocator.StudyService.FindAllStudiesAsync(
        //            patientId, patientName, modalities,
        //            null, null, null, int.Parse(_cbCountResult.Text),
        //            _dateFrom.DateTime, _dateTo.DateTime);

        //        Log.Information($"Đã load được {studies.Count} study");
        //        _lbSLCaChup.Text = studies.Count.ToString();
        //        _gridStudyList.DataSource = studies;
        //        _gridStudyList.RefreshDataSource();
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Fatal(ex.Message);
        //        SplashScreenManager.CloseForm(false);
        //        XtraMessageBox.Show(this, $"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //    finally
        //    {
        //        SplashScreenManager.CloseForm(false);
        //        _btnSearch.Enabled = true;
        //    }
        //}

        private void _gridViewStudyList_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (e.FocusedRowHandle < 0) return;

            if (sender is DevExpress.XtraGrid.Views.Grid.GridView view)
            {
                string studyId = view.GetRowCellValue(e.FocusedRowHandle, "ID")?.ToString();
                if (!string.IsNullOrEmpty(studyId))
                {
                    LoadSeriesDataAsync(studyId);
                }
            }
        }

        private async void LoadSeriesDataAsync(string studyId)
        {
            try
            {
                //var series = await ServiceLocator.SeriesService.GetSeriesByStudyIdAsync(studyId);
                //_gridSeriesList.DataSource = series;
                //_gridSeriesList.RefreshDataSource();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, $"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void _cbDateRange_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void SetDateRangeBySelection(string selectedRange)
        {
            DateTime today = DateTime.Today;
            DateTime startDate = today;
            DateTime endDate = today;

            switch (selectedRange)
            {
                case "Hôm nay":
                    startDate = endDate = today;
                    break;
                case "Hôm qua":
                    startDate = endDate = today.AddDays(-1);
                    break;
                case "3 ngày qua":
                    startDate = today.AddDays(-2);
                    endDate = today;
                    break;
                case "7 ngày qua":
                    startDate = today.AddDays(-6);
                    endDate = today;
                    break;
                case "30 ngày qua":
                    startDate = today.AddDays(-29);
                    endDate = today;
                    break;
                case "Tuần này":
                    int diffStart = (int)today.DayOfWeek == 0 ? 6 : (int)today.DayOfWeek - 1;
                    startDate = today.AddDays(-diffStart);
                    endDate = startDate.AddDays(6);
                    break;
                case "Tuần trước":
                    int diffPrev = (int)today.DayOfWeek == 0 ? 6 : (int)today.DayOfWeek - 1;
                    endDate = today.AddDays(-diffPrev - 1);
                    startDate = endDate.AddDays(-6);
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

        }

        private void _btnSearch_Click(object sender, EventArgs e)
        {
            //LoadStudyDataAsync();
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

        private void OpenConclusionForFocusedRow(GridView gridView)
        {
            if (gridView == null || gridView.FocusedRowHandle < 0) return;

            if (gridView.Name == "_gridViewChiDinh")
            {
                var studyId = gridView.GetFocusedRowCellValue("ID")?.ToString();
                var patientId = gridView.GetFocusedRowCellValue("MaBenhNhan")?.ToString();
                var patientName = gridView.GetFocusedRowCellValue("HoTen")?.ToString();
                var access = gridView.GetFocusedRowCellValue("MaChiDinh")?.ToString();
                var studyInstanceUID = gridView.GetFocusedRowCellValue("StudyInstanceUID")?.ToString();

                var tabTitle = $"{patientName ?? "NA"}-{patientId ?? "NA"}";
                AddNewTabPageRIS(tabTitle, access, _tabControlMain.SelectedTabPage);
            }
            else
            {

                var studyId = gridView.GetFocusedRowCellValue("ID")?.ToString();
                var patientId = gridView.GetFocusedRowCellValue("PatientID")?.ToString();
                var patientName = gridView.GetFocusedRowCellValue("PatientName")?.ToString();
                var access = gridView.GetFocusedRowCellValue("AccessionNumber")?.ToString();
                var studyInstanceUID = gridView.GetFocusedRowCellValue("StudyInstanceUID")?.ToString();

                var tabTitle = $"{patientName ?? "NA"}-{patientId ?? "NA"}";
                AddNewTabPage(tabTitle, access, studyId, studyInstanceUID, _tabControlMain.SelectedTabPage);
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

            var titleForm =
                 (string.IsNullOrEmpty(accessionNumber) ? "NA" : accessionNumber) + "/" +
                 (string.IsNullOrEmpty(patientName) ? "NA" : patientName);
            //var url = await GenerateViewerUrlAsync(accessionNumber);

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


        private async void _gridViewStudyList_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                GridView view = sender as GridView;
                Point pt = view.GridControl.PointToClient(Control.MousePosition);
                GridHitInfo info = view.CalcHitInfo(pt);

                // Chỉ xử lý khi double click vào dòng dữ liệu thật sự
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

        private void AddNewTabPage(string title, string access, string studyID, string studyInstanceUID, XtraTabPage parentTab = null)
        {
            var existingTab = _tabControlMain.TabPages
                .OfType<XtraTabPage>()
                .FirstOrDefault(tp => tp.Tag?.ToString() == studyID);

            if (existingTab != null)
            {
                _tabControlMain.SelectedTabPage = existingTab;
                return;
            }

            var conclusionControl = new ConclusionControl(access, studyInstanceUID)
            {
                Dock = DockStyle.Fill
            };

            var newTab = new XtraTabPage
            {
                Text = title,
                ShowCloseButton = DevExpress.Utils.DefaultBoolean.True,
                Tag = studyID
            };

            // Lưu thông tin tab gốc (nơi mở ra)
            newTab.Tag = new { StudyID = studyID, ParentTab = parentTab };

            newTab.Controls.Add(conclusionControl);
            _tabControlMain.TabPages.Add(newTab);
            _tabControlMain.SelectedTabPage = newTab;
        }

        private void AddNewTabPageRIS(string title, string access,  XtraTabPage parentTab = null)
        {
            var existingTab = _tabControlMain.TabPages
                .OfType<XtraTabPage>()
                .FirstOrDefault(tp => tp.Tag?.ToString() == access);

            if (existingTab != null)
            {
                _tabControlMain.SelectedTabPage = existingTab;
                return;
            }

            var conclusionControl = new ConclusionControl(access)
            {
                Dock = DockStyle.Fill
            };

            var newTab = new XtraTabPage
            {
                Text = title,
                ShowCloseButton = DevExpress.Utils.DefaultBoolean.True,
                Tag = access
            };

            // Lưu thông tin tab gốc (nơi mở ra)
            newTab.Tag = new { StudyID = access, ParentTab = parentTab };

            newTab.Controls.Add(conclusionControl);
            _tabControlMain.TabPages.Add(newTab);
            _tabControlMain.SelectedTabPage = newTab;
        }


        private void _tabControlMain_CloseButtonClick(object sender, EventArgs e)
        {
            var arg = e as DevExpress.XtraTab.ViewInfo.ClosePageButtonEventArgs;
            if (arg?.Page == null) return;

            var tabControl = sender as XtraTabControl;
            var pageToClose = arg.Page as XtraTabPage;

            if (tabControl != null && pageToClose != null)
            {
                // Lấy ParentTab từ Tag
                var tagObj = pageToClose.Tag as dynamic;
                XtraTabPage parentTab = null;
                try
                {
                    parentTab = tagObj?.ParentTab as XtraTabPage;
                }
                catch { }

                // Xóa tab
                tabControl.TabPages.Remove(pageToClose);

                // Nếu còn tab → focus về tab gốc
                if (parentTab != null && tabControl.TabPages.Contains(parentTab))
                {
                    tabControl.SelectedTabPage = parentTab;
                }
            }
        }


        private void _tsmiLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _tsmPrinterSetting_Click(object sender, EventArgs e)
        {
            STM.MedicalWorkstation.Presentation.Configuration.PrinterSetting printerSetting = new STM.MedicalWorkstation.Presentation.Configuration.PrinterSetting();
            printerSetting.ShowDialog();
        }

        private void _tsmiOpenPet_Click(object sender, EventArgs e)
        {
            // TODO: Chức năng load DICOM qua Hirata.DicomLoader tạm thời vô hiệu hóa
            // do project Metavol (chứa Hirata.DicomLoader) chưa có trên máy.
            XtraMessageBox.Show(this,
                "Chức năng mở PET đang tạm thời không khả dụng.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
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


                //#if DEBUG
                //                string baseUrl = "http://localhost:8042/";
                //                string username = "alice";
                //                string password = "alicePassword";
                //                var byteArray = Encoding.ASCII.GetBytes($"{username}:{password}");

                //#else
                //                string username = ConfigurationManager.AppSettings["Orthanc:User"];
                //                string password = ConfigurationManager.AppSettings["Orthanc:Password"];
                //                // encode username:password thành Base64
                //                var byteArray = Encoding.ASCII.GetBytes($"{username}:{password}");

                //                string baseUrl = ConfigurationManager.AppSettings["Orthanc:BaseUrl"]; 
                //#endif

                //var studyId = _currentGridViewForContextMenu.GetFocusedRowCellValue("ID")?.ToString();
                //var folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Film", studyId);

                //if (Directory.Exists(folderPath))
                //{
                //    try
                //    {
                //        Directory.Delete(folderPath, true);
                //    }
                //    catch (Exception ex)
                //    {
                //        Log.Error(ex.Message);
                //    }
                //}

                //try
                //{

                //    Directory.CreateDirectory(folderPath);
                //}
                //catch (Exception ex)
                //{
                //    Log.Error(ex.Message);
                //}

                //                string urlKo = $"{baseUrl}/studies/{studyId}/series";

                //                var clientKo = new HttpClient();
                //                clientKo.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                //                   "Basic", Convert.ToBase64String(byteArray)
                //                );
                //                var jsonKo = await clientKo.GetStringAsync(urlKo);

                //                JArray seriesList = JArray.Parse(jsonKo);

                //                var koInstances = new List<string>();

                //                foreach (var series in seriesList)
                //                {
                //                    string modality = series["MainDicomTags"]?["Modality"]?.ToString();
                //                    if (modality == "KO")
                //                    {
                //                        var instances = series["Instances"] as JArray;
                //                        if (instances != null)
                //                        {
                //                            foreach (var instanceId in instances)
                //                            {
                //                                koInstances.Add(instanceId.ToString());
                //                            }
                //                        }
                //                    }
                //                }

                //                HashSet<string> referencedSOPs = new HashSet<string>();
                //                foreach (var koInstance in koInstances)
                //                {
                //                    string urlUID = $"{baseUrl}/instances/{koInstance}/tags?simplify";
                //                    var clientUID = new HttpClient();
                //                    clientUID.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                //                   "Basic", Convert.ToBase64String(byteArray)
                //                    );

                //                    var jsonUID = await clientUID.GetStringAsync(urlUID);

                //                    JObject obj = JObject.Parse(jsonUID);


                //                    var evidenceSeq = obj["CurrentRequestedProcedureEvidenceSequence"] as JArray;

                //                    if (evidenceSeq != null && evidenceSeq.Count > 0)
                //                    {
                //                        foreach (var item in evidenceSeq)
                //                        {
                //                            var seriesArray = item["ReferencedSeriesSequence"] as JArray;
                //                            if (seriesArray == null) continue;

                //                            foreach (var series in seriesArray)
                //                            {
                //                                var sopArray = series["ReferencedSOPSequence"] as JArray;
                //                                if (sopArray == null) continue;

                //                                foreach (var sop in sopArray)
                //                                {
                //                                    var sopUid = sop["ReferencedSOPInstanceUID"]?.ToString();
                //                                    if (!string.IsNullOrEmpty(sopUid))
                //                                        referencedSOPs.Add(sopUid);
                //                                }
                //                            }
                //                        }
                //                    }

                //                    // 2. Nếu chưa có SOP nào, lấy từ ContentSequence
                //                    if (referencedSOPs.Count == 0)
                //                    {
                //                        var contentSeq = obj["ContentSequence"] as JArray;
                //                        if (contentSeq != null)
                //                        {
                //                            foreach (var content in contentSeq)
                //                            {
                //                                var sopArray = content["ReferencedSOPSequence"] as JArray;
                //                                if (sopArray == null) continue;

                //                                foreach (var sop in sopArray)
                //                                {
                //                                    var sopUid = sop["ReferencedSOPInstanceUID"]?.ToString();
                //                                    if (!string.IsNullOrEmpty(sopUid))
                //                                        referencedSOPs.Add(sopUid);
                //                                }
                //                            }
                //                        }
                //                    }
                //                }

                //                foreach (var referencedSOP in referencedSOPs)
                //                {
                //                    string savePath = $"{folderPath}\\{referencedSOP}.dcm";
                //                    if (File.Exists(savePath))
                //                    {
                //                        continue;
                //                    }


                //                    using (var http = new HttpClient())
                //                    {
                //                        // 1. Tìm Instance ID theo SOPInstanceUID
                //                        var jsonFind = new JObject
                //                        {
                //                            ["Level"] = "Instance",
                //                            ["Query"] = new JObject
                //                            {
                //                                ["SOPInstanceUID"] = referencedSOP
                //                            }
                //                        };

                //                        var content = new StringContent(jsonFind.ToString(), Encoding.UTF8, "application/json");
                //                        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                //                      "Basic", Convert.ToBase64String(byteArray)
                //                       );
                //                        var findResp = await http.PostAsync($"{baseUrl}/tools/find", content);
                //                        findResp.EnsureSuccessStatusCode();

                //                        var findResult = JArray.Parse(await findResp.Content.ReadAsStringAsync());

                //                        if (findResult.Count == 0)
                //                        {
                //                            Log.Warning("Không tìm thấy ảnh với SOPInstanceUID này.");
                //                            return;
                //                        }

                //                        string instanceId = findResult[0].ToString();
                //                        Log.Information($"Tìm thấy InstanceID: {instanceId}");

                //                        // Tải file DICOM
                //                        var fileResp = await http.GetAsync($"{baseUrl}/instances/{instanceId}/file");
                //                        fileResp.EnsureSuccessStatusCode();

                //                        var bytes = await fileResp.Content.ReadAsByteArrayAsync();
                //                        File.WriteAllBytes(savePath, bytes);
                //                        Log.Information($"Đã lưu file DICOM tại: {savePath}");
                //                    }
                //                }

                var studyId = _currentGridViewForContextMenu.GetFocusedRowCellValue("ID")?.ToString();
                var folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Film", studyId);

                if (Directory.Exists(folderPath))
                {
                    try
                    {
                        Directory.Delete(folderPath, true);
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex.Message);
                    }
                }

                try
                {

                    Directory.CreateDirectory(folderPath);
                }
                catch (Exception ex)
                {
                    Log.Error(ex.Message);
                }

                await ServiceLocator.StudyService.GetKeyImageObject(studyId, folderPath);
                PrinterViewer printerViewer = new PrinterViewer(folderPath)
                {
                    Dock = DockStyle.Fill
                };


                var newTab = new XtraTabPage
                {
                    Text = "Trình in film",
                    ShowCloseButton = DevExpress.Utils.DefaultBoolean.True,
                    Margin = new Padding(3, 4, 3, 4),
                    Size = new System.Drawing.Size(1332, 526),
                };

                newTab.Controls.Add(printerViewer);
                _tabControlMain.TabPages.Add(newTab);
                _tabControlMain.SelectedTabPage = newTab;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                XtraMessageBox.Show(ex.ToString());
            }
        }


        private void _gridViewStudyList_PopupMenuShowing(object sender, DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventArgs e)
        {
            LoadPopupmenuPacs(sender, e);
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                Token.Cancel();
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
            }
        }

        private void textEdit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //LoadStudyDataAsync();
                e.Handled = true; 
            }
        }

      
        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {
                Token.Cancel();
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
            }
        }

        private void _tsmSetting_Click(object sender, EventArgs e)
        {
            if (_tabControlMain == null)
            {
                ShowSingleControl(new STM.MedicalWorkstation.Presentation.Configuration.SettingControl());
                return;
            }

            var existingTab = _tabControlMain.TabPages
                .OfType<XtraTabPage>()
                .FirstOrDefault(tp => tp.Tag?.ToString() == "_settingControl");

            if (existingTab != null)
            {
                _tabControlMain.SelectedTabPage = existingTab;
                return;
            }

            var settingControl = new STM.MedicalWorkstation.Presentation.Configuration.SettingControl()
            {
                Dock = DockStyle.Fill
            };

            var newTab = new XtraTabPage
            {
                Text = "Cài đặt",
                ShowCloseButton = DevExpress.Utils.DefaultBoolean.True,
                Margin = new Padding(3, 4, 3, 4),
                Size = new System.Drawing.Size(1332, 526),
                Tag = "_settingControl"
            };

            newTab.Controls.Add(settingControl);
            _tabControlMain.TabPages.Add(newTab);
            _tabControlMain.SelectedTabPage = newTab;
        }

        // NOTE: Method này đã không còn cần thiết vì _btnSearchRIS đã chuyển vào RISControl
        // RISControl có event handler riêng cho button search
        private void _btnSearchRIS_Click(object sender, EventArgs e)
        {
            // Logic đã chuyển vào RISControl._btnSearchRIS_Click
            // Method này giữ lại để tránh compile error nếu Designer vẫn gọi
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

                // Mở form EditStudyPacs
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

        private void _tabControlMain_SelectedPageChanged(object sender, TabPageChangedEventArgs e)
        {
            // NOTE: Logic RIS đã chuyển vào RISControl
            // RISControl sẽ tự xử lý khi tab được chọn
            // if (e.Page == _tabDSChiDinh) 
            // {
            //     if (_gridControlChiDinh.DataSource == null)
            //     {
            //         LoadDanhSachChiDinhAsync();
            //     }
            // }
        }

        // NOTE: Method này đã không còn cần thiết vì logic đã chuyển vào RISControl
        // RISControl có method textEditRIS_KeyDown riêng
        // private void textEditRIS_KeyDown(object sender, KeyEventArgs e)
        // {
        //     if (e.KeyCode == Keys.Enter)
        //     {
        //         LoadDanhSachChiDinhAsync();
        //         e.Handled = true;
        //     }
        // }

        // NOTE: Method này đã không còn cần thiết vì logic đã chuyển vào RISControl
        // RISControl có method LoadDanhSachChiDinhAsync riêng
        // NOTE: Method này đã được chuyển vào RISControl.LoadDanhSachChiDinhAsync()
        // Giữ lại để tránh compile error nếu có code khác đang gọi
        private async void LoadDanhSachChiDinhAsync()
        {
            // Logic đã chuyển vào RISControl
            // RISControl tự xử lý search và hiển thị kết quả
            return;
            
            /* CODE CŨ - ĐÃ CHUYỂN VÀO RISControl
            try
            {
                _btnSearchRIS.Enabled = false;
                SplashScreenManager.ShowForm(this, typeof(WaitFormLoading), true, true, false);
                SplashScreenManager.Default.SetWaitFormCaption("Đang tải dữ liệu...");
                SplashScreenManager.Default.SetWaitFormDescription("Vui lòng chờ trong giây lát...");

                _gridControlChiDinh.DataSource = null;

                string maBenhNhan = string.IsNullOrWhiteSpace(_txPatientCodeRis.Text) ? null : _txPatientCodeRis.Text;
                string tenBenhNhan = string.IsNullOrWhiteSpace(_txPatientNameRis.Text) ? null : _txPatientNameRis.Text;
                string maChiDinh = string.IsNullOrWhiteSpace(_txMaCD.Text) ? null : _txMaCD.Text;
                string tenBacSiChiDinh = string.IsNullOrWhiteSpace(_txBSCDRis.Text) ? null : _txBSCDRis.Text;
                DateTime dateTimeFrom = _dtDateFromRis.DateTime;
                DateTime dateTo = _dtDateToRis.DateTime;
                string trangThai = _cbbTrangThai.Text;
                if(trangThai.Equals("Tất cả"))
                {
                    trangThai = null;
                }

                var dsCD = await ServiceLocator.RisService.GetDSChiDinhDichVuAsync(
                        page: (int)_nudPage.Value,
                        pageSize: int.Parse(_cbPageSize.Text),
                        mabenhnhan: maBenhNhan,
                        maChiDinh: maChiDinh,
                        trangThai: trangThai,
                        modality: _cbbModalityRis.Text,
                        tenBacSiChiDinh: tenBacSiChiDinh,
                        tenBenhNhan: tenBenhNhan,
                        dateTimeFrom: dateTimeFrom,
                        dateTimeTo: dateTo
                    ) ;

                var list = ConvertToGridView(dsCD.data);

                if (list == null || list.Count == 0)
                {
                    _btnSearchRIS.Enabled = true;
                    SplashScreenManager.CloseForm(false);
                }
                _lbSLCaChup.Text = list.Count.ToString();
                _gridControlChiDinh.DataSource = list;
            }
            catch (Exception ex)
            {
                SplashScreenManager.CloseForm(false);
                XtraMessageBox.Show(this, $"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                //SplashScreenManager.CloseForm(false);
            }
            */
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
                    // ===== Bệnh nhân =====
                    MaBenhNhan = bn?.MaBenhNhan ?? "",
                    HoTen = bn?.HoTen ?? "",
                    NgaySinh = bn?.NgaySinh ?? DateTime.MinValue,
                    GioiTinh = bn?.GioiTinh ?? 0, // 1 = Nam, 0 = Nữ
                    TuNgayBHYT = bn?.TuNgayBHYT ?? DateTime.MinValue,
                    DenNgayBHYT = bn?.DenNgayBHYT ?? DateTime.MinValue,
                    MaBHYT = bn?.MaBHYT ?? "",
                    XaPhuong = bn?.XaPhuong ?? "",
                    TinhThanh = bn?.TinhThanh ?? "",
                    DanToc = bn?.DanToc ?? "",

                    // ===== Chỉ định =====
                    Sovaovien = item.Sovaovien ?? "",
                    MaChiDinh = item.MaChiDinh ?? "",
                    SoPhieuChiDinh = item.SoPhieuChiDinh ?? "",
                    MaDichVu = item.MaDichVu ?? "",
                    TenDichVu = item.TenDichVu ?? "",
                    Modality = item.Modality ?? "",
                    MaBacSiChiDinh = item.MaBacSiChiDinh ?? "",
                    TenBacSiChiDinh = item.TenBacSiChiDinh ?? "",
                    Thoigianthuchien = item.Thoigianthuchien ,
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
        }

       

        private ChiDinhDichVuDataGridView GetSelectedChiDinhDichVu()
        {
            //if (_gridViewChiDinh == null) return null;

            //int rowHandle = _gridViewChiDinh.FocusedRowHandle;
            //if (rowHandle < 0) return null;
            //var x = _gridViewChiDinh.GetRow(rowHandle);
            //return _gridViewChiDinh.GetRow(rowHandle) as ChiDinhDichVuDataGridView;
            return null;
        }

        private void _gridViewStudyListCDDV_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            LoadPopupmenuPacs(sender, e);
        }


        private void _gridViewChiDinh_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            LoadPopupmenuRIS(sender, e);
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

        private async void _gridViewStudyListCDDV_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                GridView view = sender as GridView;
                Point pt = view.GridControl.PointToClient(Control.MousePosition);
                GridHitInfo info = view.CalcHitInfo(pt);

                // Chỉ xử lý khi double click vào dòng dữ liệu thật sự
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


        private void _tsmMenuTaoKLRIS_Click(object sender, EventArgs e)
        {
            if (_currentGridViewForContextMenu != null)
            {
                OpenConclusionForFocusedRow(_currentGridViewForContextMenu);
            }
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (_tabControlMain == null)
                return base.ProcessCmdKey(ref msg, keyData);

            if (_tabControlMain.SelectedTabPage != null)
            {
                var selectedTab = _tabControlMain.SelectedTabPage;
                if (selectedTab == _tabStudyList) // Tab cố định 1
                {
                    switch (keyData)
                    {
                        case Keys.F5:
                            return true;
                    }
                    return false;
                }
                else if (selectedTab == _tabDSChiDinh) // Tab cố định 2
                {
                    switch (keyData)
                    {
                        case Keys.F5:
                            //_btnSearchRIS.PerformClick();
                            return true;
                    }
                    return false;
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

    }
}
