
namespace STM.MedicalWorkstation.Presentation.Configuration
{
    partial class SettingControl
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
            this._panelNav = new DevExpress.XtraEditors.PanelControl();
            this._btnNavPassword = new DevExpress.XtraEditors.SimpleButton();
            this._btnNavServer = new DevExpress.XtraEditors.SimpleButton();
            this._btnNavShortcut = new DevExpress.XtraEditors.SimpleButton();
            this._btnNavTemplate = new DevExpress.XtraEditors.SimpleButton();
            this._panelContent = new DevExpress.XtraEditors.PanelControl();
            ((System.ComponentModel.ISupportInitialize)(this._panelNav)).BeginInit();
            this._panelNav.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._panelContent)).BeginInit();
            this.SuspendLayout();
            //
            // _panelNav
            //
            this._panelNav.Controls.Add(this._btnNavPassword);
            this._panelNav.Controls.Add(this._btnNavServer);
            this._panelNav.Controls.Add(this._btnNavShortcut);
            this._panelNav.Controls.Add(this._btnNavTemplate);
            this._panelNav.Dock = System.Windows.Forms.DockStyle.Left;
            this._panelNav.Location = new System.Drawing.Point(0, 0);
            this._panelNav.Name = "_panelNav";
            this._panelNav.Size = new System.Drawing.Size(230, 800);
            this._panelNav.TabIndex = 0;
            //
            // _btnNavTemplate
            //
            this._btnNavTemplate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this._btnNavTemplate.Appearance.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this._btnNavTemplate.Appearance.Options.UseFont = true;
            this._btnNavTemplate.Location = new System.Drawing.Point(8, 12);
            this._btnNavTemplate.Name = "_btnNavTemplate";
            this._btnNavTemplate.Size = new System.Drawing.Size(214, 44);
            this._btnNavTemplate.TabIndex = 0;
            this._btnNavTemplate.Text = "Mẫu kết luận";
            this._btnNavTemplate.Click += new System.EventHandler(this.NavButton_Click);
            //
            // _btnNavShortcut
            //
            this._btnNavShortcut.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this._btnNavShortcut.Appearance.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this._btnNavShortcut.Appearance.Options.UseFont = true;
            this._btnNavShortcut.Location = new System.Drawing.Point(8, 64);
            this._btnNavShortcut.Name = "_btnNavShortcut";
            this._btnNavShortcut.Size = new System.Drawing.Size(214, 44);
            this._btnNavShortcut.TabIndex = 1;
            this._btnNavShortcut.Text = "Cài đặt phím tắt";
            this._btnNavShortcut.Click += new System.EventHandler(this.NavButton_Click);
            //
            // _btnNavServer
            //
            this._btnNavServer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this._btnNavServer.Appearance.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this._btnNavServer.Appearance.Options.UseFont = true;
            this._btnNavServer.Location = new System.Drawing.Point(8, 116);
            this._btnNavServer.Name = "_btnNavServer";
            this._btnNavServer.Size = new System.Drawing.Size(214, 44);
            this._btnNavServer.TabIndex = 2;
            this._btnNavServer.Text = "Cài đặt server";
            this._btnNavServer.Click += new System.EventHandler(this.NavButton_Click);
            //
            // _btnNavPassword
            //
            this._btnNavPassword.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this._btnNavPassword.Appearance.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this._btnNavPassword.Appearance.Options.UseFont = true;
            this._btnNavPassword.Location = new System.Drawing.Point(8, 168);
            this._btnNavPassword.Name = "_btnNavPassword";
            this._btnNavPassword.Size = new System.Drawing.Size(214, 44);
            this._btnNavPassword.TabIndex = 3;
            this._btnNavPassword.Text = "Đổi mật khẩu";
            this._btnNavPassword.Click += new System.EventHandler(this.NavButton_Click);
            //
            // _panelContent
            //
            this._panelContent.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this._panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this._panelContent.Location = new System.Drawing.Point(230, 0);
            this._panelContent.Name = "_panelContent";
            this._panelContent.Size = new System.Drawing.Size(970, 800);
            this._panelContent.TabIndex = 1;
            //
            // SettingControl
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this._panelContent);
            this.Controls.Add(this._panelNav);
            this.Name = "SettingControl";
            this.Size = new System.Drawing.Size(1200, 800);
            this.Load += new System.EventHandler(this.SettingControl_Load);
            ((System.ComponentModel.ISupportInitialize)(this._panelNav)).EndInit();
            this._panelNav.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._panelContent)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl _panelNav;
        private DevExpress.XtraEditors.SimpleButton _btnNavTemplate;
        private DevExpress.XtraEditors.SimpleButton _btnNavShortcut;
        private DevExpress.XtraEditors.SimpleButton _btnNavServer;
        private DevExpress.XtraEditors.SimpleButton _btnNavPassword;
        private DevExpress.XtraEditors.PanelControl _panelContent;
    }
}
