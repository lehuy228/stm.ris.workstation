using System;
using System.Collections.Generic;
using STM.MedicalWorkstation.Domain.Entities;
using STM.MedicalWorkstation.Presentation.Models;

namespace STM.MedicalWorkstation.Presentation.Views.Configuration
{
    public interface IPacsSettingView
    {
        // Properties
        StudyOr SelectedStudy { get; set; }
        PatientDisplayModel PatientInfo { get; set; }

        // Events
        event EventHandler SaveRequested;
        event EventHandler CancelRequested;

        // Methods
        void ShowView();
        void CloseView();
        void LoadStudy(StudyOr study);
        void ShowMessage(string message, string title);
        void ShowError(string message, string title);
    }
}

