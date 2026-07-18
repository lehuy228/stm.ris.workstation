
namespace STM.MedicalWorkstation.Presentation.Configuration
{
    partial class EditStudyPacs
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditStudyPacs));
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this._cbbAccesNum = new DevExpress.XtraEditors.ComboBoxEdit();
            this._btnAsync = new DevExpress.XtraEditors.SimpleButton();
            this._cbbGender = new DevExpress.XtraEditors.ComboBoxEdit();
            this._btnModify = new DevExpress.XtraEditors.SimpleButton();
            this._btnClose = new DevExpress.XtraEditors.SimpleButton();
            this._txKTV = new DevExpress.XtraEditors.TextEdit();
            this._txPatientName = new DevExpress.XtraEditors.TextEdit();
            this._txPatientId = new DevExpress.XtraEditors.TextEdit();
            this._datePatient = new DevExpress.XtraEditors.DateEdit();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._cbbAccesNum.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._cbbGender.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._txKTV.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._txPatientName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._txPatientId.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._datePatient.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._datePatient.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // panelControl1
            // 
            this.panelControl1.Controls.Add(this._cbbAccesNum);
            this.panelControl1.Controls.Add(this._btnAsync);
            this.panelControl1.Controls.Add(this._cbbGender);
            this.panelControl1.Controls.Add(this._btnModify);
            this.panelControl1.Controls.Add(this._btnClose);
            this.panelControl1.Controls.Add(this._txKTV);
            this.panelControl1.Controls.Add(this._txPatientName);
            this.panelControl1.Controls.Add(this._txPatientId);
            this.panelControl1.Controls.Add(this._datePatient);
            this.panelControl1.Controls.Add(this.label6);
            this.panelControl1.Controls.Add(this.label5);
            this.panelControl1.Controls.Add(this.label4);
            this.panelControl1.Controls.Add(this.label3);
            this.panelControl1.Controls.Add(this.label2);
            this.panelControl1.Controls.Add(this.label1);
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelControl1.Location = new System.Drawing.Point(0, 0);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(523, 293);
            this.panelControl1.TabIndex = 0;
            // 
            // _cbbAccesNum
            // 
            this._cbbAccesNum.Location = new System.Drawing.Point(166, 151);
            this._cbbAccesNum.Name = "_cbbAccesNum";
            this._cbbAccesNum.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._cbbAccesNum.Properties.Appearance.Options.UseFont = true;
            this._cbbAccesNum.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this._cbbAccesNum.Size = new System.Drawing.Size(260, 28);
            this._cbbAccesNum.TabIndex = 16;
            // 
            // _btnAsync
            // 
            this._btnAsync.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btnAsync.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("_btnAsync.ImageOptions.Image")));
            this._btnAsync.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter;
            this._btnAsync.Location = new System.Drawing.Point(432, 150);
            this._btnAsync.Name = "_btnAsync";
            this._btnAsync.Size = new System.Drawing.Size(72, 29);
            this._btnAsync.TabIndex = 15;
            this._btnAsync.Click += new System.EventHandler(this._btnAsync_Click);
            // 
            // _cbbGender
            // 
            this._cbbGender.Location = new System.Drawing.Point(166, 114);
            this._cbbGender.Name = "_cbbGender";
            this._cbbGender.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._cbbGender.Properties.Appearance.Options.UseFont = true;
            this._cbbGender.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this._cbbGender.Properties.Items.AddRange(new object[] {
            "Nam",
            "Nữ",
            "Khác"});
            this._cbbGender.Size = new System.Drawing.Size(125, 28);
            this._cbbGender.TabIndex = 14;
            // 
            // _btnModify
            // 
            this._btnModify.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btnModify.Location = new System.Drawing.Point(310, 252);
            this._btnModify.Name = "_btnModify";
            this._btnModify.Size = new System.Drawing.Size(94, 29);
            this._btnModify.TabIndex = 13;
            this._btnModify.Text = "Xác nhận";
            this._btnModify.Click += new System.EventHandler(this._btnModify_Click);
            // 
            // _btnClose
            // 
            this._btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btnClose.Location = new System.Drawing.Point(410, 252);
            this._btnClose.Name = "_btnClose";
            this._btnClose.Size = new System.Drawing.Size(94, 29);
            this._btnClose.TabIndex = 12;
            this._btnClose.Text = "Đóng";
            this._btnClose.Click += new System.EventHandler(this._btnClose_Click);
            // 
            // _txKTV
            // 
            this._txKTV.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this._txKTV.Location = new System.Drawing.Point(166, 185);
            this._txKTV.Name = "_txKTV";
            this._txKTV.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txKTV.Properties.Appearance.Options.UseFont = true;
            this._txKTV.Size = new System.Drawing.Size(338, 28);
            this._txKTV.TabIndex = 11;
            // 
            // _txPatientName
            // 
            this._txPatientName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this._txPatientName.Location = new System.Drawing.Point(166, 80);
            this._txPatientName.Name = "_txPatientName";
            this._txPatientName.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txPatientName.Properties.Appearance.Options.UseFont = true;
            this._txPatientName.Size = new System.Drawing.Size(338, 28);
            this._txPatientName.TabIndex = 8;
            // 
            // _txPatientId
            // 
            this._txPatientId.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this._txPatientId.Location = new System.Drawing.Point(166, 45);
            this._txPatientId.Name = "_txPatientId";
            this._txPatientId.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txPatientId.Properties.Appearance.Options.UseFont = true;
            this._txPatientId.Size = new System.Drawing.Size(338, 28);
            this._txPatientId.TabIndex = 7;
            // 
            // _datePatient
            // 
            this._datePatient.EditValue = null;
            this._datePatient.Location = new System.Drawing.Point(166, 10);
            this._datePatient.Name = "_datePatient";
            this._datePatient.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._datePatient.Properties.Appearance.Options.UseFont = true;
            this._datePatient.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this._datePatient.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this._datePatient.Properties.DisplayFormat.FormatString = "dd/MM/yyyy";
            this._datePatient.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this._datePatient.Properties.EditFormat.FormatString = "dd/MM/yyyy";
            this._datePatient.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this._datePatient.Size = new System.Drawing.Size(338, 28);
            this._datePatient.TabIndex = 6;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(13, 187);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(113, 21);
            this.label6.TabIndex = 5;
            this.label6.Text = "Kỹ thuật viên:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(13, 155);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(101, 21);
            this.label5.TabIndex = 4;
            this.label5.Text = "Mã chỉ định:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(13, 120);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 21);
            this.label4.TabIndex = 3;
            this.label4.Text = "Giới tính:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(13, 83);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(126, 21);
            this.label3.TabIndex = 2;
            this.label3.Text = "Tên bệnh nhân:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(13, 48);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(120, 21);
            this.label2.TabIndex = 1;
            this.label2.Text = "Mã bệnh nhân:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(13, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ngày sinh:";
            // 
            // EditStudyPacs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(523, 293);
            this.Controls.Add(this.panelControl1);
            this.Name = "EditStudyPacs";
            this.Text = "EditStudyPacs";
            this.Load += new System.EventHandler(this.EditStudyPacs_Load);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            this.panelControl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._cbbAccesNum.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._cbbGender.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._txKTV.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._txPatientName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._txPatientId.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._datePatient.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._datePatient.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl panelControl1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private DevExpress.XtraEditors.ComboBoxEdit _cbbGender;
        private DevExpress.XtraEditors.SimpleButton _btnModify;
        private DevExpress.XtraEditors.SimpleButton _btnClose;
        private DevExpress.XtraEditors.TextEdit _txKTV;
        private DevExpress.XtraEditors.TextEdit _txPatientName;
        private DevExpress.XtraEditors.TextEdit _txPatientId;
        private DevExpress.XtraEditors.DateEdit _datePatient;
        private DevExpress.XtraEditors.ComboBoxEdit _cbbAccesNum;
        private DevExpress.XtraEditors.SimpleButton _btnAsync;
    }
}