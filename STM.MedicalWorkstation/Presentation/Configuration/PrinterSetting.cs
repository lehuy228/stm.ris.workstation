using DevExpress.XtraEditors;
using FellowOakDicom.Network;
using FellowOakDicom.Network.Client;
using Serilog;
using STM.MedicalWorkstation.Domain.Entities;
using STM.MedicalWorkstation.Infrastructure.Utils;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net.Sockets;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace STM.MedicalWorkstation.Presentation.Configuration
{
    public partial class PrinterSetting : XtraForm
    {
        private readonly string _filePath;
        public PrinterDicomData printerDicom = new PrinterDicomData();

        public PrinterSetting()
        {
            InitializeComponent();

            string exeDir = ConfigurationManager.AppSettings["PrintSetupPath"];
            _filePath = Path.Combine(exeDir, ConfigurationManager.AppSettings["PrinterSettingFile"] ?? "PrinterDicomSettings.xml");
        }

        private void PrinterSetting_Load(object sender, EventArgs e)
        {
            LoadPrinters();
        }

        public void LoadPrinters()
        {
            try
            {
                Log.Information("LoadPrinters bắt đầu...");

                if (!File.Exists(_filePath))
                {
                    Log.Information("File cấu hình {_filePath} chưa tồn tại. Tạo file mới.");

                    var serializerExist = new XmlSerializer(typeof(PrinterDicomData));
                    using (var stream = File.Create(_filePath))
                    {
                        serializerExist.Serialize(stream, printerDicom);
                    }

                    Log.Information("File cấu hình mới đã được tạo.");
                    return;
                }

                Log.Information("Đang đọc file cấu hình: {_filePath}");

                XmlSerializer serializer = new XmlSerializer(typeof(PrinterDicomData));
                using (FileStream fs = new FileStream(_filePath, FileMode.Open))
                {
                    printerDicom = (PrinterDicomData)serializer.Deserialize(fs);
                }

                _txCallingAETitle.Text = null;
                _gridPrinters.DataSource = null;
                _txCallingAETitle.Text = printerDicom.CallingAETitle;
                _gridPrinters.DataSource = printerDicom.Printers;
                _gridPrinters.RefreshDataSource();

                Log.Information("LoadPrinters hoàn tất.");
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                MessageBox.Show("Không thể load danh sách máy in. Vui lòng kiểm tra log!",
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private async void _btnECHO_Click(object sender, EventArgs e)
        {
            try
            {
                var callingAETitle = _txCallingAETitle.Text;
                if (string.IsNullOrWhiteSpace(callingAETitle))
                {
                    XtraMessageBox.Show(
                           "Chưa điền AETitle.\n" +
                           "Vui lòng kiểm tra lại trước khi lưu.",
                           "Cảnh báo",
                           MessageBoxButtons.OK,
                           MessageBoxIcon.Warning);
                    return;

                }

                SetBusy(true);
                //await RunEchoFromSelectedRowAsync();
                await RunEchoFromSelectedRowAsync();
                if(!TryGetSelectedPrinter(out string remoteAe, out string remoteIp, out int remotePort))
                        return;

                string localAe = callingAETitle;

                var (success, message) = await DicomEcho.RunEchoAsync(localAe, remoteAe, remoteIp, remotePort);

                if (success)
                    XtraMessageBox.Show(message, "DICOM Echo - Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    XtraMessageBox.Show(message, "DICOM Echo - Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch(Exception ex)
            {
                Log.Error(ex.Message);
            }
        }

        private void _btnAdd_Click(object sender, EventArgs e)
        {
            var newPrinter = new PrinterDicom()
            {
                Description = $"Printer {printerDicom.Printers.Count + 1}",
                Hostname = "127.0.0.1",
                AETitle = "PRINTER",
                Port = 104
            };
            printerDicom.Printers.Add(newPrinter);

            _gridPrinters.RefreshDataSource();

            int newRowHandle = _gridViewPrinters.GetRowHandle(printerDicom.Printers.Count - 1);
            _gridViewPrinters.FocusedRowHandle = newRowHandle;
            _gridViewPrinters.ShowEditor();
        }

        private void _btnDelete_Click(object sender, EventArgs e)
        {
            int rowHandle = _gridViewPrinters.FocusedRowHandle;
            if (rowHandle >= 0)
            {
                var printerToDelete = _gridViewPrinters.GetRow(rowHandle) as PrinterDicom;
                if (printerToDelete != null)
                {
                    var confirm = XtraMessageBox.Show($"Bạn có chắc muốn xóa máy in '{printerToDelete.Description}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (confirm == DialogResult.Yes)
                    {
                        printerDicom.Printers.Remove(printerToDelete);
                        _gridPrinters.RefreshDataSource();
                    }
                }
            }
        }

        private void _btnSave_Click(object sender, EventArgs e)
        {
            _gridViewPrinters.PostEditor();
            Save();
        }

        private void _btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _gridViewPrinters_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (!UseWaitCursor)
            {
                _btnECHO.Enabled = e.FocusedRowHandle >= 0;
                _btnDelete.Enabled = e.FocusedRowHandle >= 0;
            }
        }

        private void _gridViewPrinters_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            if (e.Column.FieldName == "Port")
            {
                if (int.TryParse(e.Value?.ToString(), out int port))
                {
                    if (port <= 0)
                    {
                        XtraMessageBox.Show("Port phải là số nguyên dương.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        _gridViewPrinters.SetRowCellValue(e.RowHandle, e.Column, 104);
                    }
                }
            }
        }

        private async Task RunEchoFromSelectedRowAsync()
        {
            try
            {
                if (!TryGetSelectedPrinter(out string remoteAe, out string remoteIp, out int remotePort))
                    return;

                string localAe = "MY";

                // Pre-check TCP để fail nhanh nếu không có gì lắng nghe
                if (!await IsTcpOpenAsync(remoteIp, remotePort, 2000))
                {
                    XtraMessageBox.Show(
                        $"Không kết nối được đến {remoteIp}:{remotePort}. Port có thể đang đóng hoặc firewall chặn.",
                        "DICOM Echo - Kết nối thất bại",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var cts = new CancellationTokenSource(millisecondsDelay: 5000);

                var client = DicomClientFactory.Create(remoteIp, remotePort, false, localAe, remoteAe);

                DicomCEchoResponse response = null;
                var echo = new DicomCEchoRequest();
                echo.OnResponseReceived += (req, resp) => response = resp;

                await client.AddRequestAsync(echo);
                await client.SendAsync(cts.Token);

                if (response == null)
                {
                    XtraMessageBox.Show(
                        "Không nhận được phản hồi C-ECHO từ máy in.",
                        "DICOM Echo - Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (response.Status == DicomStatus.Success)
                {
                    XtraMessageBox.Show(
                        "Kết nối DICOM thành công (C-ECHO OK).",
                        "DICOM Echo - Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    XtraMessageBox.Show(
                        $"Máy in trả về lỗi: {response.Status}",
                        "DICOM Echo - Cảnh báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (SocketException sex)
            {
                XtraMessageBox.Show(
                    $"Lỗi socket: {sex.Message}",
                    "DICOM Echo - Kết nối thất bại",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (DicomAssociationRejectedException rex)
            {
                XtraMessageBox.Show(
                    $"Association bị từ chối.\n\nChi tiết: {rex.Message}",
                    "DICOM Echo - Association bị từ chối",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (OperationCanceledException)
            {
                XtraMessageBox.Show(
                    "Hết thời gian chờ khi gửi C-ECHO.",
                    "DICOM Echo - Timeout",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    $"Lỗi không xác định.\n\nChi tiết: {ex.Message}",
                    "DICOM Echo - Ngoại lệ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private bool TryGetSelectedPrinter(out string remoteAe, out string remoteIp, out int remotePort)
        {
            remoteAe = string.Empty;
            remoteIp = string.Empty;
            remotePort = 0;
            var callingAETitle = _txCallingAETitle.Text;
            int rowHandle = _gridViewPrinters.FocusedRowHandle;
            if (rowHandle < 0)
            {
                XtraMessageBox.Show(
                    "Vui lòng chọn một máy in trong danh sách.",
                    "DICOM Echo - Chưa chọn dòng",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            remoteAe = _gridViewPrinters.GetRowCellValue(rowHandle, "AETitle")?.ToString()?.Trim();
            remoteIp = _gridViewPrinters.GetRowCellValue(rowHandle, "Hostname")?.ToString()?.Trim();
            var portObj = _gridViewPrinters.GetRowCellValue(rowHandle, "Port");

            if (string.IsNullOrWhiteSpace(remoteAe) ||
                string.IsNullOrWhiteSpace(remoteIp) ||
                string.IsNullOrWhiteSpace(callingAETitle) || 
                portObj == null ||
                !int.TryParse(portObj.ToString(), out remotePort) ||
                remotePort < 1 || remotePort > 65535)
            {
                XtraMessageBox.Show(
                    "Dữ liệu máy in chưa đầy đủ , thiếu AETitle hoặc Port không hợp lệ (1–65535).",
                    "DICOM Echo - Thiếu/Không hợp lệ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private static async Task<bool> IsTcpOpenAsync(string host, int port, int timeoutMs)
        {
            try
            {
                var client = new TcpClient();
                var task = client.ConnectAsync(host, port);
                var done = await Task.WhenAny(task, Task.Delay(timeoutMs));
                return done == task && client.Connected;
            }
            catch
            {
                return false;
            }
        }

        private void SetBusy(bool isBusy)
        {
            _btnECHO.Enabled = !isBusy && _gridViewPrinters.FocusedRowHandle >= 0;
            _btnDelete.Enabled = !isBusy && _gridViewPrinters.FocusedRowHandle >= 0;
            _btnSave.Enabled = !isBusy;
            _btnAdd.Enabled = !isBusy;
            UseWaitCursor = isBusy;
        }

        public void Save()
        {
            try
            {
                var callingAETitle = _txCallingAETitle.Text;
                if (string.IsNullOrWhiteSpace(callingAETitle))
                {
                    XtraMessageBox.Show(
                           "Chưa điền AETitle.\n" +
                           "Vui lòng kiểm tra lại trước khi lưu.",
                           "Cảnh báo",
                           MessageBoxButtons.OK,
                           MessageBoxIcon.Warning);
                    return;

                }
                printerDicom.CallingAETitle = callingAETitle;
                foreach (var printer in printerDicom.Printers)
                {
                    if (string.IsNullOrWhiteSpace(printer.Description)
                        || string.IsNullOrWhiteSpace(printer.Hostname)
                        || string.IsNullOrWhiteSpace(printer.AETitle)
                        || printer.Port <= 0)
                    {
                        XtraMessageBox.Show(
                            "Có máy in có thông tin chưa đầy đủ hoặc Port không hợp lệ hoặc chưa điền AETitle.\n" +
                            "Vui lòng kiểm tra lại trước khi lưu.",
                            "Cảnh báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }
                }

                var serializer = new XmlSerializer(typeof(PrinterDicomData));
                using (var stream = File.Create(_filePath))
                {
                    serializer.Serialize(stream, printerDicom);
                }

                XtraMessageBox.Show("Lưu cấu hình máy in thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }catch(Exception ex)
            {
                Log.Error(ex.Message);
            }
        }
    }
}
