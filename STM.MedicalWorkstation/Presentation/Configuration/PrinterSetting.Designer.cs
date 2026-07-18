
namespace STM.MedicalWorkstation.Presentation.Configuration
{
    partial class PrinterSetting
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PrinterSetting));
            this._btnSave = new DevExpress.XtraEditors.SimpleButton();
            this._btnCancel = new DevExpress.XtraEditors.SimpleButton();
            this.groupControl1 = new DevExpress.XtraEditors.GroupControl();
            this._gridPrinters = new DevExpress.XtraGrid.GridControl();
            this._gridViewPrinters = new DevExpress.XtraGrid.Views.Grid.GridView();
            this._gridColumnAETitle = new DevExpress.XtraGrid.Columns.GridColumn();
            this._gridColumnHostname = new DevExpress.XtraGrid.Columns.GridColumn();
            this._gridColumnPort = new DevExpress.XtraGrid.Columns.GridColumn();
            this._gridColumnDescription = new DevExpress.XtraGrid.Columns.GridColumn();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this._btnAdd = new DevExpress.XtraEditors.SimpleButton();
            this._btnECHO = new DevExpress.XtraEditors.SimpleButton();
            this._btnDelete = new DevExpress.XtraEditors.SimpleButton();
            this.panelControl2 = new DevExpress.XtraEditors.PanelControl();
            this.panelControl3 = new DevExpress.XtraEditors.PanelControl();
            this.groupControl2 = new DevExpress.XtraEditors.GroupControl();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this._txCallingAETitle = new DevExpress.XtraEditors.TextEdit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).BeginInit();
            this.groupControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._gridPrinters)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._gridViewPrinters)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).BeginInit();
            this.panelControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl3)).BeginInit();
            this.panelControl3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl2)).BeginInit();
            this.groupControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._txCallingAETitle.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // _btnSave
            // 
            this._btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnSave.Location = new System.Drawing.Point(405, 5);
            this._btnSave.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this._btnSave.Name = "_btnSave";
            this._btnSave.Size = new System.Drawing.Size(81, 24);
            this._btnSave.TabIndex = 3;
            this._btnSave.Text = "Lưu";
            this._btnSave.Click += new System.EventHandler(this._btnSave_Click);
            // 
            // _btnCancel
            // 
            this._btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnCancel.Location = new System.Drawing.Point(490, 5);
            this._btnCancel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this._btnCancel.Name = "_btnCancel";
            this._btnCancel.Size = new System.Drawing.Size(81, 24);
            this._btnCancel.TabIndex = 2;
            this._btnCancel.Text = "Thoát";
            this._btnCancel.Click += new System.EventHandler(this._btnCancel_Click);
            // 
            // groupControl1
            // 
            this.groupControl1.Controls.Add(this._gridPrinters);
            this.groupControl1.Controls.Add(this.panelControl1);
            this.groupControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupControl1.Location = new System.Drawing.Point(7, 61);
            this.groupControl1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            this.groupControl1.LookAndFeel.UseDefaultLookAndFeel = false;
            this.groupControl1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupControl1.Name = "groupControl1";
            this.groupControl1.Size = new System.Drawing.Size(562, 257);
            this.groupControl1.TabIndex = 2;
            this.groupControl1.Text = "Cài đặt máy in FILM";
            // 
            // _gridPrinters
            // 
            this._gridPrinters.Dock = System.Windows.Forms.DockStyle.Fill;
            this._gridPrinters.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this._gridPrinters.Location = new System.Drawing.Point(3, 18);
            this._gridPrinters.MainView = this._gridViewPrinters;
            this._gridPrinters.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this._gridPrinters.Name = "_gridPrinters";
            this._gridPrinters.Size = new System.Drawing.Size(556, 204);
            this._gridPrinters.TabIndex = 2;
            this._gridPrinters.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this._gridViewPrinters});
            // 
            // _gridViewPrinters
            // 
            this._gridViewPrinters.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this._gridColumnAETitle,
            this._gridColumnHostname,
            this._gridColumnPort,
            this._gridColumnDescription});
            this._gridViewPrinters.DetailHeight = 284;
            this._gridViewPrinters.GridControl = this._gridPrinters;
            this._gridViewPrinters.Name = "_gridViewPrinters";
            this._gridViewPrinters.OptionsView.ShowGroupPanel = false;
            this._gridViewPrinters.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this._gridViewPrinters_FocusedRowChanged);
            this._gridViewPrinters.CellValueChanged += new DevExpress.XtraGrid.Views.Base.CellValueChangedEventHandler(this._gridViewPrinters_CellValueChanged);
            // 
            // _gridColumnAETitle
            // 
            this._gridColumnAETitle.Caption = "AETitle";
            this._gridColumnAETitle.FieldName = "AETitle";
            this._gridColumnAETitle.MinWidth = 21;
            this._gridColumnAETitle.Name = "_gridColumnAETitle";
            this._gridColumnAETitle.Visible = true;
            this._gridColumnAETitle.VisibleIndex = 0;
            this._gridColumnAETitle.Width = 81;
            // 
            // _gridColumnHostname
            // 
            this._gridColumnHostname.Caption = "Địa chỉ IP";
            this._gridColumnHostname.FieldName = "Hostname";
            this._gridColumnHostname.MinWidth = 21;
            this._gridColumnHostname.Name = "_gridColumnHostname";
            this._gridColumnHostname.Visible = true;
            this._gridColumnHostname.VisibleIndex = 1;
            this._gridColumnHostname.Width = 81;
            // 
            // _gridColumnPort
            // 
            this._gridColumnPort.Caption = "Cổng";
            this._gridColumnPort.FieldName = "Port";
            this._gridColumnPort.MinWidth = 21;
            this._gridColumnPort.Name = "_gridColumnPort";
            this._gridColumnPort.Visible = true;
            this._gridColumnPort.VisibleIndex = 2;
            this._gridColumnPort.Width = 81;
            // 
            // _gridColumnDescription
            // 
            this._gridColumnDescription.Caption = "Ghi chú";
            this._gridColumnDescription.FieldName = "Description";
            this._gridColumnDescription.MinWidth = 21;
            this._gridColumnDescription.Name = "_gridColumnDescription";
            this._gridColumnDescription.Visible = true;
            this._gridColumnDescription.VisibleIndex = 3;
            this._gridColumnDescription.Width = 81;
            // 
            // panelControl1
            // 
            this.panelControl1.Controls.Add(this._btnAdd);
            this.panelControl1.Controls.Add(this._btnECHO);
            this.panelControl1.Controls.Add(this._btnDelete);
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelControl1.Location = new System.Drawing.Point(3, 222);
            this.panelControl1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            this.panelControl1.LookAndFeel.UseDefaultLookAndFeel = false;
            this.panelControl1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(556, 32);
            this.panelControl1.TabIndex = 1;
            // 
            // _btnAdd
            // 
            this._btnAdd.Location = new System.Drawing.Point(5, 5);
            this._btnAdd.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this._btnAdd.Name = "_btnAdd";
            this._btnAdd.Size = new System.Drawing.Size(81, 24);
            this._btnAdd.TabIndex = 2;
            this._btnAdd.Text = "Thêm";
            this._btnAdd.Click += new System.EventHandler(this._btnAdd_Click);
            // 
            // _btnECHO
            // 
            this._btnECHO.Enabled = false;
            this._btnECHO.Location = new System.Drawing.Point(177, 5);
            this._btnECHO.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this._btnECHO.Name = "_btnECHO";
            this._btnECHO.Size = new System.Drawing.Size(81, 24);
            this._btnECHO.TabIndex = 1;
            this._btnECHO.Text = "Thử kết nối";
            this._btnECHO.Click += new System.EventHandler(this._btnECHO_Click);
            // 
            // _btnDelete
            // 
            this._btnDelete.Enabled = false;
            this._btnDelete.Location = new System.Drawing.Point(91, 5);
            this._btnDelete.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this._btnDelete.Name = "_btnDelete";
            this._btnDelete.Size = new System.Drawing.Size(81, 24);
            this._btnDelete.TabIndex = 0;
            this._btnDelete.Text = "Xóa";
            this._btnDelete.Click += new System.EventHandler(this._btnDelete_Click);
            // 
            // panelControl2
            // 
            this.panelControl2.Controls.Add(this._btnSave);
            this.panelControl2.Controls.Add(this._btnCancel);
            this.panelControl2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelControl2.Location = new System.Drawing.Point(0, 325);
            this.panelControl2.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            this.panelControl2.LookAndFeel.UseDefaultLookAndFeel = false;
            this.panelControl2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panelControl2.Name = "panelControl2";
            this.panelControl2.Size = new System.Drawing.Size(576, 32);
            this.panelControl2.TabIndex = 3;
            // 
            // panelControl3
            // 
            this.panelControl3.Controls.Add(this.groupControl1);
            this.panelControl3.Controls.Add(this.groupControl2);
            this.panelControl3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelControl3.Location = new System.Drawing.Point(0, 0);
            this.panelControl3.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            this.panelControl3.LookAndFeel.UseDefaultLookAndFeel = false;
            this.panelControl3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panelControl3.Name = "panelControl3";
            this.panelControl3.Padding = new System.Windows.Forms.Padding(4);
            this.panelControl3.Size = new System.Drawing.Size(576, 325);
            this.panelControl3.TabIndex = 4;
            // 
            // groupControl2
            // 
            this.groupControl2.Controls.Add(this._txCallingAETitle);
            this.groupControl2.Controls.Add(this.labelControl1);
            this.groupControl2.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupControl2.Location = new System.Drawing.Point(7, 7);
            this.groupControl2.Name = "groupControl2";
            this.groupControl2.Size = new System.Drawing.Size(562, 54);
            this.groupControl2.TabIndex = 3;
            this.groupControl2.Text = "Cài đặt AETitle";
            // 
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(8, 25);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(71, 13);
            this.labelControl1.TabIndex = 0;
            this.labelControl1.Text = "Calling AETitle:";
            // 
            // _txCallingAETitle
            // 
            this._txCallingAETitle.Location = new System.Drawing.Point(85, 19);
            this._txCallingAETitle.Name = "_txCallingAETitle";
            this._txCallingAETitle.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txCallingAETitle.Properties.Appearance.Options.UseFont = true;
            this._txCallingAETitle.Size = new System.Drawing.Size(176, 24);
            this._txCallingAETitle.TabIndex = 1;
            // 
            // PrinterSetting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(576, 357);
            this.Controls.Add(this.panelControl3);
            this.Controls.Add(this.panelControl2);
            this.IconOptions.Image = ((System.Drawing.Image)(resources.GetObject("PrinterSetting.IconOptions.Image")));
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PrinterSetting";
            this.Text = "Cài đặt";
            this.Load += new System.EventHandler(this.PrinterSetting_Load);
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).EndInit();
            this.groupControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._gridPrinters)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._gridViewPrinters)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).EndInit();
            this.panelControl2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl3)).EndInit();
            this.panelControl3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.groupControl2)).EndInit();
            this.groupControl2.ResumeLayout(false);
            this.groupControl2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._txCallingAETitle.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private DevExpress.XtraEditors.GroupControl groupControl1;
        private DevExpress.XtraGrid.GridControl _gridPrinters;
        private DevExpress.XtraGrid.Views.Grid.GridView _gridViewPrinters;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraEditors.SimpleButton _btnSave;
        private DevExpress.XtraEditors.SimpleButton _btnCancel;
        private DevExpress.XtraGrid.Columns.GridColumn _gridColumnAETitle;
        private DevExpress.XtraGrid.Columns.GridColumn _gridColumnHostname;
        private DevExpress.XtraGrid.Columns.GridColumn _gridColumnPort;
        private DevExpress.XtraGrid.Columns.GridColumn _gridColumnDescription;
        private DevExpress.XtraEditors.SimpleButton _btnECHO;
        private DevExpress.XtraEditors.SimpleButton _btnDelete;
        private DevExpress.XtraEditors.PanelControl panelControl2;
        private DevExpress.XtraEditors.PanelControl panelControl3;
        private DevExpress.XtraEditors.SimpleButton _btnAdd;
        private DevExpress.XtraEditors.GroupControl groupControl2;
        private DevExpress.XtraEditors.TextEdit _txCallingAETitle;
        private DevExpress.XtraEditors.LabelControl labelControl1;
    }
}
