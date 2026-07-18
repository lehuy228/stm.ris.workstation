
namespace STM.MedicalWorkstation.Presentation.Configuration
{
    partial class ServerSettingControl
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
            this._grpServer = new DevExpress.XtraEditors.GroupControl();
            this._lblUrlApiRis = new DevExpress.XtraEditors.LabelControl();
            this._txtUrlApiRis = new DevExpress.XtraEditors.TextEdit();
            this._lblUrlSignatureMysign = new DevExpress.XtraEditors.LabelControl();
            this._txtUrlSignatureMysign = new DevExpress.XtraEditors.TextEdit();
            this._lblUrlPacsServer = new DevExpress.XtraEditors.LabelControl();
            this._txtUrlPacsServer = new DevExpress.XtraEditors.TextEdit();
            this._lblCheckThanhToan = new DevExpress.XtraEditors.LabelControl();
            this._txtCheckThanhToan = new DevExpress.XtraEditors.TextEdit();
            this._btnSave = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this._grpServer)).BeginInit();
            this._grpServer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._txtUrlApiRis.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._txtUrlSignatureMysign.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._txtUrlPacsServer.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._txtCheckThanhToan.Properties)).BeginInit();
            this.SuspendLayout();
            //
            // _grpServer
            //
            this._grpServer.Controls.Add(this._lblUrlApiRis);
            this._grpServer.Controls.Add(this._txtUrlApiRis);
            this._grpServer.Controls.Add(this._lblUrlSignatureMysign);
            this._grpServer.Controls.Add(this._txtUrlSignatureMysign);
            this._grpServer.Controls.Add(this._lblUrlPacsServer);
            this._grpServer.Controls.Add(this._txtUrlPacsServer);
            this._grpServer.Controls.Add(this._lblCheckThanhToan);
            this._grpServer.Controls.Add(this._txtCheckThanhToan);
            this._grpServer.Controls.Add(this._btnSave);
            this._grpServer.Location = new System.Drawing.Point(16, 16);
            this._grpServer.Name = "_grpServer";
            this._grpServer.Size = new System.Drawing.Size(640, 260);
            this._grpServer.TabIndex = 0;
            this._grpServer.Text = "Cài đặt server";
            //
            // _lblUrlApiRis
            //
            this._lblUrlApiRis.Location = new System.Drawing.Point(20, 44);
            this._lblUrlApiRis.Name = "_lblUrlApiRis";
            this._lblUrlApiRis.Size = new System.Drawing.Size(48, 16);
            this._lblUrlApiRis.TabIndex = 0;
            this._lblUrlApiRis.Text = "API RIS:";
            //
            // _txtUrlApiRis
            //
            this._txtUrlApiRis.Location = new System.Drawing.Point(180, 41);
            this._txtUrlApiRis.Name = "_txtUrlApiRis";
            this._txtUrlApiRis.Size = new System.Drawing.Size(430, 24);
            this._txtUrlApiRis.TabIndex = 1;
            //
            // _lblUrlSignatureMysign
            //
            this._lblUrlSignatureMysign.Location = new System.Drawing.Point(20, 84);
            this._lblUrlSignatureMysign.Name = "_lblUrlSignatureMysign";
            this._lblUrlSignatureMysign.Size = new System.Drawing.Size(110, 16);
            this._lblUrlSignatureMysign.TabIndex = 2;
            this._lblUrlSignatureMysign.Text = "Ký số (MySign):";
            //
            // _txtUrlSignatureMysign
            //
            this._txtUrlSignatureMysign.Location = new System.Drawing.Point(180, 81);
            this._txtUrlSignatureMysign.Name = "_txtUrlSignatureMysign";
            this._txtUrlSignatureMysign.Size = new System.Drawing.Size(430, 24);
            this._txtUrlSignatureMysign.TabIndex = 3;
            //
            // _lblUrlPacsServer
            //
            this._lblUrlPacsServer.Location = new System.Drawing.Point(20, 124);
            this._lblUrlPacsServer.Name = "_lblUrlPacsServer";
            this._lblUrlPacsServer.Size = new System.Drawing.Size(80, 16);
            this._lblUrlPacsServer.TabIndex = 4;
            this._lblUrlPacsServer.Text = "PACS server:";
            //
            // _txtUrlPacsServer
            //
            this._txtUrlPacsServer.Location = new System.Drawing.Point(180, 121);
            this._txtUrlPacsServer.Name = "_txtUrlPacsServer";
            this._txtUrlPacsServer.Size = new System.Drawing.Size(430, 24);
            this._txtUrlPacsServer.TabIndex = 5;
            //
            // _lblCheckThanhToan
            //
            this._lblCheckThanhToan.Location = new System.Drawing.Point(20, 164);
            this._lblCheckThanhToan.Name = "_lblCheckThanhToan";
            this._lblCheckThanhToan.Size = new System.Drawing.Size(120, 16);
            this._lblCheckThanhToan.TabIndex = 6;
            this._lblCheckThanhToan.Text = "Check thanh toán:";
            //
            // _txtCheckThanhToan
            //
            this._txtCheckThanhToan.Location = new System.Drawing.Point(180, 161);
            this._txtCheckThanhToan.Name = "_txtCheckThanhToan";
            this._txtCheckThanhToan.Size = new System.Drawing.Size(430, 24);
            this._txtCheckThanhToan.TabIndex = 7;
            //
            // _btnSave
            //
            this._btnSave.Location = new System.Drawing.Point(490, 205);
            this._btnSave.Name = "_btnSave";
            this._btnSave.Size = new System.Drawing.Size(120, 34);
            this._btnSave.TabIndex = 8;
            this._btnSave.Text = "Lưu cấu hình";
            this._btnSave.Click += new System.EventHandler(this._btnSave_Click);
            //
            // ServerSettingControl
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this._grpServer);
            this.Name = "ServerSettingControl";
            this.Size = new System.Drawing.Size(680, 300);
            this.Load += new System.EventHandler(this.ServerSettingControl_Load);
            ((System.ComponentModel.ISupportInitialize)(this._grpServer)).EndInit();
            this._grpServer.ResumeLayout(false);
            this._grpServer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._txtUrlApiRis.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._txtUrlSignatureMysign.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._txtUrlPacsServer.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._txtCheckThanhToan.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.GroupControl _grpServer;
        private DevExpress.XtraEditors.LabelControl _lblUrlApiRis;
        private DevExpress.XtraEditors.TextEdit _txtUrlApiRis;
        private DevExpress.XtraEditors.LabelControl _lblUrlSignatureMysign;
        private DevExpress.XtraEditors.TextEdit _txtUrlSignatureMysign;
        private DevExpress.XtraEditors.LabelControl _lblUrlPacsServer;
        private DevExpress.XtraEditors.TextEdit _txtUrlPacsServer;
        private DevExpress.XtraEditors.LabelControl _lblCheckThanhToan;
        private DevExpress.XtraEditors.TextEdit _txtCheckThanhToan;
        private DevExpress.XtraEditors.SimpleButton _btnSave;
    }
}
