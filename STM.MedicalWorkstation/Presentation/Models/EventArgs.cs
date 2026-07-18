using System;

namespace STM.MedicalWorkstation.Presentation.Models
{
    /// <summary>
    /// Event arguments for opening conclusion/report
    /// </summary>
    public class OpenConclusionEventArgs : EventArgs
    {
        public string StudyId { get; set; }
        public string AccessionNumber { get; set; }
        public string StudyInstanceUID { get; set; }
        public string TabTitle { get; set; }
    }

    /// <summary>
    /// Event arguments for opening printer viewer
    /// </summary>
    public class OpenPrinterViewerEventArgs : EventArgs
    {
        public object PrinterViewer { get; set; }
        public string Title { get; set; }
    }
}


