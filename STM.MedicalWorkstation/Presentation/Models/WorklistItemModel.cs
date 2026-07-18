using System;
using STM.MedicalWorkstation.Domain.Entities;

namespace STM.MedicalWorkstation.Presentation.Models
{
    public class WorklistItemModel
    {
        public string StudyID { get; set; }
        public string PatientID { get; set; }
        public string PatientName { get; set; }
        public DateTime? PatientDate { get; set; }
        public string PatientSex { get; set; }
        public DateTime? StudyDate { get; set; }
        public string ModalitiesInStudy { get; set; }
        public string AccessionNumber { get; set; }
        public string ReferringPhysicianName { get; set; }
        public string StudyDescription { get; set; }
        public string StudyInstanceUID { get; set; }
        public int SeriesCount { get; set; }
        public int InstanceCount { get; set; }

        public static WorklistItemModel FromStudy(StudyOr study)
        {
            if (study == null) return null;

            return new WorklistItemModel
            {
                StudyID = study.ID,
                PatientID = study.PatientID,
                PatientName = study.PatientName,
                PatientDate = study.PatientDate,
                PatientSex = study.PatientSex,
                StudyDate = study.StudyDate,
                ModalitiesInStudy = study.ModalitiesInStudy,
                AccessionNumber = study.AccessionNumber,
                ReferringPhysicianName = study.ReferringPhysicianName,
                StudyDescription = study.StudyDescription,
                StudyInstanceUID = study.StudyInstanceUID,
                SeriesCount = 0,
                InstanceCount = 0
            };
        }
    }
}

