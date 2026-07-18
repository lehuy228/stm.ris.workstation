
namespace STM.MedicalWorkstation.Presentation.Configuration
{
    partial class SignatureForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this._btnBrowser = new DevExpress.XtraEditors.SimpleButton();
            this._btnAdd = new DevExpress.XtraEditors.SimpleButton();
            this._btnClose = new DevExpress.XtraEditors.SimpleButton();
            this._btnSave = new DevExpress.XtraEditors.SimpleButton();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this._txMaBS = new DevExpress.XtraEditors.TextEdit();
            this._txCCCD = new DevExpress.XtraEditors.TextEdit();
            this._txTenBS = new DevExpress.XtraEditors.TextEdit();
            this._picSign = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._txMaBS.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._txCCCD.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._txTenBS.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._picSign)).BeginInit();
            this.SuspendLayout();
            // 
            // panelControl1
            // 
            this.panelControl1.Controls.Add(this._btnBrowser);
            this.panelControl1.Controls.Add(this._btnAdd);
            this.panelControl1.Controls.Add(this._btnClose);
            this.panelControl1.Controls.Add(this._btnSave);
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelControl1.Location = new System.Drawing.Point(0, 296);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(400, 37);
            this.panelControl1.TabIndex = 0;
            // 
            // _btnBrowser
            // 
            this._btnBrowser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnBrowser.Location = new System.Drawing.Point(59, 5);
            this._btnBrowser.Name = "_btnBrowser";
            this._btnBrowser.Size = new System.Drawing.Size(71, 27);
            this._btnBrowser.TabIndex = 3;
            this._btnBrowser.Text = "...";
            this._btnBrowser.Click += new System.EventHandler(this._btnBrowser_Click);
            // 
            // _btnAdd
            // 
            this._btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnAdd.ImageOptions.Image = global::STM.MedicalWorkstation.Properties.Resources.apply_16x16;
            this._btnAdd.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter;
            this._btnAdd.Location = new System.Drawing.Point(136, 5);
            this._btnAdd.Name = "_btnAdd";
            this._btnAdd.Size = new System.Drawing.Size(78, 27);
            this._btnAdd.TabIndex = 2;
            this._btnAdd.Text = "Thêm";
            this._btnAdd.Click += new System.EventHandler(this._btnAdd_Click);
            // 
            // _btnClose
            // 
            this._btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnClose.ImageOptions.Image = global::STM.MedicalWorkstation.Properties.Resources.cancel_16x16;
            this._btnClose.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter;
            this._btnClose.Location = new System.Drawing.Point(220, 5);
            this._btnClose.Name = "_btnClose";
            this._btnClose.Size = new System.Drawing.Size(81, 27);
            this._btnClose.TabIndex = 1;
            this._btnClose.Text = "Đóng";
            this._btnClose.Click += new System.EventHandler(this._btnClose_Click);
            // 
            // _btnSave
            // 
            this._btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnSave.ImageOptions.Image = global::STM.MedicalWorkstation.Properties.Resources.save_16x16;
            this._btnSave.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter;
            this._btnSave.Location = new System.Drawing.Point(307, 5);
            this._btnSave.Name = "_btnSave";
            this._btnSave.Size = new System.Drawing.Size(76, 27);
            this._btnSave.TabIndex = 0;
            this._btnSave.Text = "Lưu";
            this._btnSave.Click += new System.EventHandler(this._btnSave_Click);
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(12, 12);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(78, 21);
            this.labelControl1.TabIndex = 1;
            this.labelControl1.Text = "Mã Bác Sĩ:";
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Location = new System.Drawing.Point(12, 46);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(48, 21);
            this.labelControl2.TabIndex = 2;
            this.labelControl2.Text = "CCCD:";
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(12, 80);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(84, 21);
            this.labelControl3.TabIndex = 3;
            this.labelControl3.Text = "Tên Bác Sĩ:";
            // 
            // labelControl4
            // 
            this.labelControl4.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl4.Appearance.Options.UseFont = true;
            this.labelControl4.Location = new System.Drawing.Point(12, 114);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(56, 21);
            this.labelControl4.TabIndex = 4;
            this.labelControl4.Text = "Chữ ký:";
            // 
            // _txMaBS
            // 
            this._txMaBS.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this._txMaBS.Location = new System.Drawing.Point(105, 9);
            this._txMaBS.Name = "_txMaBS";
            this._txMaBS.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txMaBS.Properties.Appearance.Options.UseFont = true;
            this._txMaBS.Size = new System.Drawing.Size(278, 28);
            this._txMaBS.TabIndex = 6;
            // 
            // _txCCCD
            // 
            this._txCCCD.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this._txCCCD.Location = new System.Drawing.Point(105, 43);
            this._txCCCD.Name = "_txCCCD";
            this._txCCCD.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txCCCD.Properties.Appearance.Options.UseFont = true;
            this._txCCCD.Size = new System.Drawing.Size(278, 28);
            this._txCCCD.TabIndex = 7;
            // 
            // _txTenBS
            // 
            this._txTenBS.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this._txTenBS.Location = new System.Drawing.Point(105, 77);
            this._txTenBS.Name = "_txTenBS";
            this._txTenBS.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txTenBS.Properties.Appearance.Options.UseFont = true;
            this._txTenBS.Size = new System.Drawing.Size(278, 28);
            this._txTenBS.TabIndex = 8;
            // 
            // _picSign
            // 
            this._picSign.Location = new System.Drawing.Point(12, 141);
            this._picSign.Name = "_picSign";
            this._picSign.Size = new System.Drawing.Size(371, 139);
            this._picSign.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this._picSign.TabIndex = 9;
            this._picSign.TabStop = false;
            // 
            // SignatureForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 333);
            this.Controls.Add(this._picSign);
            this.Controls.Add(this._txTenBS);
            this.Controls.Add(this._txCCCD);
            this.Controls.Add(this._txMaBS);
            this.Controls.Add(this.labelControl4);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.panelControl1);
            this.Name = "SignatureForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thêm mới chữ ký";
            this.Load += new System.EventHandler(this.SignatureForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._txMaBS.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._txCCCD.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._txTenBS.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._picSign)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.SimpleButton _btnBrowser;
        private DevExpress.XtraEditors.SimpleButton _btnAdd;
        private DevExpress.XtraEditors.SimpleButton _btnClose;
        private DevExpress.XtraEditors.SimpleButton _btnSave;
        private DevExpress.XtraEditors.TextEdit _txMaBS;
        private DevExpress.XtraEditors.TextEdit _txCCCD;
        private DevExpress.XtraEditors.TextEdit _txTenBS;
        private System.Windows.Forms.PictureBox _picSign;
    }
}