using System;
using System.Collections.Generic;
using STM.MedicalWorkstation.Domain.Entities;

namespace STM.MedicalWorkstation.Presentation.Views
{
    public interface IMainView
    {
        // Events
        event EventHandler ViewLoaded;
        event EventHandler ViewClosing;
        event EventHandler ViewClosed;
        event EventHandler<string> TabPageRequested;
        event EventHandler<string> TabPageClosed;

        // Properties
        string Username { get; set; }
        string FullName { get; set; }
        int SelectedTabIndex { get; set; }

        // Methods
        void ShowView();
        void CloseView();
        void ShowMessage(string message, string title);
        void ShowError(string message, string title);
        void ShowSplashScreen(string caption, string description);
        void HideSplashScreen();
        void AddTabPage(string title, object control, string tag = null);
        void RemoveTabPage(string tag);
        void SelectTabPage(string tag);
        void SetTabCloseButtonVisibility(int tabIndex, bool visible);
    }
}

