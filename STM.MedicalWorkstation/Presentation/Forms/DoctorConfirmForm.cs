using DevExpress.XtraEditors;
using STM.MedicalWorkstation.Infrastructure.Utils;
using System;
using System.Windows.Forms;

namespace STM.MedicalWorkstation.Presentation.Forms
{
    public partial class DoctorConfirmForm : XtraForm
    {
        public DoctorConfirmForm()
        {
            InitializeComponent();
        }

        private void DoctorConfirmForm_Load(object sender, EventArgs e)
        {
            var userInfo = ServiceLocator.KeycloakUserInfo;

            _lblHoTen.Text = $"{userInfo?.FirstName} {userInfo?.LastName}".Trim();
            _lblMaNhanVien.Text = userInfo?.EmployeeCode ?? "-";
            _lblEmail.Text = userInfo?.Email ?? "-";
        }

        private void _btnContinue_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void _btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
