using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraSplashScreen;
using Serilog;
using STM.MedicalWorkstation.Infrastructure.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STM.MedicalWorkstation.Presentation.Configuration
{
    public partial class SignatureControlManager : DevExpress.XtraEditors.XtraUserControl
    {
        public SignatureControlManager()
        {
            InitializeComponent();
        }

        private void SignatureControlManager_Load(object sender, EventArgs e)
        {
            LoadTemplateReport();
        }
        private void _btnAdd_Click(object sender, EventArgs e)
        {
            SignatureForm signatureForm = new SignatureForm();
            signatureForm.ShowDialog();
        }

        private void _btnSearch_Click(object sender, EventArgs e)
        {
            LoadTemplateReport();
        }

        private async void LoadTemplateReport()
        {
            var parentForm = this.FindForm();
            try
            {
                SplashScreenManager.ShowForm(parentForm, typeof(WaitFormLoading), true, true, false);
                SplashScreenManager.Default.SetWaitFormCaption("Đang tải dữ liệu...");
                SplashScreenManager.Default.SetWaitFormDescription("Vui lòng chờ trong giây lát...");

                _gridDSChuKy.DataSource = null;

                var reports = await ServiceLocator.SignatureService.GetAllHisUserKySoAsync();

                _gridDSChuKy.DataSource = reports;
                _gridDSChuKy.RefreshDataSource();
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

        private void _gridViewDSChuKy_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                GridView view = sender as GridView;
                Point pt = view.GridControl.PointToClient(Control.MousePosition);
                GridHitInfo info = view.CalcHitInfo(pt);

                //if (info.InRowCell && info.Column == gridColumnActionLayout)
                //    return;

                string id = GetSelectedRowLayoutId(view, pt);

                if (string.IsNullOrEmpty(id))
                {
                    XtraMessageBox.Show(this, "Không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                SignatureForm signatureForm = new SignatureForm(Guid.Parse(id));
                signatureForm.ShowDialog();
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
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

        private async void _gridViewDSChuKy_RowCellClick(object sender, RowCellClickEventArgs e)
        {
            try
            {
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
                                var success = await ServiceLocator.SignatureService.DeleteHisUserKySoAsync(Guid.Parse(id));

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
            }
            catch (Exception ex)
            {

            }
        }
    }
}
