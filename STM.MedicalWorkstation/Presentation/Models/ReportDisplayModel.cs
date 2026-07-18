using System;

namespace STM.MedicalWorkstation.Presentation.Models
{
    public class ReportDisplayModel
    {
        public string ReportID { get; set; }
        public string AccessionNumber { get; set; }
        public string StudyInstanceUID { get; set; }
        public string PatientID { get; set; }
        public string PatientName { get; set; }
        public string ReportContent { get; set; }
        public string ReportStatus { get; set; }
        public DateTime? ReportDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}

