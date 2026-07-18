using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using System;
using System.IO;
using System.Windows.Forms;

namespace STM.MedicalWorkstation
{
    public partial class FormPdfViewer : RibbonForm
    {
        private MemoryStream _pdfStream;
        private string _currentFileName = "Không rõ";

        public FormPdfViewer(byte[] pdfBytes, string fileName = "")
        {
            InitializeComponent();

            if (!string.IsNullOrEmpty(fileName))
            {
                _currentFileName = fileName;
            }

            this.WindowState = FormWindowState.Maximized;
            // this.Icon = Properties.Resources.AppIcon; // Nếu có icon

            LoadPdfByte(pdfBytes);
            SetupEvents();
            UpdateTitle();
        }

        /// <summary>
        /// Load PDF từ byte array
        /// </summary>
        private void LoadPdfByte(byte[] pdfBytes)
        {
            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                XtraMessageBox.Show(
                    "Dữ liệu PDF rỗng hoặc không hợp lệ!",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            try
            {
                _pdfStream = new MemoryStream(pdfBytes);
                pdfViewer1.LoadDocument(_pdfStream);

                // Thiết lập zoom mặc định
                pdfViewer1.ZoomMode = DevExpress.XtraPdfViewer.PdfZoomMode.FitToWidth;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    $"Lỗi khi tải PDF: {ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Thiết lập các sự kiện
        /// </summary>
        private void SetupEvents()
        {
        }

        /// <summary>
        /// Xử lý khi PDF load xong
        /// </summary>
        private void PdfViewer1_DocumentLoaded(object sender, EventArgs e)
        {
            UpdateTitle();
        }

        /// <summary>
        /// Xử lý khi đổi trang
        /// </summary>
        private void PdfViewer1_PageChanged(object sender, EventArgs e)
        {
            UpdateTitle();
        }

        /// <summary>
        /// Cập nhật tiêu đề form
        /// </summary>
        private void UpdateTitle()
        {
            
        }

        /// <summary>
        /// Dispose resources
        /// </summary>
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            try
            {
                _pdfStream?.Dispose();
                _pdfStream = null;
            }
            catch { }

            base.OnFormClosed(e);
        }

        /// <summary>
        /// Export PDF sang file (nếu cần)
        /// </summary>
        public bool ExportToFile(string filePath)
        {
            try
            {
                if (_pdfStream != null)
                {
                    _pdfStream.Position = 0;
                    using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                    {
                        _pdfStream.CopyTo(fs);
                    }
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    $"Lỗi khi xuất file: {ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
