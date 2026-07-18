using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraSplashScreen;
using Serilog;
using STM.MedicalWorkstation.Application.DTOs.KetLuan;
using STM.MedicalWorkstation.Infrastructure.Utils;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace STM.MedicalWorkstation.Presentation.Configuration
{
    public partial class ReportTemplateManager : UserControl
    {
        public ReportTemplateManager()
        {
            InitializeComponent();
            this.BackColor = Theme.AppTheme.SurfaceColor;
        }

        private async void ReportTemplateManager_Load(object sender, EventArgs e)
        {
            LoadTemplateReport();
            LoadDSDV();
        }

        private async  void LoadTemplateReport()
        {
            var parentForm = this.FindForm();
            try
            {
                SplashScreenManager.ShowForm(parentForm, typeof(WaitFormLoading), true, true, false);
                SplashScreenManager.Default.SetWaitFormCaption("Đang tải dữ liệu...");
                SplashScreenManager.Default.SetWaitFormDescription("Vui lòng chờ trong giây lát...");

                gridControlReportTemplate.DataSource = null;

                var reports = await ServiceLocator.RisService.GetReportTemplateAsync();

                gridControlReportTemplate.DataSource = reports.data;
                gridControlReportTemplate.RefreshDataSource();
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

        private void _btnSearchTempalate_Click(object sender, EventArgs e)
        {
            LoadTemplateReport();
        }

        private void _btnAddNew_Click(object sender, EventArgs e)
        {
            
            try
            {
                SplashScreenManager.ShowDefaultWaitForm("Đang tải", "Vui lòng chờ...");
                TemplateSetting templateSetting = new TemplateSetting();

                templateSetting.Show();
            }
            finally
            {
                if (SplashScreenManager.Default != null)
                    SplashScreenManager.CloseDefaultWaitForm();
            }
        }

        private void gridViewReportTemplate_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                GridView view = sender as GridView;
                Point pt = view.GridControl.PointToClient(Control.MousePosition);
                GridHitInfo info = view.CalcHitInfo(pt);

                if (info.InRowCell && info.Column == gridColumnActionLayout)
                    return;

                string id = GetSelectedRowLayoutId(view, pt);

                if (string.IsNullOrEmpty(id))
                {
                    XtraMessageBox.Show(this, "Không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                OpenTemplateSetupForFocusedRowAsync();
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
            }
        }


        private async void OpenTemplateSetupForFocusedRowAsync()
        {
            var id = gridViewReportTemplate.GetFocusedRowCellValue("Id")?.ToString();
            if (string.IsNullOrEmpty(id))
            {
                XtraMessageBox.Show(this, "Không tồn tại mẫu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                SplashScreenManager.ShowDefaultWaitForm("Đang tải", "Vui lòng chờ...");
                TemplateSetting templateSetting = new TemplateSetting(id);

                templateSetting.Show();
            }
            finally
            {
                if (SplashScreenManager.Default != null)
                    SplashScreenManager.CloseDefaultWaitForm();
            }
        }

        private async void gridViewReportTemplate_RowCellClick(object sender, RowCellClickEventArgs e)
        {
            try{
                if (e.Column == gridColumnActionLayout)
                {
                    var view = sender as GridView;
                    var id = view.GetRowCellValue(e.RowHandle, "Id")?.ToString();

                    if (!string.IsNullOrEmpty(id))
                    {
                        var result = XtraMessageBox.Show(
                            $"Bạn có chắc chắn muốn xoá bản ghi không?",
                            "Xác nhận xoá",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning);

                        if (result == DialogResult.Yes)
                        {
                            try
                            {
                                var success = await ServiceLocator.RisService.XoaReportTemplateAsync(id);

                                if (success)
                                {
                                    XtraMessageBox.Show("Đã xoá thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    view.DeleteRow(e.RowHandle);
                                }
                            }
                            catch (Exception ex)
                            {
                                XtraMessageBox.Show($"Xoá thất bại: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }catch(Exception ex)
            {

            }
        }

        private string GetSelectedRowLayoutId(GridView view, Point pt)
        {
            GridHitInfo info = view.CalcHitInfo(pt);
            if (info.InRowCell && info.RowHandle >= 0)
            {
                return view.GetRowCellValue(info.RowHandle, "Id")?.ToString();
            }
            return null;
        }

        private async void LoadDSDV()
        {
            var parentForm = this.FindForm();
            try
            {
                SplashScreenManager.ShowForm(parentForm, typeof(WaitFormLoading), true, true, false);
                SplashScreenManager.Default.SetWaitFormCaption("Đang tải dữ liệu...");
                SplashScreenManager.Default.SetWaitFormDescription("Vui lòng chờ trong giây lát...");

                gridControlDSDV.DataSource = null;
                var tenDichVu = _txtTenDV.Text;
                var maDichVu = _txMaDV.Text;
                var modality = _cbbModality.Text;
                var dsDichVu = await ServiceLocator.RisService.GetDanhSachDichVuAsync(tenDichVu: tenDichVu, maDichVu: maDichVu, modality: modality, pageSize: int.Parse(_cbbPagesizeDV.Text));
                gridControlDSDV.DataSource = dsDichVu;
                gridControlDSDV.RefreshDataSource();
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

        private async void _btnSearchDV_Click(object sender, EventArgs e)
        {
            LoadDSDV();

        }

    }
}
