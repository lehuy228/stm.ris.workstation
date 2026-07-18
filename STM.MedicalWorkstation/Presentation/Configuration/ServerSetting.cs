using DevExpress.XtraEditors;
using STM.MedicalWorkstation.Core.Application.DTOs;
using STM.MedicalWorkstation.Infrastructure.Utils;
using System;
using System.Configuration;
using System.IO;
using System.Windows.Forms;

namespace STM.MedicalWorkstation.Presentation.Configuration
{
    public partial class ServerSetting : XtraForm
    {
        private readonly string _systemConfigPath;

        public ServerSetting()
        {
            InitializeComponent();

            string basePath = ConfigurationManager.AppSettings["File:BasePath"];
            string configFile = ConfigurationManager.AppSettings["File:System"] ?? "SystemConfig.xml";
            _systemConfigPath = Path.Combine(basePath, configFile);
        }

        private void ServerSetting_Load(object sender, EventArgs e)
        {
            var systemConfig = ServiceLocator.SystemConfig
                ?? XmlSettingsHelper.LoadEncrypted<SystemConfig>(_systemConfigPath)
                ?? new SystemConfig();

            _txtUrlApiRis.Text = systemConfig.UrlApiRis ?? string.Empty;
            _txtUrlSignatureMysign.Text = systemConfig.UrlSignatureMysign ?? string.Empty;
            _txtUrlPacsServer.Text = systemConfig.UrlPacsServer ?? string.Empty;
            _txtCheckThanhToan.Text = systemConfig.CheckThanhToan ?? string.Empty;
        }

        private void _btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var systemConfig = ServiceLocator.SystemConfig
                    ?? XmlSettingsHelper.LoadEncrypted<SystemConfig>(_systemConfigPath)
                    ?? new SystemConfig();

                systemConfig.UrlApiRis = _txtUrlApiRis.Text.Trim();
                systemConfig.UrlSignatureMysign = _txtUrlSignatureMysign.Text.Trim();
                systemConfig.UrlPacsServer = _txtUrlPacsServer.Text.Trim();
                systemConfig.CheckThanhToan = _txtCheckThanhToan.Text.Trim();

                XmlSettingsHelper.SaveEncrypted(_systemConfigPath, systemConfig);
                ServiceLocator.SystemConfig = systemConfig;
                ServiceLocator.InitializeOptionalServices();

                XtraMessageBox.Show(this, "Đã lưu cấu hình.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Không thể lưu cấu hình: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void _btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
