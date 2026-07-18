using DevExpress.XtraEditors;
using STM.MedicalWorkstation.Application.DTOs.BO;
using STM.MedicalWorkstation.Application.DTOs.KetLuan;
using STM.MedicalWorkstation.Infrastructure.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STM.MedicalWorkstation.Presentation.Configuration
{
    public partial class SignatureSetting :  XtraForm
    {
        private string _base64Image = null;
        private CertBO _selectedCert = null;
        private string _selectedCredentialId = null;
        private Dictionary<string, CertBO> _certificates;
        private HisUserKySoResponse _existingHisUserKySo = null;

        public SignatureSetting()
        {
            InitializeComponent();
        }

        private async void _btnGetCert_Click(object sender, EventArgs e)
        {
            try
            {
                _certificates = await ServiceLocator.SignatureService
                    .GetCertificateInfosAsync(ServiceLocator.KeycloakUserInfo.CCCD);

                if (_certificates != null && _certificates.Any())
                {
                    MessageBox.Show("Lấy chứng chỉ số thành công !");
                    _cbbCert.Properties.Items.Clear();
                    _cbbCert.Properties.Items.AddRange(_certificates.Keys.ToList());

                    string firstKey = _certificates.Keys.First();
                    _selectedCert = _certificates[firstKey];
                    _selectedCredentialId = firstKey;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy chứng chỉ: " + ex.Message);
            }
        }

        private void _btnSelectImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn hình ảnh";
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                ofd.Multiselect = false; // chỉ chọn 1 file

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string filePath = ofd.FileName;
                    _picImageSign.Image = Image.FromFile(filePath);
                    _picImageSign.SizeMode = PictureBoxSizeMode.Zoom;

                    byte[] fileBytes = File.ReadAllBytes(filePath);
                    _base64Image = Convert.ToBase64String(fileBytes);
                }
            }
        }

        private void _btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _btnSave_Click(object sender, EventArgs e)
        {
            SaveSettingKeySignature();
        }

        private async void SaveSettingKeySignature()
        {
            try
            {
                await SaveDoctorInfoAsync();

                var request = new CreateUserRequest
                {
                    User = new CreateUpdateUserDto
                    {
                        UserID = ServiceLocator.KeycloakUserInfo.CCCD
                    },
                    Certificate = _selectedCert,
                    credentialId = _selectedCredentialId,
                    DataImage = _base64Image
                };


                var success = await ServiceLocator.SignatureService.UploadCertToUser(request);

                if (success!= null)
                {
                    ServiceLocator.UserInfo = new UserDto()
                    {
                        UserID = ServiceLocator.KeycloakUserInfo.CCCD,
                        ImageUri = _base64Image,
                        Certificate = new CertificateDto()
                    };
                    MessageBox.Show("Upload thành công!");
                }
                else
                    MessageBox.Show("Upload thất bại!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu thông tin bác sĩ: " + ex.Message);
            }

        }

        private async Task SaveDoctorInfoAsync()
        {
            var maNhanVien = _txtMaNhanVien.Text?.Trim();
            if (string.IsNullOrWhiteSpace(maNhanVien))
                return;

            var request = new HisUserKySoRequest
            {
                MaNhanVien = maNhanVien,
                TenNhanVien = _txtTenNhanVien.Text?.Trim(),
                CanCuocNhanVien = _txtCCCD.Text?.Trim(),
                AnhChuKy = _base64Image,
                UpdatedAt = DateTime.Now
            };

            if (_existingHisUserKySo != null)
            {
                _existingHisUserKySo = await ServiceLocator.SignatureService
                    .UpdateHisUserKySoAsync(_existingHisUserKySo.Id, request);
            }
            else
            {
                _existingHisUserKySo = await ServiceLocator.SignatureService
                    .CreateHisUserKySoAsync(request);
            }
        }

        private void _cbbCert_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_cbbCert.SelectedItem != null)
            {
                string selectedKey = _cbbCert.SelectedItem.ToString();

                if (_certificates != null && _certificates.ContainsKey(selectedKey))
                {
                    _selectedCert = _certificates[selectedKey];
                    _selectedCredentialId = selectedKey;
                }
            }
        }

        private void SignatureSetting_Load(object sender, EventArgs e)
        {
            InitSignatureKey();
            LoadDoctorInfoAsync();
        }

        private void InitSignatureKey()
        {
            try
            {
                if (ServiceLocator.UserInfo != null)
                {
                    _cbbCert.Text = ServiceLocator.UserInfo.Certificate.CredentialId;
                    byte[] imageBytes = Convert.FromBase64String(ServiceLocator.UserInfo.imageData);
                    using (MemoryStream ms = new MemoryStream(imageBytes))
                    {
                        _picImageSign.Image = Image.FromStream(ms);
                        _picImageSign.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                }
            }
            catch (Exception)
            {

            }
        }

        private async void LoadDoctorInfoAsync()
        {
            try
            {
                var employeeCode = ServiceLocator.KeycloakUserInfo?.EmployeeCode;

                _txtMaNhanVien.Text = employeeCode ?? string.Empty;
                _txtTenNhanVien.Text = (ServiceLocator.KeycloakUserInfo?.FirstName + " " +
                    ServiceLocator.KeycloakUserInfo?.LastName)?.Trim();
                _txtCCCD.Text = ServiceLocator.KeycloakUserInfo?.CCCD ?? string.Empty;

                if (string.IsNullOrWhiteSpace(employeeCode))
                    return;

                _existingHisUserKySo = await ServiceLocator.SignatureService
                    .GetByHisUserKySoIdAsync(employeeCode);

                if (_existingHisUserKySo != null)
                {
                    _txtMaNhanVien.Text = _existingHisUserKySo.MaNhanVien;
                    _txtTenNhanVien.Text = _existingHisUserKySo.TenNhanVien;
                    _txtCCCD.Text = _existingHisUserKySo.CanCuocNhanVien;
                }
            }
            catch (Exception)
            {
                // Không tìm thấy thông tin bác sĩ - giữ nguyên dữ liệu mặc định từ Keycloak
            }
        }
    }
}
