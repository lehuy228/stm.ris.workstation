
namespace STM.MedicalWorkstation.Presentation.Forms
{
    partial class DoctorConfirmForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this._lblTitle = new DevExpress.XtraEditors.LabelControl();
            this._lblHoTenCaption = new DevExpress.XtraEditors.LabelControl();
            this._lblHoTen = new DevExpress.XtraEditors.LabelControl();
            this._lblMaNhanVienCaption = new DevExpress.XtraEditors.LabelControl();
            this._lblMaNhanVien = new DevExpress.XtraEditors.LabelControl();
            this._lblEmailCaption = new DevExpress.XtraEditors.LabelControl();
            this._lblEmail = new DevExpress.XtraEditors.LabelControl();
            this._btnContinue = new DevExpress.XtraEditors.SimpleButton();
            this._btnCancel = new DevExpress.XtraEditors.SimpleButton();
            this.SuspendLayout();
            //
            // _lblTitle
            //
            this._lblTitle.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this._lblTitle.Appearance.Options.UseFont = true;
            this._lblTitle.Location = new System.Drawing.Point(20, 18);
            this._lblTitle.Name = "_lblTitle";
            this._lblTitle.Size = new System.Drawing.Size(180, 21);
            this._lblTitle.TabIndex = 0;
            this._lblTitle.Text = "Xác nhận thông tin bác sĩ";
            //
            // _lblHoTenCaption
            //
            this._lblHoTenCaption.Location = new System.Drawing.Point(20, 60);
            this._lblHoTenCaption.Name = "_lblHoTenCaption";
            this._lblHoTenCaption.Size = new System.Drawing.Size(56, 13);
            this._lblHoTenCaption.TabIndex = 1;
            this._lblHoTenCaption.Text = "Họ và tên:";
            //
            // _lblHoTen
            //
            this._lblHoTen.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this._lblHoTen.Appearance.Options.UseFont = true;
            this._lblHoTen.Location = new System.Drawing.Point(140, 60);
            this._lblHoTen.Name = "_lblHoTen";
            this._lblHoTen.Size = new System.Drawing.Size(11, 15);
            this._lblHoTen.TabIndex = 2;
            this._lblHoTen.Text = "-";
            //
            // _lblMaNhanVienCaption
            //
            this._lblMaNhanVienCaption.Location = new System.Drawing.Point(20, 90);
            this._lblMaNhanVienCaption.Name = "_lblMaNhanVienCaption";
            this._lblMaNhanVienCaption.Size = new System.Drawing.Size(75, 13);
            this._lblMaNhanVienCaption.TabIndex = 3;
            this._lblMaNhanVienCaption.Text = "Mã nhân viên:";
            //
            // _lblMaNhanVien
            //
            this._lblMaNhanVien.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this._lblMaNhanVien.Appearance.Options.UseFont = true;
            this._lblMaNhanVien.Location = new System.Drawing.Point(140, 90);
            this._lblMaNhanVien.Name = "_lblMaNhanVien";
            this._lblMaNhanVien.Size = new System.Drawing.Size(11, 15);
            this._lblMaNhanVien.TabIndex = 4;
            this._lblMaNhanVien.Text = "-";
            //
            // _lblEmailCaption
            //
            this._lblEmailCaption.Location = new System.Drawing.Point(20, 120);
            this._lblEmailCaption.Name = "_lblEmailCaption";
            this._lblEmailCaption.Size = new System.Drawing.Size(33, 13);
            this._lblEmailCaption.TabIndex = 5;
            this._lblEmailCaption.Text = "Email:";
            //
            // _lblEmail
            //
            this._lblEmail.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this._lblEmail.Appearance.Options.UseFont = true;
            this._lblEmail.Location = new System.Drawing.Point(140, 120);
            this._lblEmail.Name = "_lblEmail";
            this._lblEmail.Size = new System.Drawing.Size(11, 15);
            this._lblEmail.TabIndex = 6;
            this._lblEmail.Text = "-";
            //
            // _btnContinue
            //
            this._btnContinue.Location = new System.Drawing.Point(196, 165);
            this._btnContinue.Name = "_btnContinue";
            this._btnContinue.Size = new System.Drawing.Size(90, 28);
            this._btnContinue.TabIndex = 7;
            this._btnContinue.Text = "Tiếp tục";
            this._btnContinue.Click += new System.EventHandler(this._btnContinue_Click);
            //
            // _btnCancel
            //
            this._btnCancel.Location = new System.Drawing.Point(292, 165);
            this._btnCancel.Name = "_btnCancel";
            this._btnCancel.Size = new System.Drawing.Size(90, 28);
            this._btnCancel.TabIndex = 8;
            this._btnCancel.Text = "Hủy";
            this._btnCancel.Click += new System.EventHandler(this._btnCancel_Click);
            //
            // DoctorConfirmForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(404, 210);
            this.Controls.Add(this._btnCancel);
            this.Controls.Add(this._btnContinue);
            this.Controls.Add(this._lblEmail);
            this.Controls.Add(this._lblEmailCaption);
            this.Controls.Add(this._lblMaNhanVien);
            this.Controls.Add(this._lblMaNhanVienCaption);
            this.Controls.Add(this._lblHoTen);
            this.Controls.Add(this._lblHoTenCaption);
            this.Controls.Add(this._lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DoctorConfirmForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Xác nhận thông tin bác sĩ";
            this.Load += new System.EventHandler(this.DoctorConfirmForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.LabelControl _lblTitle;
        private DevExpress.XtraEditors.LabelControl _lblHoTenCaption;
        private DevExpress.XtraEditors.LabelControl _lblHoTen;
        private DevExpress.XtraEditors.LabelControl _lblMaNhanVienCaption;
        private DevExpress.XtraEditors.LabelControl _lblMaNhanVien;
        private DevExpress.XtraEditors.LabelControl _lblEmailCaption;
        private DevExpress.XtraEditors.LabelControl _lblEmail;
        private DevExpress.XtraEditors.SimpleButton _btnContinue;
        private DevExpress.XtraEditors.SimpleButton _btnCancel;
    }
}
