using System;

namespace STM.MedicalWorkstation.Presentation.Models
{
    public class PatientDisplayModel
    {
        public string PatientID { get; set; }
        public string PatientName { get; set; }
        public DateTime? PatientDate { get; set; }
        public string PatientSex { get; set; }
        public string PatientAge { get; set; }
        public string PatientWeight { get; set; }
        public string PatientAddress { get; set; }
        public string PatientPhone { get; set; }
    }
}

