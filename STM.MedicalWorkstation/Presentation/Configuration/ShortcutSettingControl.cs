using DevExpress.XtraEditors;
using STM.MedicalWorkstation.Core.Domain.Entities;
using STM.MedicalWorkstation.Infrastructure.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace STM.MedicalWorkstation.Presentation.Configuration
{
    public partial class ShortcutSettingControl : XtraUserControl
    {
        private static readonly string[] KeyOptions =
        {
            "F1", "F2", "F3", "F4", "F5", "F6", "F7", "F8", "F9", "F10", "F11", "F12", "Escape"
        };

        public ShortcutSettingControl()
        {
            InitializeComponent();
        }

        private void ShortcutSettingControl_Load(object sender, EventArgs e)
        {
            foreach (var combo in AllCombos())
            {
                combo.Properties.Items.Clear();
                combo.Properties.Items.AddRange(KeyOptions);
                combo.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            }

            LoadSettings();
        }

        private ComboBoxEdit[] AllCombos() => new[]
        {
            _cbbSearch, _cbbSign, _cbbPrint, _cbbDraft, _cbbExit,
            _cbbCaptureImage, _cbbPreview, _cbbLinkCamera, _cbbSnapshot, _cbbStop
        };

        private void LoadSettings()
        {
            try
            {
                var settings = ShortcutSettingsManager.LoadOrCreateSettings();

                _cbbSearch.EditValue = settings.AssignedKeys.Search;
                _cbbSign.EditValue = settings.ConclusionScreenKeys.Sign;
                _cbbPrint.EditValue = settings.ConclusionScreenKeys.Print;
                _cbbDraft.EditValue = settings.ConclusionScreenKeys.Draft;
                _cbbExit.EditValue = settings.ConclusionScreenKeys.Exit;
                _cbbCaptureImage.EditValue = settings.ConclusionScreenKeys.CaptureImage;
                _cbbPreview.EditValue = settings.ConclusionScreenKeys.Preview;
                _cbbLinkCamera.EditValue = settings.ConclusionScreenKeys.LinkCamera;
                _cbbSnapshot.EditValue = settings.ConclusionScreenKeys.Snapshot;
                _cbbStop.EditValue = settings.ConclusionScreenKeys.Stop;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Không thể đọc cấu hình phím tắt: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void _btnSave_Click(object sender, EventArgs e)
        {
            var conclusionKeys = new Dictionary<string, string>
            {
                { "Ký số", _cbbSign.Text },
                { "In", _cbbPrint.Text },
                { "Lưu nháp", _cbbDraft.Text },
                { "Thoát", _cbbExit.Text },
                { "Lấy ảnh", _cbbCaptureImage.Text },
                { "Xem trước", _cbbPreview.Text },
                { "Liên kết camera", _cbbLinkCamera.Text },
                { "Chụp ảnh", _cbbSnapshot.Text },
                { "Dừng", _cbbStop.Text }
            };

            var duplicated = conclusionKeys
                .Where(kv => !string.IsNullOrWhiteSpace(kv.Value))
                .GroupBy(kv => kv.Value)
                .FirstOrDefault(g => g.Count() > 1);

            if (duplicated != null)
            {
                XtraMessageBox.Show(this,
                    $"Phím \"{duplicated.Key}\" đang được gán cho nhiều chức năng: {string.Join(", ", duplicated.Select(kv => kv.Key))}.\nVui lòng chọn phím khác.",
                    "Trùng phím tắt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var settings = ShortcutSettingsManager.LoadOrCreateSettings();

                settings.AssignedKeys.Search = _cbbSearch.Text;
                settings.ConclusionScreenKeys.Sign = _cbbSign.Text;
                settings.ConclusionScreenKeys.Print = _cbbPrint.Text;
                settings.ConclusionScreenKeys.Draft = _cbbDraft.Text;
                settings.ConclusionScreenKeys.Exit = _cbbExit.Text;
                settings.ConclusionScreenKeys.CaptureImage = _cbbCaptureImage.Text;
                settings.ConclusionScreenKeys.Preview = _cbbPreview.Text;
                settings.ConclusionScreenKeys.LinkCamera = _cbbLinkCamera.Text;
                settings.ConclusionScreenKeys.Snapshot = _cbbSnapshot.Text;
                settings.ConclusionScreenKeys.Stop = _cbbStop.Text;

                ShortcutSettingsManager.SaveSettings(settings);

                XtraMessageBox.Show(this, "Đã lưu cấu hình phím tắt.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Không thể lưu cấu hình phím tắt: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
