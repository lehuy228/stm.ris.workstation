using System;
using System.Collections.Generic;
using STM.MedicalWorkstation.Domain.Entities;

namespace STM.MedicalWorkstation.Presentation.Models
{
    public class StudyDisplayModel
    {
        public string StudyID { get; set; }
        public string StudyInstanceUID { get; set; }
        public string PatientID { get; set; }
        public string PatientName { get; set; }
        public DateTime? StudyDate { get; set; }
        public string Modality { get; set; }
        public string AccessionNumber { get; set; }
        public string Description { get; set; }
        public List<SeriesDisplayModel> Series { get; set; }

        public StudyDisplayModel()
        {
            Series = new List<SeriesDisplayModel>();
        }

        public static StudyDisplayModel FromStudy(StudyOr study)
        {
            if (study == null) return null;

            return new StudyDisplayModel
            {
                StudyID = study.ID,
                StudyInstanceUID = study.StudyInstanceUID,
                PatientID = study.PatientID,
                PatientName = study.PatientName,
                StudyDate = study.StudyDate,
                Modality = study.ModalitiesInStudy,
                AccessionNumber = study.AccessionNumber,
                //Description = study.StudyDescription
            };
        }
    }

    public class SeriesDisplayModel
    {
        public string SeriesInstanceUID { get; set; }
        public string Modality { get; set; }
        public string Description { get; set; }
        public int InstanceCount { get; set; }
        public DateTime? SeriesDate { get; set; }
    }
}

