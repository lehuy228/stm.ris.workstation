using System;
using System.Collections.Generic;
using STM.MedicalWorkstation.Application.DTOs;
using STM.MedicalWorkstation.Application.DTOs.KetLuan;

namespace STM.MedicalWorkstation.Presentation.Views
{
    public interface IReportView
    {
        // Properties
        string AccessionNumber { get; set; }
        string StudyInstanceUID { get; set; }
        string ReportContent { get; set; }
        bool IsReadOnly { get; set; }

        // Events
        event EventHandler ViewLoaded;
        event EventHandler SaveRequested;
        event EventHandler PrintRequested;
        event EventHandler CloseRequested;
        event EventHandler<string> ContentChanged;

        // Methods
        void ShowView();
        void CloseView();
        void LoadReport(ChiDinh chiDinh);
        void LoadReportFromStudy(string accessionNumber, string studyInstanceUID);
        void SaveReport();
        void PrintReport();
        void ShowMessage(string message, string title);
        void ShowError(string message, string title);
        void SetSaveEnabled(bool enabled);
    }
}

