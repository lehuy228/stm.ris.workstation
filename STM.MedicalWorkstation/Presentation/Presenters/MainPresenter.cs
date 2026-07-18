using System;
using STM.MedicalWorkstation.Application.Interfaces;
using STM.MedicalWorkstation.Infrastructure.Utils;
using STM.MedicalWorkstation.Presentation.Presenters.Base;
using STM.MedicalWorkstation.Presentation.Views;

namespace STM.MedicalWorkstation.Presentation.Presenters
{
    public class MainPresenter : BasePresenter<IMainView>
    {
        private readonly ISessionService _sessionService;

        public MainPresenter(IMainView view) : base(view)
        {
            _sessionService = ServiceLocator.SessionService;
            WireUpEvents();
        }

        private void WireUpEvents()
        {
            View.ViewLoaded += OnViewLoaded;
            View.ViewClosing += OnViewClosing;
            View.ViewClosed += OnViewClosed;
        }

        public override void Initialize()
        {
            base.Initialize();
            LoadUserInfo();
        }

        private void OnViewLoaded(object sender, EventArgs e)
        {
            Initialize();
        }

        private void OnViewClosing(object sender, EventArgs e)
        {
            // Handle closing logic if needed
        }

        private async void OnViewClosed(object sender, EventArgs e)
        {
            try
            {
                var user = _sessionService.GetCurrentUser();
                if (user?.RefreshToken != null)
                {
                    // Logout logic here if needed
                }
            }
            catch (Exception ex)
            {
                View.ShowError($"Lỗi khi đóng ứng dụng: {ex.Message}", "Lỗi");
            }
        }

        private void LoadUserInfo()
        {
            try
            {
                var userInfo = _sessionService.GetCurrentUser();
                if (userInfo != null)
                {
                    View.Username = userInfo.Username;
                    View.FullName = $"{userInfo.LastName} {userInfo.FirstName}".Trim();
                }
            }
            catch (Exception ex)
            {
                View.ShowError($"Lỗi khi tải thông tin người dùng: {ex.Message}", "Lỗi");
            }
        }

        public void HandleTabPageRequest(string tag)
        {
            View.SelectTabPage(tag);
        }

        public void HandleTabPageClose(string tag)
        {
            View.RemoveTabPage(tag);
        }
    }
}

