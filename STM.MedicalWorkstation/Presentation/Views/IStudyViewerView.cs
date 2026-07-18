using System;
using System.Collections.Generic;

namespace STM.MedicalWorkstation.Presentation.Views
{
    public interface IStudyViewerView
    {
        // Properties
        string ViewerUrl { get; set; }
        string Title { get; set; }

        // Events
        event EventHandler ViewLoaded;
        event EventHandler ViewClosing;

        // Methods
        void ShowView();
        void CloseView();
        void NavigateToUrl(string url);
        void ShowMessage(string message, string title);
        void ShowError(string message, string title);
    }
}

