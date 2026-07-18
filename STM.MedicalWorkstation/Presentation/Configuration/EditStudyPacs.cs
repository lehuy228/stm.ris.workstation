using DevExpress.XtraEditors;
using STM.MedicalWorkstation.Domain.Entities;
using STM.MedicalWorkstation.Infrastructure.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STM.MedicalWorkstation.Presentation.Configuration
{
    public partial class EditStudyPacs : DevExpress.XtraEditors.XtraForm
    {
        private StudyOr _studyInstance { get; set; }
        public EditStudyPacs(StudyOr studyInstance)
        {
            InitializeComponent();
            _studyInstance = studyInstance;
        }

        private void EditStudyPacs_Load(object sender, EventArgs e)
        {
            _cbbAccesNum.Text = _studyInstance.AccessionNumber.ToString();
            _txPatientId.Text = _studyInstance.PatientID.ToString();
            _txPatientName.Text = _studyInstance.PatientName.ToString();
            _cbbGender.Text = _studyInstance.PatientSex.ToString();
            _datePatient.Text = _studyInstance.PatientDate.ToString();
            _txKTV.Text = _studyInstance.ReferD.ToString();
        }

        private async void _btnModify_Click(object sender, EventArgs e)
        {
            try
            {
                string maChiDinh = null;
                var selectedItem = _cbbAccesNum.SelectedItem as ComboBoxChiDinhItem;
                if (selectedItem != null)
                {
                     maChiDinh = selectedItem.Value;
                }
                if(maChiDinh == null)
                {
                    maChiDinh = _cbbAccesNum.Text;
                }
                string newAccession = maChiDinh;
                string newPatientId = _txPatientId.Text.Trim();
                string newPatientName = _txPatientName.Text.Trim();
                string newGender = _cbbGender.Text.Trim();
                DateTime newBirthDate = DateTime.MinValue;
                DateTime.TryParse(_datePatient.Text, out newBirthDate);
                string newRefPhysician = _txKTV.Text.Trim();

                // So sánh với instance ban đầu
                bool hasChanges =
                    newAccession != _studyInstance.AccessionNumber ||
                    newPatientId != _studyInstance.PatientID ||
                    newPatientName != _studyInstance.PatientName ||
                    newGender != _studyInstance.PatientSex ||
                    newBirthDate != _studyInstance.PatientDate ||
                    newRefPhysician != _studyInstance.ReferD;

                if (!hasChanges)
                {
                    XtraMessageBox.Show("Không có thay đổi nào để cập nhật.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Hỏi xác nhận
                var confirm = XtraMessageBox.Show(
                    "Bạn có chắc chắn muốn cập nhật thông tin Study không?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm == DialogResult.No) return;

                // Gọi service Modify
                var success = await ServiceLocator.StudyService.ModifyStudyAsync(
                    _studyInstance.ID,
                    patientName: newPatientName,
                    patientId: newPatientId,
                    accessionNumber: newAccession,
                    referringPhysicianName: newRefPhysician,
                    studyDate: _studyInstance.StudyDate, 
                    studyTime: _studyInstance.StudyDate 
                );

                if (success)
                {
                    XtraMessageBox.Show("Cập nhật thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    XtraMessageBox.Show("Cập nhật thất bại!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi: {ex.Message}", "Exception",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void _btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public string RemoveDiacriticsAndToUpper(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            // Chuẩn hóa chuỗi thành dạng có thể tách dấu
            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder();

            foreach (var c in normalizedString)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            // Chuẩn hóa lại và viết hoa toàn bộ
            return stringBuilder.ToString().Normalize(NormalizationForm.FormC).ToUpperInvariant();

        }
        private async void _btnAsync_Click(object sender, EventArgs e)
        {
            try
            {
                var listCDDV = (await ServiceLocator.RisService.GetDSChiDinhDichVuAsync(
                    mabenhnhan: _txPatientId.Text.Trim()
                )).data;

                _cbbAccesNum.Properties.Items.Clear();

                if (listCDDV.Count > 0)
                {
                    _txPatientName.Text = RemoveDiacriticsAndToUpper(listCDDV.FirstOrDefault().BenhNhan.HoTen);
                    _datePatient.DateTime = listCDDV.FirstOrDefault().BenhNhan.NgaySinh;
                    _cbbGender.Text = listCDDV.FirstOrDefault().BenhNhan.GioiTinh == 0 ? "Nam" : "Nữ";
                }
                foreach (var c in listCDDV)
                {
                    var item = new ComboBoxChiDinhItem
                    {
                        Value = c.MaChiDinh,
                        Display = $"{c.MaChiDinh} - {c.Thoigianthuchien} - {c.TenDichVu}"
                    };
                    _cbbAccesNum.Properties.Items.Add(item);
                }
                if (_cbbAccesNum.Properties.Items.Count > 0)
                {
                    _cbbAccesNum.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
public class ComboBoxChiDinhItem
{
    public string Value { get; set; }   
    public string Display { get; set; } 

    public override string ToString()
    {
        return Display; 
    }
}
