using System;
using STM.MedicalWorkstation.Domain.Entities;
using STM.MedicalWorkstation.Presentation.Models;
using STM.MedicalWorkstation.Presentation.Presenters.Base;
using STM.MedicalWorkstation.Presentation.Views.Configuration;

namespace STM.MedicalWorkstation.Presentation.Presenters.Configuration
{
    public class PacsSettingPresenter : BasePresenter<IPacsSettingView>
    {
        public PacsSettingPresenter(IPacsSettingView view) : base(view)
        {
            WireUpEvents();
        }

        private void WireUpEvents()
        {
            View.SaveRequested += OnSaveRequested;
            View.CancelRequested += OnCancelRequested;
        }

        public override void Initialize()
        {
            base.Initialize();
        }

        private void OnSaveRequested(object sender, EventArgs e)
        {
            try
            {
                // Save logic here
                View.ShowMessage("Lưu thông tin thành công", "Thông báo");
                View.CloseView();
            }
            catch (Exception ex)
            {
                View.ShowError($"Lỗi khi lưu: {ex.Message}", "Lỗi");
            }
        }

        private void OnCancelRequested(object sender, EventArgs e)
        {
            View.CloseView();
        }

        public void LoadStudy(StudyOr study)
        {
            if (study == null)
            {
                View.ShowError("Không có dữ liệu study", "Lỗi");
                return;
            }

            View.SelectedStudy = study;
            View.PatientInfo = new PatientDisplayModel
            {
                PatientID = study.PatientID,
                PatientName = study.PatientName,
                PatientDate = study.PatientDate,
                PatientSex = study.PatientSex
            };

            View.LoadStudy(study);
        }
    }
}

