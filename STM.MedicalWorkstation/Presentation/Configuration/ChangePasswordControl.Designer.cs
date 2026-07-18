
namespace STM.MedicalWorkstation.Presentation.Configuration
{
    partial class ChangePasswordControl
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this._grpChangePassword = new DevExpress.XtraEditors.GroupControl();
            this._lblOldPassword = new DevExpress.XtraEditors.LabelControl();
            this._txtOldPassword = new DevExpress.XtraEditors.TextEdit();
            this._lblNewPassword = new DevExpress.XtraEditors.LabelControl();
            this._txtNewPassword = new DevExpress.XtraEditors.TextEdit();
            this._lblConfirmPassword = new DevExpress.XtraEditors.LabelControl();
            this._txtConfirmPassword = new DevExpress.XtraEditors.TextEdit();
            this._btnChangePassword = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this._grpChangePassword)).BeginInit();
            this._grpChangePassword.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._txtOldPassword.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._txtNewPassword.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._txtConfirmPassword.Properties)).BeginInit();
            this.SuspendLayout();
            //
            // _grpChangePassword
            //
            this._grpChangePassword.Controls.Add(this._lblOldPassword);
            this._grpChangePassword.Controls.Add(this._txtOldPassword);
            this._grpChangePassword.Controls.Add(this._lblNewPassword);
            this._grpChangePassword.Controls.Add(this._txtNewPassword);
            this._grpChangePassword.Controls.Add(this._lblConfirmPassword);
            this._grpChangePassword.Controls.Add(this._txtConfirmPassword);
            this._grpChangePassword.Controls.Add(this._btnChangePassword);
            this._grpChangePassword.Location = new System.Drawing.Point(16, 16);
            this._grpChangePassword.Name = "_grpChangePassword";
            this._grpChangePassword.Size = new System.Drawing.Size(540, 230);
            this._grpChangePassword.TabIndex = 0;
            this._grpChangePassword.Text = "Đổi mật khẩu";
            //
            // _lblOldPassword
            //
            this._lblOldPassword.Location = new System.Drawing.Point(20, 44);
            this._lblOldPassword.Name = "_lblOldPassword";
            this._lblOldPassword.Size = new System.Drawing.Size(80, 16);
            this._lblOldPassword.TabIndex = 0;
            this._lblOldPassword.Text = "Mật khẩu cũ:";
            //
            // _txtOldPassword
            //
            this._txtOldPassword.Location = new System.Drawing.Point(200, 41);
            this._txtOldPassword.Name = "_txtOldPassword";
            this._txtOldPassword.Properties.UseSystemPasswordChar = true;
            this._txtOldPassword.Size = new System.Drawing.Size(310, 24);
            this._txtOldPassword.TabIndex = 1;
            //
            // _lblNewPassword
            //
            this._lblNewPassword.Location = new System.Drawing.Point(20, 84);
            this._lblNewPassword.Name = "_lblNewPassword";
            this._lblNewPassword.Size = new System.Drawing.Size(90, 16);
            this._lblNewPassword.TabIndex = 2;
            this._lblNewPassword.Text = "Mật khẩu mới:";
            //
            // _txtNewPassword
            //
            this._txtNewPassword.Location = new System.Drawing.Point(200, 81);
            this._txtNewPassword.Name = "_txtNewPassword";
            this._txtNewPassword.Properties.UseSystemPasswordChar = true;
            this._txtNewPassword.Size = new System.Drawing.Size(310, 24);
            this._txtNewPassword.TabIndex = 3;
            //
            // _lblConfirmPassword
            //
            this._lblConfirmPassword.Location = new System.Drawing.Point(20, 124);
            this._lblConfirmPassword.Name = "_lblConfirmPassword";
            this._lblConfirmPassword.Size = new System.Drawing.Size(150, 16);
            this._lblConfirmPassword.TabIndex = 4;
            this._lblConfirmPassword.Text = "Nhập lại mật khẩu mới:";
            //
            // _txtConfirmPassword
            //
            this._txtConfirmPassword.Location = new System.Drawing.Point(200, 121);
            this._txtConfirmPassword.Name = "_txtConfirmPassword";
            this._txtConfirmPassword.Properties.UseSystemPasswordChar = true;
            this._txtConfirmPassword.Size = new System.Drawing.Size(310, 24);
            this._txtConfirmPassword.TabIndex = 5;
            //
            // _btnChangePassword
            //
            this._btnChangePassword.Location = new System.Drawing.Point(370, 170);
            this._btnChangePassword.Name = "_btnChangePassword";
            this._btnChangePassword.Size = new System.Drawing.Size(140, 34);
            this._btnChangePassword.TabIndex = 6;
            this._btnChangePassword.Text = "Đổi mật khẩu";
            this._btnChangePassword.Click += new System.EventHandler(this._btnChangePassword_Click);
            //
            // ChangePasswordControl
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this._grpChangePassword);
            this.Name = "ChangePasswordControl";
            this.Size = new System.Drawing.Size(580, 270);
            ((System.ComponentModel.ISupportInitialize)(this._grpChangePassword)).EndInit();
            this._grpChangePassword.ResumeLayout(false);
            this._grpChangePassword.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._txtOldPassword.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._txtNewPassword.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._txtConfirmPassword.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.GroupControl _grpChangePassword;
        private DevExpress.XtraEditors.LabelControl _lblOldPassword;
        private DevExpress.XtraEditors.TextEdit _txtOldPassword;
        private DevExpress.XtraEditors.LabelControl _lblNewPassword;
        private DevExpress.XtraEditors.TextEdit _txtNewPassword;
        private DevExpress.XtraEditors.LabelControl _lblConfirmPassword;
        private DevExpress.XtraEditors.TextEdit _txtConfirmPassword;
        private DevExpress.XtraEditors.SimpleButton _btnChangePassword;
    }
}
