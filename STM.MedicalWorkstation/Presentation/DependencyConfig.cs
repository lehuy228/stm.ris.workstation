using STM.MedicalWorkstation.Presentation.Presenters;
using STM.MedicalWorkstation.Presentation.Presenters.Configuration;
using STM.MedicalWorkstation.Presentation.Views;
using STM.MedicalWorkstation.Presentation.Views.Configuration;

namespace STM.MedicalWorkstation.Presentation
{
    public static class DependencyConfig
    {
        public static void Configure()
        {
            // This is a simple dependency configuration
            // In a real application, you might want to use a DI container like Unity, Autofac, etc.
        }

        public static MainPresenter CreateMainPresenter(IMainView view)
        {
            return new MainPresenter(view);
        }

        public static WorklistPresenter CreateWorklistPresenter(IWorklistView view)
        {
            return new WorklistPresenter(view);
        }

        public static StudyViewerPresenter CreateStudyViewerPresenter(IStudyViewerView view)
        {
            return new StudyViewerPresenter(view);
        }

        public static ReportPresenter CreateReportPresenter(IReportView view)
        {
            return new ReportPresenter(view);
        }

        public static PacsSettingPresenter CreatePacsSettingPresenter(IPacsSettingView view)
        {
            return new PacsSettingPresenter(view);
        }
    }
}

