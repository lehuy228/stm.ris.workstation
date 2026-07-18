using DevExpress.Utils.Layout;
using DevExpress.XtraEditors;
using Leadtools;
using Leadtools.Codecs;
using Leadtools.Controls;
using Leadtools.Dicom;
using Leadtools.Drawing;
using Leadtools.ImageProcessing.Color;
using Leadtools.ImageProcessing.Core;
using Serilog;
using STM.MedicalWorkstation.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace STM.MedicalWorkstation
{
    public partial class PrinterViewer : XtraUserControl
    {
        private readonly string _folderPath;
        private readonly int _thumbSize;
        private PrinterDicomData _printerDicom = new PrinterDicomData();
        private readonly List<string> _selectedImages = new List<string>();
        private PressedButton _pressed;
        private int _xLast;
        private int _yLast;
        private int _width;
        private int _level;
        private int _scale = 1;
        private RasterColor _startColor;
        RasterColor _endColor;
        private int _maxWidth, _minWidth, _maxLevel, _minLevel;
        private int _LUTSize, _highBit, _maxValue, _minValue, _freeHandIndex;
        private RasterColor[] _currentPalette = null;
        private string _patientName, _patientID, _patientDate;
        private int _countCell = 1;
        private bool _isGray = true;
        private bool _invertByCommand = true;
        private bool _inverted = true;
        private bool _orientation = false;

        private RasterPaletteWindowLevelFlags _flags;
        ImageCategory _imageCategory;

        public void LoadPrinters()
        {
            try
            {

                string exeDir = ConfigurationManager.AppSettings["PrintSetupPath"];
                var filePath = Path.Combine(exeDir, ConfigurationManager.AppSettings["PrinterSettingFile"] ?? "PrinterDicomSettings.xml");

                comboBoxDicomPrinters.DataSource = null;
                comboBoxDicomPrinters.Items.Clear();
                _printerDicom.Printers.Clear();

                if (!File.Exists(filePath))
                {
                    throw new FileNotFoundException("Không tìm thấy file cấu hình máy in:", filePath);
                }

                var serializer = new XmlSerializer(typeof(PrinterDicomData));
                using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    var data = (PrinterDicomData)serializer.Deserialize(fs);
                    _printerDicom = data ?? new PrinterDicomData();
                }

                if (_printerDicom.Printers != null && _printerDicom.Printers.Count > 0)
                {
                    comboBoxDicomPrinters.DisplayMember = nameof(PrinterDicom.Description);
                    comboBoxDicomPrinters.ValueMember = nameof(PrinterDicom.AETitle);
                    comboBoxDicomPrinters.DataSource = _printerDicom.Printers;
                    comboBoxDicomPrinters.SelectedIndex = 0;
                }
                else
                {
                    throw new InvalidOperationException("Danh sách máy in rỗng trong cấu hình.");
                }
            }
            catch (Exception ex)
            {
                Log.Error($"Lỗi nạp máy in{ex.Message}");
                XtraMessageBox.Show(this, ex.Message, "Lỗi nạp máy in", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public PrinterViewer(string folderPath)
        {
            InitializeComponent();
            _folderPath = folderPath;
            _thumbSize = Math.Max(60, flowLayoutPanelPreview.Width - 20);
            _pressed = PressedButton.None;
        }

        private void PrinterViewer_Load(object sender, EventArgs e)
        {
            try
            {
                LoadPrinters();
            LoadComboboxDefaults();
            LoadImages();

            var paperName = _tsmFilmSize.Text;
            FitTablePanelToContainer(_tablePanelView, _panelContainer, paperName, false);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Lỗi khởi tạo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadImages()
        {
            if (string.IsNullOrWhiteSpace(_folderPath) || !Directory.Exists(_folderPath))
                return;

            SafeClearControls(flowLayoutPanelPreview.Controls);

            var dcmFiles = Directory.GetFiles(_folderPath, "*.dcm", SearchOption.TopDirectoryOnly).ToList();

            if (dcmFiles.Count > 0)
            {

                using (var dataset = new DicomDataSet())
                {
                    dataset.Load(dcmFiles[0], DicomDataSetLoadFlags.None);

                    // Lấy tên bệnh nhân
                    _patientName = dataset.GetValue<string>(DicomTag.PatientName, string.Empty);

                    // Lấy ID bệnh nhân
                    _patientID = dataset.GetValue<string>(DicomTag.PatientID, string.Empty);

                    // Lấy ngày sinh bệnh nhân (format DICOM: YYYYMMDD)
                    _patientDate = dataset.GetValue<string>(DicomTag.PatientBirthDate, string.Empty);
                }
            }

            foreach (var file in dcmFiles)
            {
                try
                {

                    using (var codecs = new RasterCodecs())
                    {
                        // Load file DICOM thành RasterImage
                        RasterImage rasterImage = codecs.Load(file);


                        if (rasterImage != null)
                        {
                            //var cb = new CheckBox
                            //{
                            //    AutoSize = true,
                            //    Tag = file,
                            //    BackColor = Color.Black,
                            //    BackgroundImage = Leadtools.Drawing.RasterImageConverter.ConvertToImage(rasterImage, ConvertToImageOptions.None) as Bitmap,
                            //    BackgroundImageLayout = ImageLayout.Zoom,
                            //    CheckAlign = ContentAlignment.TopLeft,
                            //    Margin = new Padding(10, 10, 0, 10),
                            //    MinimumSize = new Size(_thumbSize, _thumbSize),
                            //    UseVisualStyleBackColor = false
                            //};

                            var pictureBox = new PictureBox
                            {
                                AutoSize = true,
                                Tag = file,
                                BackColor = Color.Black,
                                BackgroundImage = Leadtools.Drawing.RasterImageConverter.ConvertToImage(rasterImage, ConvertToImageOptions.None) as Bitmap,
                                BackgroundImageLayout = ImageLayout.Zoom,
                                //CheckAlign = ContentAlignment.TopLeft,
                                Margin = new Padding(10, 10, 0, 10),
                                MinimumSize = new Size(_thumbSize, _thumbSize),
                                //UseVisualStyleBackColor = false
                            };
                            pictureBox.DoubleClick += Thumbnail_DoubleClick;

                            flowLayoutPanelPreview.Controls.Add(pictureBox);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Error($"Lỗi đọc file {file}: {ex.Message}");
                }
            }
        }

        private void LoadComboboxDefaults()
        {
            SafeSelectIndex(comboBoxFilmOrientation, 0);
            SafeSelectIndex(comboBoxFilmDestination, 0);
            SafeSelectIndex(comboBoxBorderColor, 0);
            SafeSelectIndex(comboBoxDisplayFormat, 0);
            SafeSelectIndex(comboBoxEmptyImage, 0);
            SafeSelectIndex(comboBoxFilmSizeID, 0);
            SafeSelectIndex(comboBoxMagnificationType, 0);
            //SafeSelectIndex(comboBoxMediumType, 0);
            SafeSelectIndex(comboBoxSmoothingType, 0);
            SafeSelectIndex(comboBoxTrim, 0);
            if (comboBoxDicomPrinters.Items.Count > 0)
                comboBoxDicomPrinters.SelectedIndex = 0;
        }

        private static void SafeSelectIndex(System.Windows.Forms.ComboBox combo, int index)
        {
            if (combo.Items.Count > index && index >= 0)
                combo.SelectedIndex = index;
        }


        

        private void buttonCancel_Click(object sender, EventArgs e)
        {
        }


        private static void SafeClearControls(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                try
                {
                    if (c is PictureBox pb && pb.Image != null)
                    {
                        var img = pb.Image;
                        pb.Image = null;
                        img.Dispose();
                    }
                    if (c.BackgroundImage != null)
                    {
                        var bg = c.BackgroundImage;
                        c.BackgroundImage = null;
                        bg.Dispose();
                    }
                    c.Dispose();
                }
                catch { /* ignore */ }
            }
            controls.Clear();

        }

        private bool TryGetDisplayFormat(out int rows, out int columns)
        {
            rows = 0; columns = 0;
            var selected = comboBoxDisplayFormat.SelectedItem as string;
            if (string.IsNullOrEmpty(selected)) return false;


            // Expect: "STANDARD\\R,C"
            var parts = selected.Split('\\');
            if (parts.Length < 2) return false;
            var rc = parts[1].Split(',');
            if (rc.Length != 2) return false;


            int r, c;
            if (int.TryParse(rc[1], out r) && int.TryParse(rc[0], out c))
            {
                rows = r; columns = c; return true;
            }
            return false;
        }

        private void CreateFilmPanel(Panel filmPanel, TableLayoutPanel table, int columns, int rows)
        {
            //filmPanel.Size = new Size(splitContainerDICOM.Panel2.Width - 60, (int)(11.67 / 8.27 * (splitContainerDICOM.Panel2.Width - 60)));
            filmPanel.Margin = new Padding(20, 10, 10, 10);
            filmPanel.BackColor = Color.Black;

            int x = filmPanel.Width;
            int y = filmPanel.Height;

            table.BackColor = Color.FromArgb(1, 1, 1);
            table.CellBorderStyle = TableLayoutPanelCellBorderStyle.InsetDouble;
            table.ColumnCount = columns;
            table.RowCount = rows;


            table.ColumnStyles.Clear();
            for (int i = 0; i < columns; i++)
                table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / Math.Max(1, columns)));

            table.RowStyles.Clear();
            for (int i = 0; i < rows; i++)
                table.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / Math.Max(1, rows)));


            int edge = Math.Min((x - 6) / Math.Max(1, columns), (y - 20) / Math.Max(1, rows));
            table.Size = new Size(edge * columns, edge * rows);
            table.Location = new Point((x - table.Width) / 2, filmPanel.Height / 2 - table.Height / 2);


            filmPanel.Controls.Add(table);
            //flowLayoutPanelFilmEx.Controls.Add(filmPanel);
        }

        private void CreateLayoutPreviewPrint()
        {
            //SafeClearControls(flowLayoutPanelFilmEx.Controls);
            if (_selectedImages.Count == 0)
                return;


            int rows, columns;
            if (!TryGetDisplayFormat(out rows, out columns) || rows <= 0 || columns <= 0)
                return;


            int perFilm = rows * columns;
            int filmCount = (int)Math.Ceiling((decimal)_selectedImages.Count / perFilm);


            for (int n = 0; n < filmCount; n++)
            {
                var panelFilm = new Panel();
                var table = new TableLayoutPanel();
                CreateFilmPanel(panelFilm, table, columns, rows);


                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < columns; c++)
                    {
                        int idx = n * perFilm + r * columns + c;
                        if (idx >= _selectedImages.Count)
                            break;

                        try
                        {
                            using (var codecs = new RasterCodecs())
                            {
                                // Load file DICOM thành RasterImage
                                RasterImage rasterImage = codecs.Load(_selectedImages[idx]);

                                if (rasterImage != null)
                                {
                                    var pb = new PictureBox
                                    {
                                        Dock = DockStyle.Fill,
                                        SizeMode = PictureBoxSizeMode.Zoom, // tương đương Zoom
                                        Image = Leadtools.Drawing.RasterImageConverter.ConvertToImage(rasterImage, ConvertToImageOptions.None) as Bitmap
                                    };

                                    table.Controls.Add(pb, c, r);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            //Log.Error("Không thể khỏi tạo trang preview " + ex.Message);
                            var pb = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom };
                            table.Controls.Add(pb, c, r);
                        }
                    }
                }
            }
        }

        private void buttonPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedImages.Count == 0)
                {
                    XtraMessageBox.Show(this, "Vui lòng chọn ảnh để in.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

               

                int rows, columns;
                if (!TryGetDisplayFormat(out rows, out columns) || rows <= 0 || columns <= 0)
                {
                    XtraMessageBox.Show(this, "Định dạng khung phim không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                this.Cursor = Cursors.WaitCursor;
                PerformBasicPM();
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }


        private void buttonPreviewPrint_Click(object sender, EventArgs e)
        {
            CreateLayoutPreviewPrint();
        }

        

        private void CreateFilmBox(MyDicomPrintSCU printSCU)
        {
            DicomFilmBoxParameters filmBoxParameters = printSCU.GetDefaultFilmBoxParameters();

            if (printSCU.IsClassSupported(DicomPrintScuPrintManagementClassFlags.BasicAnnotationBoxSopClass))
            {
                filmBoxParameters.AnnotationDisplayFormatID = "SomeID";
            }

            if (comboBoxDisplayFormat.Text == "STANDARD\\1,2")
            {
                if (_orientation)
                {
                    comboBoxFilmOrientation.Text = "PORTRAIT";
                }
                else
                {
                    comboBoxFilmOrientation.Text = "LANDSCAPE";
                }
            }

            //Over here we can set some other film box parameters before creating the film box. 
            //To set these parameters we can access one or more of these properties: 
            filmBoxParameters.ImageDisplayFormat = comboBoxDisplayFormat.SelectedItem as string;
            filmBoxParameters.FilmOrientation = comboBoxFilmOrientation.SelectedItem as string;
            filmBoxParameters.FilmSizeID = comboBoxFilmSizeID.SelectedItem as string;
            //DicomFilmBoxParameters.ConfigurationInformation 
            //DicomFilmBoxParameters.AnnotationDisplayFormatID 
            filmBoxParameters.SmoothingType = comboBoxSmoothingType.SelectedItem as string;
            filmBoxParameters.BorderDensity = comboBoxBorderColor.SelectedItem as string;
            filmBoxParameters.EmptyImageDensity = comboBoxEmptyImage.SelectedItem as string;
            filmBoxParameters.Trim = comboBoxTrim.SelectedItem as string;
            //DicomFilmBoxParameters.RequestedResolutionID 
            //DicomFilmBoxParameters.MaxDensity 
            //DicomFilmBoxParameters.MinDensity 
            //DicomFilmBoxParameters.Illumination 
            //DicomFilmBoxParameters.ReflectedAmbientLight 
            filmBoxParameters.MagnificationType = comboBoxMagnificationType.SelectedItem as string;

            // Create a Film Box 
            printSCU.CreateFilmBox(filmBoxParameters, null);

        }
        void PerformBasicPM()
        {
            var selectedPrinter = comboBoxDicomPrinters.SelectedItem as PrinterDicom;
            if (selectedPrinter == null)
            {
                XtraMessageBox.Show(this, "Vui lòng chọn một máy in DICOM.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //It's assumed that support for medical communication is already unlocked 

            //Make sure to initialize the DICOM engine, this needs to be done only once  
            //In the whole application 
            DicomEngine.Startup();

            //Make sure to initialize the DICOM Communication engine, this needs to be done only once  
            //In the whole application 
            DicomNet.Startup();

            //The DicomPrintSCU is disposable, this is why we are using the "using" keyword 
            using (MyDicomPrintSCU printSCU = new MyDicomPrintSCU(null))
            {
                printSCU.SetTimeout(60);

                try
                {

                    // Establish the Association 
                    bool ret = printSCU.Associate(selectedPrinter.Hostname, selectedPrinter.Port, selectedPrinter.AETitle, selectedPrinter.AETitle,
                                         DicomPrintScuPrintManagementClassFlags.BasicGrayscalePmMetaSopClass |
                                         DicomPrintScuPrintManagementClassFlags.BasicColorPmMetaSopClass |
                                         DicomPrintScuPrintManagementClassFlags.BasicAnnotationBoxSopClass |
                                         DicomPrintScuPrintManagementClassFlags.BasicPrintImageOverlayBoxSopClass |
                                         DicomPrintScuPrintManagementClassFlags.PresentationLutSopClass |
                                         DicomPrintScuPrintManagementClassFlags.PrintJobSopClass |
                                         DicomPrintScuPrintManagementClassFlags.PrinterConfigurationRetrievalSopClass);
                    //The method will return false if the association was rejected, 
                    //if some other error occurred then an exception will be thrown 
                    if (ret == false)
                    {
                        DicomPrintScuAssociateRejectInformation associateRejectInfo = printSCU.GetAssociateRejectInformation();
                        if (associateRejectInfo != null)
                        {
                            StringBuilder msg = new StringBuilder();
                            msg.AppendFormat("Source = {0}, Reason = {1}", associateRejectInfo.Source, associateRejectInfo.Reason);
                            Console.WriteLine(msg.ToString());
                            return;
                        }
                    }

                    // Display some printer info 
                    GetPrinterInfo(printSCU);

                    // Display some printer configuration info 
                    GetPrinterConfigInfo(printSCU);

                    // Create a Film Session 
                    DicomFilmSessionParameters filmSessionParameters = printSCU.GetDefaultFilmSessionParameters();
                    filmSessionParameters.NumberOfCopies = (int)NumberOfCopies.Value;

                    //Over here we can set some other film session parameters before creating the film session. 
                    //To set these parameters we can access one or more of these properties: 
                    //DicomFilmSessionParameters.NumberOfCopies 
                    //DicomFilmSessionParameters.MemoryAllocation 
                    //DicomFilmSessionParameters.OwnerID 
                    //DicomFilmSessionParameters.PrintPriority 
                    filmSessionParameters.MediumType = comboBoxMediumType.SelectedItem as string;
                    filmSessionParameters.FilmDestination = comboBoxFilmDestination.SelectedItem as string;
                    //DicomFilmSessionParameters.FilmSessionLabel 

                    printSCU.CreateFilmSession(filmSessionParameters, true);
                    Console.WriteLine($"Film Session SOP Instance UID: {printSCU.GetFilmSessionInstanceUid()}");

                    // Update the Film Session to specify a "MED" Print Priority 
                    filmSessionParameters = printSCU.GetDefaultFilmSessionParameters();
                    filmSessionParameters.PrintPriority = "LOW";
                    printSCU.UpdateFilmSession(filmSessionParameters);

                    int rows, columns;
                    if (!TryGetDisplayFormat(out rows, out columns) || rows <= 0 || columns <= 0)
                    {
                        return;
                    }

                    if (comboBoxDisplayFormat.Text == "STANDARD\\1,1")
                    {
                        var maxPerFilm = rows * columns;
                        for (int n = 0; n < (int)Math.Ceiling((decimal)_selectedImages.Count / maxPerFilm); n++)
                        {
                            CreateFilmBox(printSCU);
                            for (int i = 0; i < maxPerFilm; i++)
                            {
                                int count = n * maxPerFilm + i;
                                if (count >= _selectedImages.Count)
                                {
                                    break;
                                }
                                SetImageBoxes(printSCU, _selectedImages[count], i + 1);
                            }
                        }
                    }
                    else
                    {
                        var maxPerFilm = rows * columns;
                        for (int n = 0; n < (int)Math.Ceiling((decimal)_selectedImages.Count / maxPerFilm); n++)
                        {
                            CreateFilmBox(printSCU);
                            for (int i = 0; i < maxPerFilm; i++)
                            {
                                int count = n * maxPerFilm + i;
                                if (count >= _selectedImages.Count)
                                {
                                    break;
                                }
                                SetImageBoxes(printSCU, _selectedImages[count], i + 1);
                            }
                        }
                    }


                    // Create a Presentation LUT 
                    if (printSCU.IsClassSupported(DicomPrintScuPrintManagementClassFlags.PresentationLutSopClass))
                    {
                        // Make sure that you have a valid presentation state dataset, 
                        // otherwise leave this code commented out 

                        /* 
                        using (DicomDataSet presentationLUTDataset = new DicomDataSet()) 
                        { 
                           //Load DICOM File 
                           presentationLUTDataset.Load(LeadtoolsExamples.Common.ImagesPath.Path + "plut_Pre.dcm", DicomDataSetLoadFlags.None); 
                           printSCU.CreatePresentationLUT(presentationLUTDataset, null); 

                           string presLUTInstanceUID = printSCU.GetPresentationLutInstanceUid(); 
                           if(presLUTInstanceUID != null) 
                           { 
                              Console.WriteLine($"Pres LUT SOP Instance UID: {presLUTInstanceUID}"); 
                              printSCU.UpdateFilmBox(null, presLUTInstanceUID); 
                           } 
                         } 
                         */
                    }

                    // Update the Annotation Boxes (if there are any)  
                    int annotationBoxCount = printSCU.GetAnnotationBoxesCount();
                    //for (int i = 0; i < annotationBoxCount; i++)
                    //{
                    //    printSCU.UpdateAnnotationBox(printSCU.GetAnnotationBoxInstanceUid(i), i + 1, "Some Text");
                    //}

                    if (annotationBoxCount > 0)
                    {
                        // Chỉ update cái đầu tiên (ví dụ góc trên bên trái)
                        string uid = printSCU.GetAnnotationBoxInstanceUid(0);
                        printSCU.UpdateAnnotationBox(uid, 1, $"BENH VIEN QUAN Y 120-{_patientID}-{_patientName}-{_patientDate}");
                    }

                    printSCU.FreeAnnotationBoxesInstanceUids(); // We don't need them any more 

                    // Print the Film Session (or the Film Box; there is no difference since we 
                    // have a single Film Box in the Film Session)  
                    printSCU.PrintFilmSession();
                    // We can also call this 
                    //PrintSCU.PrintFilmBox(); 

                    // Display some info about the Print Job 
                    if (printSCU.IsClassSupported(DicomPrintScuPrintManagementClassFlags.PrintJobSopClass))
                    {
                        GetPrintJobInfo(printSCU, printSCU.GetPrintJobInstanceUid());
                    }

                    // Delete the Film Box (anyway, it would be deleted when the Film Session 
                    // is deleted)  
                    printSCU.DeleteFilmBox();

                    // Delete the Film Session 
                    printSCU.DeleteFilmSession();

                    // We can also call printSCU.DeletePresentationLUT and printSCU.DeleteOverlayBox 
                    // to Delete the Presentation LUT and the Image Overlay Box  

                    MessageBox.Show("Operation completed successfully!", "Infomation", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                catch (DicomException ex)
                {
                    MessageBox.Show(string.Format("An error occurred, code: {0}", ex.Message), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                finally
                {
                    // Release the Association and close the connection 
                    printSCU.Release();
                }
            }
            DicomNet.Shutdown();
            DicomEngine.Shutdown();
        }



        private void GetPrinterInfo(DicomPrintScu printSCU)
        {
            // Query the Print SCP for the information 
            try
            {
                DicomPrinterInformation printerInfo = printSCU.GetPrinterInformation(null, true);
                StringBuilder msg = new StringBuilder();
                msg.AppendFormat("Printer Status: {0}{2}Printer Status Info: {1}", printerInfo.PrinterStatus, printerInfo.PrinterStatusInfo, Environment.NewLine);

                //Over here we can also investigate other printer information by accessing the following  
                //properties from the DicomPrinterInformation class: TimeOfLastCalibration, DateOfLastCalibration, 
                //SoftwareVersions, DeviceSerialNumber, ManufacturerModelName , Manufacturer, CreationDate, and CreationTime. 

                Console.WriteLine($"Printer Info: {msg.ToString()}");
            }
            catch (DicomException ex)
            {
                Console.WriteLine(string.Format("Failed to get printer information, Error code: {0}", ex.Code));
            }
        }

        private void GetPrinterConfigInfo(DicomPrintScu printSCU)
        {
            // Assume that the Association is already established 

            try
            {
                // Query the Print SCP for the printer configuration information 
                DicomDataSet printerConfiguration = printSCU.GetPrinterConfiguration();

                // We will display only the Printer Name and Memory Bit Depth 
                // in the first Item 

                DicomElement element = printerConfiguration.FindFirstElement(null, DicomTag.PrinterConfigurationSequence, false);
                if (element == null)
                    return;

                element = printerConfiguration.GetChildElement(element, true);
                if (element == null)
                    return;

                element = printerConfiguration.GetChildElement(element, true);
                if (element == null)
                    return;

                StringBuilder msg = new StringBuilder();
                msg.Append("Printer Name: ");

                DicomElement printerName = printerConfiguration.FindFirstElement(element, DicomTag.PrinterName, true);
                if (printerName != null)
                {
                    string name = printerConfiguration.GetStringValue(printerName, 0);
                    if (name != null)
                    {
                        msg.AppendFormat("{0}{1}", name, Environment.NewLine);
                    }
                    else
                    {
                        msg.AppendFormat("N/A{0}", Environment.NewLine);
                    }
                }

                msg.Append("Memory Bit Depth: ");

                DicomElement memoryBitDepth = printerConfiguration.FindFirstElement(element, DicomTag.MemoryBitDepth, true);
                if (memoryBitDepth != null)
                {
                    short[] value = printerConfiguration.GetShortValue(memoryBitDepth, 0, 1);
                    if (value.Length > 0)
                    {
                        msg.AppendFormat("{0}", value[0]);
                    }
                    else
                    {
                        msg.Append("N/A");
                    }
                }
                Console.WriteLine($"Printer Config Info: {msg.ToString()}");

            }
            catch (DicomException ex)
            {
                Console.WriteLine(string.Format("Failed to get Printer Configuration Info, Error code: {0}", ex.Code));
            }
        }

        private void GetPrintJobInfo(DicomPrintScu printSCU, string printJobInstanceUID)
        {
            // Query the Print SCP for the Print Job information 
            try
            {
                DicomPrintJobInformation printJobInfo = printSCU.GetPrintJobInformation(printJobInstanceUID, null);
                StringBuilder msg = new StringBuilder();

                msg.AppendFormat("Execution Status: {0}{2}Execution Status Info: {1}",
                   printJobInfo.ExecutionStatus,
                   printJobInfo.ExecutionStatusInfo,
                Environment.NewLine);

                Console.WriteLine($"Print Job Info: {msg.ToString()}");
            }
            catch (DicomException ex)
            {
                Console.WriteLine(string.Format("Failed to get Print Job information, Error code: {0}", ex.Code));
            }
        }


        //private void SetImageBoxes(MyDicomPrintSCU printSCU, string filePathImage, int i)
        //{
        //    DicomDataSet imageDataset = new DicomDataSet();
        //    imageDataset.Load(filePathImage, DicomDataSetLoadFlags.LoadAndClose);
        //    // Update the Image Box. Since the Image Display Format of the Film Box was 
        //    // set to "STANDARD\1,1", then we are supposed to have one Image Box created 
        //    // by the Print SCP. 

        //    foreach (Control ctrl in _tablePanelView.Controls)
        //    {
        //        var panel = ctrl as Panel;
        //        var imageViewer = panel.Controls[0] as Leadtools.Controls.ImageViewer;
        //        if (imageViewer != null && imageViewer.Image != null)
        //        {
        //            if (((dynamic)imageViewer.Tag).Path == filePathImage)
        //            {
        //                DicomElement photoElement = imageDataset.FindFirstElement(null, DicomTag.PhotometricInterpretation, true);
        //                string photoType = imageDataset.GetValue<string>(photoElement, "");

        //                // Map sang enum của Leadtools
        //                DicomImagePhotometricInterpretationType photoInterpretation = DicomImagePhotometricInterpretationType.Monochrome2;
        //                RasterByteOrder byteOrder = RasterByteOrder.Gray;

        //                if (!string.IsNullOrEmpty(photoType))
        //                {
        //                    switch (photoType.ToUpperInvariant())
        //                    {
        //                        case "RGB":
        //                            photoInterpretation = DicomImagePhotometricInterpretationType.Rgb;
        //                            byteOrder = RasterByteOrder.Rgb;
        //                            break;

        //                        case "YBR_FULL":
        //                            photoInterpretation = DicomImagePhotometricInterpretationType.YbrFull;
        //                            byteOrder = RasterByteOrder.Rgb;
        //                            break;

        //                        case "MONOCHROME1":
        //                            photoInterpretation = DicomImagePhotometricInterpretationType.Monochrome1;
        //                            byteOrder = RasterByteOrder.Gray;
        //                            break;

        //                        case "MONOCHROME2":
        //                            photoInterpretation = DicomImagePhotometricInterpretationType.Monochrome2;
        //                            byteOrder = RasterByteOrder.Gray;
        //                            break;
        //                    }
        //                }

        //                var pixelData = imageDataset.FindFirstElement(null, DicomTag.PixelData, true);
        //                var raster = CropVisibleRegion(imageViewer, panel);
        //                // Gán ảnh vào DICOM dataset
        //                imageDataset.SetImages(
        //                    pixelData,
        //                    raster,
        //                    DicomImageCompressionType.None, // hoặc JPEG, RLE...
        //                    photoInterpretation,
        //                    raster.BitsPerPixel,
        //                    0,
        //                    DicomSetImageFlags.None
        //                );
        //                break;
        //            }


        //        }
        //    }
           

        //    if (printSCU.GetImageBoxesCount() > 0)
        //    {
        //        Console.WriteLine($"Image Box SOP Instance UID: {printSCU.GetImageBoxInstanceUid(i - 1)}");


        //        DicomImageBoxParameters imageBoxParameters = printSCU.GetDefaultImageBoxParameters();
        //        imageBoxParameters.ImagePosition = i;

        //        //Over here we can set some other image box parameters before updating the image box. 
        //        //To set these parameters we can access one or more of these properties: 
        //        //DicomImageBoxParameters.MinDensity 
        //        //DicomImageBoxParameters.MaxDensity 
        //        //DicomImageBoxParameters.RequestedImageSize 
        //        //DicomImageBoxParameters.Polarity 
        //        //DicomImageBoxParameters.MagnificationType 
        //        //DicomImageBoxParameters.SmoothingType 
        //        //DicomImageBoxParameters.ConfigurationInformation 
        //        //DicomImageBoxParameters.RequestedDecimateCropBehavior 

        //        printSCU.UpdateImageBox(printSCU.GetImageBoxInstanceUid(i - 1),
        //                                imageDataset,
        //                                0,
        //                                imageBoxParameters,
        //                                null,
        //                                null);
        //    }
        //}

        private void SetImageBoxes(MyDicomPrintSCU printSCU, string filePathImage, int i)
        {
            if (_selectedPanel != null && _selectedPanel.Controls.Count > 0)
            {
                var imageViewer = _selectedPanel.Controls[0] as Leadtools.Controls.ImageViewer;
                if (imageViewer != null && imageViewer.Image != null)
                {


                    ShowCroppedImage(imageViewer, _selectedPanel);
                }
            }
            // Load file DICOM
            DicomDataSet imageDataset = new DicomDataSet();
            imageDataset.Load(filePathImage, DicomDataSetLoadFlags.LoadAndClose);

            // Tìm Pixel Data element
            DicomElement pixelElement = imageDataset.FindFirstElement(null, DicomTag.PixelData, true);

            // Lấy PhotometricInterpretation gốc
            DicomElement photoElement = imageDataset.FindFirstElement(null, DicomTag.PhotometricInterpretation, true);
            string photoType = imageDataset.GetValue<string>(photoElement, "");


            // Map sang enum của Leadtools
            DicomImagePhotometricInterpretationType photoInterpretation = DicomImagePhotometricInterpretationType.Monochrome2;
            RasterByteOrder byteOrder = RasterByteOrder.Gray;

            if (!string.IsNullOrEmpty(photoType))
            {
                switch (photoType.ToUpperInvariant())
                {
                    case "RGB":
                        photoInterpretation = DicomImagePhotometricInterpretationType.Rgb;
                        byteOrder = RasterByteOrder.Rgb;
                        break;

                    case "YBR_FULL":
                        photoInterpretation = DicomImagePhotometricInterpretationType.YbrFull;
                        byteOrder = RasterByteOrder.Rgb;
                        break;

                    case "MONOCHROME1":
                        photoInterpretation = DicomImagePhotometricInterpretationType.Monochrome1;
                        byteOrder = RasterByteOrder.Gray;
                        break;

                    case "MONOCHROME2":
                        photoInterpretation = DicomImagePhotometricInterpretationType.Monochrome2;
                        byteOrder = RasterByteOrder.Gray;
                        break;
                }
            }

            foreach (Control ctrl in _tablePanelView.Controls)
            {
                var panel = ctrl as Panel;
                var imageViewer = panel.Controls[0] as Leadtools.Controls.ImageViewer;
                if (imageViewer != null && imageViewer.Image != null)
                {
                    if (((dynamic)imageViewer.Tag).Path == filePathImage)
                    {
                        var pixelData = imageDataset.FindFirstElement(null, DicomTag.PixelData, true);
                        var raster = CropVisibleRegion(imageViewer, panel);

                        if (comboBoxDisplayFormat.Text == "STANDARD\\1,2")
                        {
                            raster.RotateViewPerspective(90);
                        }
                        // Gán ảnh vào DICOM dataset
                        imageDataset.SetImages(
                            pixelData,
                            raster,
                            DicomImageCompressionType.None, // hoặc JPEG, RLE...
                            photoInterpretation,
                            raster.BitsPerPixel,
                            0,
                            DicomSetImageFlags.None
                        );
                        break;
                    }


                }
            }

            //// Lấy RasterImage từ dataset
            //RasterImage rasterImage = imageDataset.GetImage(
            //    pixelElement,
            //    0, // frame index (0 = first frame)
            //    0, // bitsPerPixel = 0 để lấy mặc định
            //    byteOrder,
            //    DicomGetImageFlags.None
            //);

            //// Nếu ảnh đang ở portrait thì xoay sang landscape
            //if (rasterImage.ImageHeight > rasterImage.ImageWidth)
            //{
            //    rasterImage.RotateViewPerspective(90);
            //}

            //// Ghi ảnh đã xoay trở lại dataset với đúng photometric gốc
            //imageDataset.SetImage(
            //    pixelElement,
            //    rasterImage,
            //    DicomImageCompressionType.None,
            //    photoInterpretation, // Giữ nguyên loại màu
            //    rasterImage.BitsPerPixel,
            //    0,
            //    DicomSetImageFlags.None
            //);


            // Cập nhật vào Image Box của Print SCP
            if (printSCU.GetImageBoxesCount() > 0)
            {
                Console.WriteLine($"Image Box SOP Instance UID: {printSCU.GetImageBoxInstanceUid(i - 1)}");

                DicomImageBoxParameters imageBoxParameters = printSCU.GetDefaultImageBoxParameters();
                imageBoxParameters.ImagePosition = i;

                printSCU.UpdateImageBox(
                    printSCU.GetImageBoxInstanceUid(i - 1),
                    imageDataset,
                    0,
                    imageBoxParameters,
                    null,
                    null
                );
            }
        }

     


        private Bitmap RasterImageToBitmap(RasterImage rasterImage)
        {
            if (rasterImage == null) return null;
            return Leadtools.Drawing.RasterImageConverter.ConvertToImage(rasterImage, ConvertToImageOptions.None) as Bitmap;
        }


        private void ShowCroppedImage(ImageViewer imageViewer, Panel panel)
        {
            // Crop theo vùng hiển thị
            var cropped = CropVisibleRegion(imageViewer, panel);
            if (cropped == null) return;

            // Convert sang Bitmap
            Bitmap bmp = RasterImageToBitmap(cropped);

            // Tạo form mới
            Form frm = new Form();
            frm.Text = "Cropped Image Preview";
            frm.StartPosition = FormStartPosition.CenterScreen;
            frm.Size = new Size(800, 600);

            // Tạo PictureBox
            PictureBox pb = new PictureBox();
            pb.Dock = DockStyle.Fill;
            pb.SizeMode = PictureBoxSizeMode.Zoom; // cho dễ nhìn
            pb.Image = bmp;

            // Add vào form
            frm.Controls.Add(pb);

            // Show form
            frm.ShowDialog();
        }


        private RasterImage CropVisibleRegion(ImageViewer imageViewer, Panel panel)
        {
            if (imageViewer.Image == null)
                return null;

            // Zoom hiện tại (ví dụ 150% -> 1.5)
            double zoomFactor = ((dynamic)imageViewer.Tag).BaseZoom * ((dynamic)imageViewer.Tag).Scale;

            // Offset khi scroll (pixel trong ảnh đã zoom)
            int scrollX = imageViewer.ScrollOffset.X;
            int scrollY = imageViewer.ScrollOffset.Y;

            // Kích thước panel hiển thị
            int panelWidth = panel.Width;
            int panelHeight = panel.Height;

            // Lấy kích thước ảnh gốc
            int imgWidth = imageViewer.Image.ImageWidth;
            int imgHeight = imageViewer.Image.ImageHeight;

            // Tính kích thước ảnh sau khi zoom
            int zoomedWidth = (int)(imgWidth * zoomFactor);
            int zoomedHeight = (int)(imgHeight * zoomFactor);

            // ========== TÍNH TOẠ ĐỘ (X,Y) TRÊN ẢNH GỐC ==========

            int x, y, w, h;

            if (zoomedWidth > panelWidth || zoomedHeight > panelHeight)
            {
                // Ảnh to hơn panel → có scroll
                x = (int)(scrollX / zoomFactor);
                y = (int)(scrollY / zoomFactor);

                w = (int)(panelWidth / zoomFactor);
                h = (int)(panelHeight / zoomFactor);
            }
            else
            {
                // Ảnh nhỏ hơn panel → căn giữa, không scroll
                // Góc trên-trái panel có thể nằm ngoài ảnh
                int offsetX = Math.Max((panelWidth - zoomedWidth) / 2, 0);
                int offsetY = Math.Max((panelHeight - zoomedHeight) / 2, 0);

                // Vì ảnh nhỏ hơn panel → toàn bộ ảnh được hiển thị
                x = 0;
                y = 0;
                w = imgWidth;
                h = imgHeight;
            }

            // Đảm bảo không vượt quá biên ảnh gốc
            if (x < 0) x = 0;
            if (y < 0) y = 0;
            if (x + w > imgWidth) w = imgWidth - x;
            if (y + h > imgHeight) h = imgHeight - y;

            // Crop từ ảnh gốc
            return imageViewer.Image.Clone(new LeadRect(x, y, w, h));
        }

        private void buttonEcho_Click(object sender, EventArgs e)
        {

            var selectedPrinter = comboBoxDicomPrinters.SelectedItem as PrinterDicom;
            if (selectedPrinter == null)
            {
                XtraMessageBox.Show(this, "Vui lòng chọn một máy in DICOM.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedPrinter != null)
            {
                string host = selectedPrinter.Hostname;
                Ping ping = new Ping();
                PingReply pingReply = ping.Send(host);
                if (pingReply.Status == IPStatus.Success)
                {
                    MessageBox.Show(this, "Hostname/IP Address verified successfully.", "Verification", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                else if (pingReply.Status == IPStatus.TimedOut)
                {
                    MessageBox.Show(this, "Ping request timed out.", "Verification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(this, $"Ping failed with status: {pingReply.Status}", "Verification", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public  (double width, double height) GetPaperRatio(string text)
        {
            text = text.Trim().ToUpper();

            switch (text)
            {
                case "8INX10IN": return (8, 10);
                case "8_5INX11IN": return (8.5, 11);
                case "10INX12IN": return (10, 12);
                case "10INX14IN": return (10, 14);
                case "11INX14IN": return (11, 14);
                case "11INX17IN": return (11, 17);
                case "14INX14IN": return (14, 14);
                case "14INX17IN": return (14, 17);

                case "24CMX24CM": return (24, 24);      
                case "24CMX30CM": return (24, 30);       

                case "A4": return (210, 297);            
                case "A3": return (297, 420);            

                default:
                    throw new ArgumentException($"Unknown paper size: {text}");
            }
        }

        public  void FitTablePanelToContainer(
             TablePanel tablePanel,
             PanelControl container,
             string paperName,
             bool landscape = false)
        {
            tablePanel.Columns.Clear();
            tablePanel.Rows.Clear();

            if(_countCell == 1)
            {
                tablePanel.Columns.Add(new TablePanelColumn(TablePanelEntityStyle.Relative, 100));
                tablePanel.Rows.Add(new TablePanelRow(TablePanelEntityStyle.Relative, 100));
            }
            else
            {
                tablePanel.Columns.Add(new TablePanelColumn(TablePanelEntityStyle.Relative, 50));
                tablePanel.Columns.Add(new TablePanelColumn(TablePanelEntityStyle.Relative, 50));
                tablePanel.Rows.Add(new TablePanelRow(TablePanelEntityStyle.Relative, 100));
            }
            //// 1. Lấy tỷ lệ khổ giấy
            var (wRatio, hRatio) = GetPaperRatio(paperName);

            // Nếu xoay ngang thì đảo tỷ lệ
            if (landscape)
            {
                var tmp = wRatio;
                wRatio = hRatio;
                hRatio = tmp;
            }

            // 2. Tính vùng khả dụng bên trong container (trừ padding)
            int availWidth = container.Width - container.Padding.Left - container.Padding.Right;
            int availHeight = container.Height - container.Padding.Top - container.Padding.Bottom;

            if (availWidth <= 0 || availHeight <= 0)
                return; // tránh lỗi chia cho 0

            // 3. Tính aspect ratio (rộng/cao)
            double paperAspect = wRatio / hRatio;
            double availAspect = (double)availWidth / availHeight;

            int newWidth, newHeight;

            // 4. Quyết định scale theo cạnh nào
            if (availAspect > paperAspect)
            {
                // container quá rộng -> fit theo chiều cao
                newHeight = availHeight;
                newWidth = (int)(newHeight * paperAspect);
            }
            else
            {
                // container quá cao -> fit theo chiều rộng
                newWidth = availWidth;
                newHeight = (int)(newWidth / paperAspect);
            }

            // 5. Cập nhật kích thước và căn giữa (có padding)
            tablePanel.Size = new Size(newWidth, newHeight);
            tablePanel.Location = new Point(
                container.Padding.Left + (availWidth - newWidth) / 2,
                container.Padding.Top + (availHeight - newHeight) / 2
            );
        }

        private void _tsmLayout11_Click(object sender, EventArgs e)
        {

            comboBoxDisplayFormat.Text = "STANDARD\\1,1";
            var paperName = _tsmFilmSize.Text;
            _countCell = 1;
            FitTablePanelToContainer(_tablePanelView, _panelContainer,paperName, false);
            _orientation = false;
            comboBoxFilmOrientation.Text = "PORTRAIT";
        }

        private void _tsmLayout12_Click(object sender, EventArgs e)
        {
            comboBoxDisplayFormat.Text = "STANDARD\\1,2";
            _countCell = 2;
            var paperName = _tsmFilmSize.Text;
            FitTablePanelToContainer(_tablePanelView, _panelContainer, paperName, true);
            _orientation = true;
            comboBoxFilmOrientation.Text = "LANDSCAPE";
        }

        private void _tsmLandscape_Click(object sender, EventArgs e)
        {
            var paperName = _tsmFilmSize.Text;
            FitTablePanelToContainer(_tablePanelView, _panelContainer, paperName, true);
            _orientation = true;
            comboBoxFilmOrientation.Text = "LANDSCAPE";
        }

        private void _tsmPortrait_Click(object sender, EventArgs e)
        {
            var paperName = _tsmFilmSize.Text;
            FitTablePanelToContainer(_tablePanelView, _panelContainer, paperName, false);
            _orientation = false;
            comboBoxFilmOrientation.Text = "PORTRAIT";
        }

        private void _stmRotateRight90_ButtonClick(object sender, EventArgs e)
        {
            //var paperName = _tsmFilmSize.Text;
            //FitTablePanelToContainer(_tablePanelView, _panelContainer, paperName, false);
        }

        private void _tsmRotate_90_Click(object sender, EventArgs e)
        {
            if (_selectedPanel != null && _selectedPanel.Controls.Count > 0)
            {
                var imageViewer = _selectedPanel.Controls[0] as Leadtools.Controls.ImageViewer;
                if (imageViewer != null && imageViewer.Image != null)
                {
                    new Leadtools.ImageProcessing.RotateCommand(-9000, Leadtools.ImageProcessing.RotateCommandFlags.Resize, RasterColor.Black).Run(imageViewer.Image);
                }
            }
        }

        private void _tsmRotate90_Click(object sender, EventArgs e)
        {
            if (_selectedPanel != null && _selectedPanel.Controls.Count > 0)
            {
                var imageViewer = _selectedPanel.Controls[0] as Leadtools.Controls.ImageViewer;
                if (imageViewer != null && imageViewer.Image != null)
                {
                    new Leadtools.ImageProcessing.RotateCommand(9000, Leadtools.ImageProcessing.RotateCommandFlags.Resize, RasterColor.Black).Run(imageViewer.Image);
                }
            }
        }

        

        private void _tsmFilmSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBoxFilmSizeID.Text = _tsmFilmSize.Text;
        }

        private void _trackbarZoom_ValueChanged(object sender, EventArgs e)
        {
            if (_selectedPanel != null && _selectedPanel.Controls.Count > 0)
            {
                var imageViewer = _selectedPanel.Controls[0] as Leadtools.Controls.ImageViewer;
                if (imageViewer != null && imageViewer.Image != null)
                {
                    double scale = (double)((dynamic)imageViewer.Tag).Scale;
                    double zoomFactor = _trackbarZoom.Value / 100.0;

                    // Áp dụng zoom mới
                    imageViewer.Zoom(ControlSizeMode.None, scale * zoomFactor, LeadPoint.Empty);
                    imageViewer.Tag = new { Path = ((dynamic)imageViewer.Tag).Path, Scale = ((dynamic)imageViewer.Tag).Scale, BaseZoom = zoomFactor, Contrast = ((dynamic)imageViewer.Tag).Contrast };
                    imageViewer.Refresh();
                }
            }
        }
        private void CheckValue(ref int value, int max, int min)
        {
            if (value > max)
                value = max;
            if (value < min)
                value = min;
        }

        private Panel _selectedPanel; // giữ panel đang chọn

        private void Thumbnail_DoubleClick(object sender, EventArgs e)
        {
            var thumb = sender as PictureBox;
            if (thumb == null) return;

            var image = thumb.BackgroundImage;

            // Nếu đã chọn cell → thay ảnh
            if (_selectedPanel != null && _selectedPanel.Controls.Count > 0)
            {
                var imageViewer = _selectedPanel.Controls[0] as ImageViewer;
                if (imageViewer != null)
                {
                    int index = _selectedImages.FindIndex(x => x == ((dynamic)imageViewer.Tag).Path);
                    using (var codecs = new RasterCodecs())
                        imageViewer.Image = codecs.Load(thumb.Tag.ToString());
                    if (index >= 0)
                    {
                        // Thay thế tại vị trí tìm thấy
                        _selectedImages[index] = thumb.Tag.ToString();
                    }
                    else
                    {
                        // Không tìm thấy thì thêm mới
                        _selectedImages.Add(thumb.Tag.ToString());
                    }
                    int panelW = _selectedPanel.ClientSize.Width;
                    int panelH = _selectedPanel.ClientSize.Height;
                    int imgW = imageViewer.Image.ImageWidth;
                    int imgH = imageViewer.Image.ImageHeight;

                    float scaleX = (float)panelW / imgW;
                    float scaleY = (float)panelH / imgH;
                    float scale = Math.Min(scaleX, scaleY);
                    imageViewer.Tag = new { Path = thumb.Tag.ToString(), Scale = scale, BaseZoom = 1 , Contrast = 0};
                    _trackbarZoom.Value = (int)(((dynamic)imageViewer.Tag).BaseZoom * 100);
                    return; // kết thúc, không thêm mới
                }
            }

            // Nếu chưa chọn thì thêm mới vào cell trống
            bool placed = false;
            for (int row = 0; row < _tablePanelView.Rows.Count && !placed; row++)
            {
                for (int col = 0; col < _tablePanelView.Columns.Count && !placed; col++)
                {
                    bool cellOccupied = _tablePanelView.Controls.Cast<Control>()
                        .Any(c => _tablePanelView.GetRow(c) == row && _tablePanelView.GetColumn(c) == col);

                    if (!cellOccupied)
                    {
                        AddPictureBoxToCell(thumb.Tag.ToString(), row, col);
                        placed = true;
                    }
                }
            }

            if (!placed)
            {
                MessageBox.Show("Tất cả các ô đã có ảnh!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void AddPictureBoxToCell(string imagePath, int row, int col)
        {
            try
            {
                var panel = new Panel
                {
                    Dock = DockStyle.Fill,
                    BackColor = Color.Black,
                    Padding = new Padding(2)
                };
                _tablePanelView.Controls.Add(panel);
                _tablePanelView.SetRow(panel, row);
                _tablePanelView.SetColumn(panel, col);

                ImageViewer _imageViewer = new ImageViewer();
                //_imageViewer.Dock = DockStyle.Fill; 


                using (var codecs = new RasterCodecs())
                    _imageViewer.Image = codecs.Load(imagePath);

                int panelW = panel.ClientSize.Width;
                int panelH = panel.ClientSize.Height;
                int imgW = _imageViewer.Image.ImageWidth;
                int imgH = _imageViewer.Image.ImageHeight;

                float scaleX = (float)panelW / imgW;
                float scaleY = (float)panelH / imgH;
                float scale = Math.Min(scaleX, scaleY);

                //_imageViewer.Tag = imagePath;
                _imageViewer.Tag = new { Path = imagePath, Scale = scale, BaseZoom =1.0 , Contrast = 0};
                _imageViewer.Zoom(ControlSizeMode.None, scale, LeadPoint.Empty);
                _imageViewer.ScrollMode = ControlScrollMode.Hidden;
                _imageViewer.ImageHorizontalAlignment = ControlAlignment.Center; // NEW
                _imageViewer.ImageVerticalAlignment = ControlAlignment.Center;   
                _imageViewer.DefaultInteractiveMode = new ImageViewerPanZoomInteractiveMode();
                _imageViewer.ResizeOnTransform = true;
                _imageViewer.ViewVerticalAlignment = ControlAlignment.Center;
                _imageViewer.ViewHorizontalAlignment = ControlAlignment.Center;

                _imageViewer.Dock = DockStyle.Fill;

                int index = _selectedImages.FindIndex(x => x == ((dynamic)_imageViewer.Tag).Path);
                if (index >= 0)
                {
                    // Thay thế tại vị trí tìm thấy
                    _selectedImages[index] = imagePath;
                }
                else
                {
                    // Không tìm thấy thì thêm mới
                    _selectedImages.Add(imagePath);
                }

                panel.Controls.Add(_imageViewer);
                _imageViewer.MouseClick += (s, e) =>
                {
                    if (e.Button == MouseButtons.Left)
                    {
                        SelectPanel(panel);
                    }
                };
                //_imageViewer.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Viewer_MouseUp);
                //_imageViewer.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Viewer_MouseDown);
                //_imageViewer.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Viewer_MouseMove);
                //_imageViewer.MouseWheel += new System.Windows.Forms.MouseEventHandler(this.Viewer_MouseWheel);



            }
            catch(Exception ex)
            {

            }
        }

        private void SelectPanel(Panel panel)
        {
            try
            {
                // Nếu click lại vào panel đã chọn → bỏ chọn
                if (_selectedPanel == panel)
                {
                    _selectedPanel.BackColor = Color.Black;
                    _selectedPanel = null;
                    return;
                }

                // Bỏ highlight panel cũ
                if (_selectedPanel != null)
                {
                    _selectedPanel.BackColor = Color.Black;
                }


                _selectedPanel = panel;
                _selectedPanel.BackColor = Color.LimeGreen;


                if (_selectedPanel != null && _selectedPanel.Controls.Count > 0)
                {
                    var imageViewer = _selectedPanel.Controls[0] as Leadtools.Controls.ImageViewer;
                    if (imageViewer != null && imageViewer.Image != null)
                    {
                        //int minPixel = imageViewer.Image.MinValue; // 57
                        //int maxPixel = imageViewer.Image.MaxValue; // 3766

                        //_trackbarWindowLevel.Properties.Minimum = minPixel;
                        //_trackbarWindowLevel.Properties.Maximum = maxPixel;

                        _trackbarZoom.Value = (int)(((dynamic)imageViewer.Tag).BaseZoom * 100);
                        _trackbarWindowLevel.Value = (int)(((dynamic)imageViewer.Tag).Contrast);
                    }
                }
            }
            catch(Exception ex) { }

        }

        private void _tsmWindowLevel_Click(object sender, EventArgs e)
        {
            _panelWindowLevel.Visible = !_panelWindowLevel.Visible;
            _panelZoom.Visible = false;
        }

        private void _tsmZoom_Click(object sender, EventArgs e)
        {

            _panelZoom.Visible = !_panelZoom.Visible;
            _panelWindowLevel.Visible = false;
        }

        private void _btnResetContrast_Click(object sender, EventArgs e)
        {
            _trackbarWindowLevel.Value = 0;
        }


        private void _trackbarWindowLevel_ValueChanged(object sender, EventArgs e)
        {
            if (_selectedPanel != null && _selectedPanel.Controls.Count > 0)
            {
                var imageViewer = _selectedPanel.Controls[0] as Leadtools.Controls.ImageViewer;
                if (imageViewer?.Image == null) return;

                int _lastContrast = ((dynamic)imageViewer.Tag).Contrast;
                if (_lastContrast != 0)
                {
                    ChangeContrastCommand command1 = new ChangeContrastCommand(0 - _lastContrast);

                    if (imageViewer.Floater == null)
                        command1.Run(imageViewer.Image);
                    else
                        command1.Run(imageViewer.Floater);

                    // Cập nhật giá trị contrast cuối cùng
                   
                }

                    ChangeContrastCommand command = new ChangeContrastCommand(_trackbarWindowLevel.Value);

                    if (imageViewer.Floater == null)
                        command.Run(imageViewer.Image);
                    else
                        command.Run(imageViewer.Floater);

                    // Cập nhật giá trị contrast cuối cùng
                    imageViewer.Tag = new { Path = ((dynamic)imageViewer.Tag).Path, Scale = ((dynamic)imageViewer.Tag).Scale, BaseZoom = ((dynamic)imageViewer.Tag).BaseZoom, Contrast = _trackbarWindowLevel.Value };

            }
        }




        public void Viewer_MouseDown(object sender, MouseEventArgs e)
        {
            try
            {
                var _viewer = sender as ImageViewer;
                if (_viewer == null) return;

                this.Width = 600;
                this.Height = 600;

                if (_viewer.Image.GrayscaleMode != RasterGrayscaleMode.None)
                {
                    switch (_viewer.Image.BitsPerPixel)
                    {
                        case 8:
                            _currentPalette = _viewer.Image.GetPalette();
                            _LUTSize = 256;
                            _minValue = 0;
                            _maxValue = 255;
                            _imageCategory = ImageCategory.GrayScale_8_12_16_BPP;
                            _isGray = true;
                            break;
                        case 12:
                        case 16:
                            _viewer.Image.UseLookupTable = true;
                            _currentPalette = _viewer.Image.GetLookupTable();
                            _highBit = _viewer.Image.HighBit;
                            if (_highBit == -1)
                                _highBit = _viewer.Image.BitsPerPixel - 1;
                            if (_currentPalette == null)
                            {
                                _LUTSize = (int)Math.Pow(2, _highBit + 1);
                                _maxValue = (_viewer.Image.Signed) ? _LUTSize / 2 - 1 : _LUTSize - 1;
                                _minValue = (_viewer.Image.Signed) ? -_LUTSize / 2 : 0;
                            }
                            else
                            {
                                _LUTSize = _currentPalette.Length;
                                MinMaxValuesCommand minMaxValueCmd = new MinMaxValuesCommand();
                                minMaxValueCmd.Run(_viewer.Image);
                                _maxValue = minMaxValueCmd.MaximumValue;
                                _minValue = minMaxValueCmd.MinimumValue;
                            }
                            _imageCategory = ImageCategory.GrayScale_8_12_16_BPP;
                            _isGray = true;
                            break;
                        case 1:
                            _imageCategory = ImageCategory.OneBitImage;
                            _isGray = false;
                            break;
                    }
                }
                else
                {
                    _imageCategory = ImageCategory.ColoredImage;
                    _isGray = false;
                }
                if (_viewer.Image.Signed)
                    _flags |= RasterPaletteWindowLevelFlags.Signed;

                _maxWidth = (int)Math.Pow(2, _viewer.Image.BitsPerPixel) - 1;
                _minWidth = 1;
                _maxLevel = (int)Math.Pow(2, _viewer.Image.BitsPerPixel) - 1;
                _minLevel = (int)Math.Pow(2, _viewer.Image.BitsPerPixel) * -1 + 1;
                _scale = ((_maxValue - _minValue) / 1000 > 0) ? (_maxValue - _minValue) / 1000 : 1;

                //if (_isGray)
                //{
                //    if (_currentPalette == null)
                //        createPalette();

                //    if (_viewer.Image.Signed)
                //        getWindowLevelForSigned(_currentPalette);
                //    else
                //        getWindowLevelForUnSigned(_currentPalette);
                //}

                int x, y;
                LeadPoint pt = _viewer.ConvertPoint(null, ImageViewerCoordinateType.Image, ImageViewerCoordinateType.Control, LeadPoint.Create(e.X, e.Y));
                x = pt.X;
                y = pt.Y;
                _maxWidth = (int)Math.Pow(2, _viewer.Image.BitsPerPixel) - 1;
                _minWidth = 1;
                switch (e.Button)
                {
                    case MouseButtons.Right:
                        _pressed = PressedButton.RigthBotton;
                        _xLast = x;
                        _yLast = y;
                        break;
                }
            }
            catch (Exception /*ex*/)
            {
            }
        }

        public void Viewer_MouseWheel(object sender, MouseEventArgs e)
        {
            var _viewer = sender as ImageViewer;
            if (_viewer == null) return;
            double scale = _viewer.ScaleFactor + -1 * e.Delta / 1200.0;

            //if (scale >= .0001 && scale <= 20)
            //   _viewer.Zoom(_viewer.SizeMode, scale, _viewer.DefaultZoomOrigin);

            //_viewer.Zoom(ControlSizeMode.None, _viewer.ScaleFactor, _viewer.DefaultZoomOrigin);
            //_parent.UpdateMyControls();
        }

        public void Viewer_MouseUp(object sender, MouseEventArgs e)
        {
            try
            {
                switch (e.Button)
                {
                    case MouseButtons.Right:
                        _pressed = PressedButton.None;
                        break;
                }
            }
            catch (Exception /*ex*/)
            {
            }
        }

        public void Viewer_MouseMove(object sender, MouseEventArgs e)
        {
            var _viewer = sender as ImageViewer;
            if (_viewer == null) return;
            int x, y;
            LeadPoint pt = _viewer.ConvertPoint(null, ImageViewerCoordinateType.Control, ImageViewerCoordinateType.Image, LeadPoint.Create(e.X, e.Y));
            x = pt.X;
            y = pt.Y;

            if (_pressed == PressedButton.RigthBotton && _viewer.Floater == null)
            {
                if (_xLast < x)
                    _width = _width + (x - _xLast) * _scale;
                else if (_xLast > x)
                    _width = _width - (_xLast - x) * _scale;

                _xLast = x;

                CheckValue(ref _width, _maxWidth, _minWidth);

                if (_yLast < y)
                    _level = _level + (y - _yLast) * _scale;
                else if (_yLast > y)
                    _level = _level - (_yLast - y) * _scale;

                _yLast = y;

                CheckValue(ref _level, _maxLevel, _minLevel);

                if (_isGray)
                    ChangeThePalette(_viewer);
            }

            cursorData(x, y, e.X, e.Y, _viewer);
        }

        void cursorData(int x, int y, int CurX, int CurY, ImageViewer _viewer)
        {
            try
            {
                if (x < _viewer.Image.Width && y < _viewer.Image.Height && _isGray && _viewer.Image.BitsPerPixel != 12)
                {
                    x = (x >= 0) ? x : 0;
                    y = (y >= 0) ? y : 0;
                    byte[] Data;
                    int originalValue = 0, originalValueT = 0;

                    _viewer.Image.Access();
                    Data = _viewer.Image.GetPixelData(y, x);
                    _viewer.Image.Release();

                    switch (_viewer.Image.BitsPerPixel)
                    {
                        case 16:
                            int high = (_viewer.Image.HighBit != -1) ? _viewer.Image.HighBit : _viewer.Image.BitsPerPixel;
                            int signedBit = _viewer.Image.HighBit;
                            int checkValue = (int)Math.Pow(2, signedBit);
                            originalValue = Data[1] * 256 + Data[0];

                            if (originalValue >= checkValue && _viewer.Image.Signed)
                            {
                                originalValue = Data[1] * 256 + Data[0];
                                originalValueT = -1 * (((Convert.ToInt32(Math.Pow(2, signedBit - 7) - 1) - Data[1]) * 256 + 255 - Data[0]) + 1);
                            }
                            else
                                originalValueT = originalValue = Data[1] * 256 + Data[0];
                            break;
                        case 8:
                            originalValueT = originalValue = Data[0];
                            break;
                    }
                }
                else
                {
                    RasterColor tmpColor = _viewer.Image.GetPixelColor(y, x);
                }

            
            }
            catch { }
        }

        private void ChangeThePalette(ImageViewer _viewer)
        {
            if (_viewer.Image.BitsPerPixel == 1) return;
            try
            {
                int low = (int)(_level - _width / 2.0);
                int high = (int)(_level + _width / 2.0);

                _currentPalette = new RasterColor[_LUTSize];

                RasterPalette.WindowLevelFillLookupTable(
                  _currentPalette,
                  _startColor,
                  _endColor,
                  low,
                  high,
                  _viewer.Image.LowBit,
                  _highBit,
                  _minValue,
                  _maxValue,
                  0,
                  _flags);

                if (_viewer.Image.BitsPerPixel == 8)
                {
                    _viewer.Image.SetPalette(_currentPalette, 0, _currentPalette.Length);
                }
                else
                {
                    _viewer.Image.WindowLevel(
                       _viewer.Image.LowBit,
                       _highBit,
                       _currentPalette,
                       RasterWindowLevelMode.PaintAndProcessing);
                }


                if (_inverted)
                    invert(true,  _viewer);
            }
            catch(Exception ex) 
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void invert(bool useLUT, ImageViewer _viewer)
        {
            try
            {
                InvertCommand inv = new InvertCommand();
                if (_viewer.Floater != null)
                {
                    inv.Run(_viewer.Floater);
                }
                else
                {
                    _viewer.Image.UseLookupTable = useLUT;
                    inv.Run(_viewer.Image);
                    _viewer.Image.UseLookupTable = true;
                }

                if (_invertByCommand)
                    //addToImageList(_viewer);

                _invertByCommand = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //public void addToImageList(ImageViewer _viewer)
        //{
        //    if (_viewer.Floater != null)
        //    {
        //        for (int i = _floaterImageIndex + 1; floaterImageslist.Count > _floaterImageIndex + 1;)
        //            floaterImageslist.RemoveAt(i);

        //        floaterImageslist.Add(new RasterImage(_viewer.Floater));
        //        _floaterImageIndex++;
        //        return;
        //    }

        //    for (int i = _imageIndex + 1; imageslist.Count > _imageIndex + 1;)
        //        imageslist.RemoveAt(i);

        //    imageslist.Add(new RasterImage(_viewer.Image));
        //    _imageIndex++;

        //    _currentPageIndex = _viewer.Image.Page;
        //}
    }

   

    public class MyDicomPrintSCU : DicomPrintScu
    {
        public MyDicomPrintSCU(string path) : base(path) { }

        public override void OnStatus(DicomPrintScuStatus status, DicomCommandStatusType operationStatus)
        {
            string statusCodeType = "Unknown";
            StringBuilder msg = new StringBuilder();
            switch (status)
            {
                case DicomPrintScuStatus.ReceiveAbort:
                    DicomPrintScuAbortInformation printSCUAbortInfo = GetAbortInformation();
                    msg.AppendFormat("Source = {0}, Reason = {1}", printSCUAbortInfo.Source, printSCUAbortInfo.Reason);
                    Console.WriteLine("Print SCP Aborted the Association: " + msg.ToString());
                    break;

                case DicomPrintScuStatus.ReceivePrintFilmSessionRsp:
                    DicomCommandStatusType commandStatusType = GetLastOperationStatus();
                    if (operationStatus == DicomCommandStatusType.Success)
                    {
                        if (commandStatusType == DicomCommandStatusType.Success)
                        {
                            statusCodeType = "Success";
                        }
                        else
                        {
                            statusCodeType = "Warning";
                        }
                    }
                    else
                    {
                        statusCodeType = "Failure";
                    }
                    var x = commandStatusType;
                    //msg.AppendFormat("Status: 0x{0:X4} {1}", commandStatusType, statusCodeType);
                    msg.AppendFormat("Status:  {0}", statusCodeType);
                    Console.WriteLine($"Received N-ACTION-RSP (Basic Film Session SOP Class): {msg.ToString()}");
                    break;
            }
        }

        public override void OnPrinterReport(int eventTypeID, DicomPrinterReportInformation reportInfo)
        {
            StringBuilder msg = new StringBuilder();
            string eventTypeName = "Normal";
            switch (eventTypeID)
            {
                case 2:
                    eventTypeName = "Warning";
                    break;

                case 3:
                    eventTypeName = "Failure";
                    break;
            }

            msg.AppendFormat("Event Type Name: {0}", eventTypeName);

            if (eventTypeID != 1 && reportInfo != null)
            {
                if (reportInfo.PrinterStatusInfo != null)
                {
                    msg.AppendFormat("{0}Printer Status Info: {1}", Environment.NewLine, reportInfo.PrinterStatusInfo);
                }

                if (reportInfo.FilmDestination != null)
                {
                    msg.AppendFormat("{0}Film Destination: {1}", Environment.NewLine, reportInfo.FilmDestination);
                }

                if (reportInfo.PrinterName != null)
                {
                    msg.AppendFormat("{0}Printer Name: {1}", Environment.NewLine, reportInfo.PrinterName);
                }
            }
            Console.WriteLine($"Printer Status Report: {msg.ToString()}");
        }

        public override void OnPrintJobReport(string printJobInstanceUID, int eventTypeID, DicomPrintJobReportInformation reportInfo)
        {
            StringBuilder msg = new StringBuilder();
            msg.AppendFormat("Print Job SOP Instance UID: {0}", printJobInstanceUID);

            string eventTypeName = "Pending";
            switch (eventTypeID)
            {
                case 2:
                    eventTypeName = "Printing";
                    break;

                case 3:
                    eventTypeName = "Done";
                    break;

                case 4:
                    eventTypeName = "Failure";
                    break;
            }
            msg.AppendFormat("{0}Event Type Name: {1}", Environment.NewLine, eventTypeName);

            if (reportInfo != null)
            {
                if (reportInfo.ExecutionStatusInfo != null)
                {
                    msg.AppendFormat("{0}Execution Status Info: {1}", Environment.NewLine, reportInfo.ExecutionStatusInfo);
                }

                if (reportInfo.FilmSessionLabel != null)
                {
                    msg.AppendFormat("{0}Film Session Label: {1}", Environment.NewLine, reportInfo.FilmSessionLabel);
                }

                if (reportInfo.PrinterName != null)
                {
                    msg.AppendFormat("{0}Printer Name: {1}", Environment.NewLine, reportInfo.PrinterName);
                }
            }
            Console.WriteLine($"Print Job Status Report: {msg.ToString()}");
        }


    };
}

public enum PressedButton
{
    RigthBotton = 0,
    LeftBotton = 1,
    None = 2
}

public enum ImageCategory
{
    GrayScale_8_12_16_BPP = 0,
    OneBitImage = 1,
    ColoredImage = 2,
    GrayScale_32_48_BPP = 3
}