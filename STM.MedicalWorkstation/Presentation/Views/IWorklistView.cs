using System;
using System.Collections.Generic;
using STM.MedicalWorkstation.Domain.Entities;
using STM.MedicalWorkstation.Application.DTOs.KetLuan;

namespace STM.MedicalWorkstation.Presentation.Views
{
    public interface IWorklistView
    {
        // Search Criteria - PACS
        string PatientID { get; set; }
        string PatientName { get; set; }
        List<string> SelectedModalities { get; set; }
        DateTime? DateFrom { get; set; }
        DateTime? DateTo { get; set; }
        string AccessionNumber { get; set; }
        int ResultCount { get; set; }

        // Search Criteria - RIS
        string PatientCodeRIS { get; set; }
        string PatientNameRIS { get; set; }
        string SoPhieu { get; set; }
        string BacSiChiDinh { get; set; }
        string ModalityRIS { get; set; }
        string TrangThai { get; set; }
        DateTime? DateFromRIS { get; set; }
        DateTime? DateToRIS { get; set; }
        int Page { get; set; }
        int PageSize { get; set; }

        // Events
        event EventHandler SearchRequested;
        /// <summary>RIS: tìm kiếm chỉ định dịch vụ.</summary>
        event EventHandler SearchRISRequested;
        event EventHandler<StudyOr> StudySelected;
        event EventHandler<ChiDinhDichVuDataGridView> ChiDinhSelected;
        event EventHandler<StudyOr> OpenViewerRequested;
        event EventHandler<StudyOr> OpenConclusionRequested;
        event EventHandler<StudyOr> PrintFilmRequested;
        event EventHandler<StudyOr> EditStudyRequested;
        event EventHandler<StudyOr> EditPatientRequested;
        event EventHandler<string> DateRangeChanged;

        // Methods
        void DisplayStudies(List<StudyOr> studies);
        void DisplaySeries(List<Series> series);
        void DisplayChiDinh(List<ChiDinhDichVuDataGridView> chiDinhList);
        void DisplayStudyListForChiDinh(List<StudyOr> studies);
        void ClearStudyList();
        void ClearSeriesList();
        void ClearChiDinhList();
        void SetSearchEnabled(bool enabled);
        void InitializeModalityComboBox(List<string> modalities);
        void InitializeDateRange();
        void ShowMessage(string message, string title);
        void ShowError(string message, string title);
        void ShowSplashScreen(string caption, string description);
        void HideSplashScreen();
    }
}

