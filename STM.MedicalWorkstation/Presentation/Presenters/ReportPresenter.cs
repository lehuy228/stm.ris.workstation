using System;
using STM.MedicalWorkstation.Application.DTOs;
using STM.MedicalWorkstation.Application.DTOs.KetLuan;
using STM.MedicalWorkstation.Application.Interfaces;
using STM.MedicalWorkstation.Infrastructure.Utils;
using STM.MedicalWorkstation.Presentation.Presenters.Base;
using STM.MedicalWorkstation.Presentation.Views;

namespace STM.MedicalWorkstation.Presentation.Presenters
{
    public class ReportPresenter : BasePresenter<IReportView>
    {
        private readonly ISignatureService _signatureService;

        public ReportPresenter(IReportView view) : base(view)
        {
            _signatureService = ServiceLocator.SignatureService;
            WireUpEvents();
        }

        private void WireUpEvents()
        {
            View.ViewLoaded += OnViewLoaded;
            View.SaveRequested += OnSaveRequested;
            View.PrintRequested += OnPrintRequested;
            View.CloseRequested += OnCloseRequested;
            View.ContentChanged += OnContentChanged;
        }

        public override void Initialize()
        {
            base.Initialize();
        }

        private void OnViewLoaded(object sender, EventArgs e)
        {
            Initialize();
        }

        private async void OnSaveRequested(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(View.AccessionNumber))
                {
                    View.ShowError("AccessionNumber không được để trống", "Lỗi");
                    return;
                }

                // Save report logic here
                View.ShowMessage("Lưu kết luận thành công", "Thông báo");
            }
            catch (Exception ex)
            {
                View.ShowError($"Lỗi khi lưu kết luận: {ex.Message}", "Lỗi");
            }
        }

        private void OnPrintRequested(object sender, EventArgs e)
        {
            try
            {
                View.PrintReport();
            }
            catch (Exception ex)
            {
                View.ShowError($"Lỗi khi in kết luận: {ex.Message}", "Lỗi");
            }
        }

        private void OnCloseRequested(object sender, EventArgs e)
        {
            View.CloseView();
        }

        private void OnContentChanged(object sender, string content)
        {
            // Handle content change if needed
        }

        public void LoadReport(ChiDinh chiDinh)
        {
            if (chiDinh == null)
            {
                View.ShowError("Không có dữ liệu chỉ định", "Lỗi");
                return;
            }

            View.AccessionNumber = chiDinh.SoPhieu;
            View.LoadReport(chiDinh);
        }

        public void LoadReportFromStudy(string accessionNumber, string studyInstanceUID)
        {
            if (string.IsNullOrWhiteSpace(accessionNumber) || string.IsNullOrWhiteSpace(studyInstanceUID))
            {
                View.ShowError("Thông tin study không đầy đủ", "Lỗi");
                return;
            }

            View.AccessionNumber = accessionNumber;
            View.StudyInstanceUID = studyInstanceUID;
            View.LoadReportFromStudy(accessionNumber, studyInstanceUID);
        }
    }
}

