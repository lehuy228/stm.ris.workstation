namespace STM.MedicalWorkstation.Presentation.Controls
{
    partial class OrthancControl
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OrthancControl));
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this._cbDateRange = new DevExpress.XtraEditors.ComboBoxEdit();
            this._dateFrom = new DevExpress.XtraEditors.DateEdit();
            this._dateTo = new DevExpress.XtraEditors.DateEdit();
            this._ccbModalities = new DevExpress.XtraEditors.CheckedComboBoxEdit();
            this.labelControl6 = new DevExpress.XtraEditors.LabelControl();
            this._txPatientName = new DevExpress.XtraEditors.TextEdit();
            this._txAccession = new DevExpress.XtraEditors.TextEdit();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this._txPatientID = new DevExpress.XtraEditors.TextEdit();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this._btnSearch = new DevExpress.XtraEditors.SimpleButton();
            this._cbCountResult = new DevExpress.XtraEditors.ComboBoxEdit();
            this.labelControl9 = new DevExpress.XtraEditors.LabelControl();
            this.groupControl5 = new DevExpress.XtraEditors.GroupControl();
            this._gridStudyList = new DevExpress.XtraGrid.GridControl();
            this._gridViewStudyList = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumnStudyID = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumnPatientID = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumnPatientName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumnPatientDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumnPatientSex = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumnStudyDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumnModalitiesInStudy = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumnAccessionNumber = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumnReferDr = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumnPatientDescription = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumnStudyInstanceUID = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this._gridContextMenuPACS = new System.Windows.Forms.ContextMenuStrip(this.components);
            this._tsmOpenConclusion = new System.Windows.Forms.ToolStripMenuItem();
            this._tsmOpenViewer = new System.Windows.Forms.ToolStripMenuItem();
            this._tsmPrintFilm = new System.Windows.Forms.ToolStripMenuItem();
            this._tsmSuaCaChup = new System.Windows.Forms.ToolStripMenuItem();
            this._tsmSuaBN = new System.Windows.Forms.ToolStripMenuItem();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.tablePanel1 = new DevExpress.Utils.Layout.TablePanel();
            this.tablePanel4 = new DevExpress.Utils.Layout.TablePanel();
            this.tablePanel3 = new DevExpress.Utils.Layout.TablePanel();
            this.tablePanel5 = new DevExpress.Utils.Layout.TablePanel();
            this.tablePanel2 = new DevExpress.Utils.Layout.TablePanel();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._cbDateRange.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._dateFrom.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._dateFrom.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._dateTo.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._dateTo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._ccbModalities.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._txPatientName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._txAccession.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._txPatientID.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._cbCountResult.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl5)).BeginInit();
            this.groupControl5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._gridStudyList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._gridViewStudyList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            this._gridContextMenuPACS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tablePanel1)).BeginInit();
            this.tablePanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tablePanel4)).BeginInit();
            this.tablePanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tablePanel3)).BeginInit();
            this.tablePanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tablePanel5)).BeginInit();
            this.tablePanel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tablePanel2)).BeginInit();
            this.tablePanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel3
            // 
            this.tablePanel3.SetColumn(this.tableLayoutPanel3, 1);
            this.tableLayoutPanel3.ColumnCount = 3;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 37.59399F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34.25F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 28.25F));
            this.tableLayoutPanel3.Controls.Add(this._cbDateRange, 2, 0);
            this.tableLayoutPanel3.Controls.Add(this._dateFrom, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this._dateTo, 1, 0);
            this.tableLayoutPanel3.Location = new System.Drawing.Point(114, 34);
            this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tablePanel3.SetRow(this.tableLayoutPanel3, 1);
            this.tableLayoutPanel3.RowCount = 1;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(279, 35);
            this.tableLayoutPanel3.TabIndex = 14;
            // 
            // _cbDateRange
            // 
            this._cbDateRange.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cbDateRange.EditValue = "Hôm nay";
            this._cbDateRange.Location = new System.Drawing.Point(203, 4);
            this._cbDateRange.Margin = new System.Windows.Forms.Padding(4, 4, 0, 0);
            this._cbDateRange.Name = "_cbDateRange";
            this._cbDateRange.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._cbDateRange.Properties.Appearance.Options.UseFont = true;
            this._cbDateRange.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this._cbDateRange.Properties.Items.AddRange(new object[] {
            "Hôm nay",
            "Hôm qua",
            "3 ngày qua",
            "7 ngày qua",
            "30 ngày qua",
            "Tuần này",
            "Tuần trước",
            "Tháng này",
            "Tháng trước",
            "Tùy chọn"});
            this._cbDateRange.Properties.Padding = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this._cbDateRange.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this._cbDateRange.Size = new System.Drawing.Size(76, 29);
            this._cbDateRange.TabIndex = 0;
            this._cbDateRange.SelectedIndexChanged += new System.EventHandler(this._cbDateRange_SelectedIndexChanged);
            // 
            // _dateFrom
            // 
            this._dateFrom.Dock = System.Windows.Forms.DockStyle.Fill;
            this._dateFrom.EditValue = new System.DateTime(2025, 8, 6, 0, 0, 0, 0);
            this._dateFrom.Location = new System.Drawing.Point(0, 4);
            this._dateFrom.Margin = new System.Windows.Forms.Padding(0, 4, 4, 0);
            this._dateFrom.Name = "_dateFrom";
            this._dateFrom.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._dateFrom.Properties.Appearance.Options.UseFont = true;
            this._dateFrom.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this._dateFrom.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this._dateFrom.Properties.DisplayFormat.FormatString = "dd/MM/yyyy";
            this._dateFrom.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this._dateFrom.Properties.EditFormat.FormatString = "dd/MM/yyyy";
            this._dateFrom.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this._dateFrom.Properties.Mask.EditMask = "dd/MM/yyyy";
            this._dateFrom.Properties.Padding = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this._dateFrom.Size = new System.Drawing.Size(100, 29);
            this._dateFrom.TabIndex = 14;
            // 
            // _dateTo
            // 
            this._dateTo.Dock = System.Windows.Forms.DockStyle.Fill;
            this._dateTo.EditValue = new System.DateTime(2025, 8, 6, 0, 0, 0, 0);
            this._dateTo.Location = new System.Drawing.Point(108, 4);
            this._dateTo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this._dateTo.Name = "_dateTo";
            this._dateTo.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            this._dateTo.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._dateTo.Properties.Appearance.Options.UseFont = true;
            this._dateTo.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this._dateTo.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this._dateTo.Properties.DisplayFormat.FormatString = "dd/MM/yyyy";
            this._dateTo.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this._dateTo.Properties.EditFormat.FormatString = "dd/MM/yyyy";
            this._dateTo.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this._dateTo.Properties.Mask.EditMask = "dd/MM/yyyy";
            this._dateTo.Properties.Padding = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this._dateTo.Size = new System.Drawing.Size(87, 29);
            this._dateTo.TabIndex = 15;
            // 
            // _ccbModalities
            // 
            this._ccbModalities.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tablePanel2.SetColumn(this._ccbModalities, 1);
            this.tablePanel2.SetColumnSpan(this._ccbModalities, 2);
            this._ccbModalities.EditValue = "";
            this._ccbModalities.Location = new System.Drawing.Point(115, 38);
            this._ccbModalities.Margin = new System.Windows.Forms.Padding(4, 2, 4, 0);
            this._ccbModalities.Name = "_ccbModalities";
            this._ccbModalities.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._ccbModalities.Properties.Appearance.Options.UseFont = true;
            this._ccbModalities.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.tablePanel2.SetRow(this._ccbModalities, 1);
            this._ccbModalities.Size = new System.Drawing.Size(278, 24);
            this._ccbModalities.TabIndex = 0;
            // 
            // labelControl6
            // 
            this.labelControl6.Appearance.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl6.Appearance.Options.UseFont = true;
            this.tablePanel3.SetColumn(this.labelControl6, 0);
            this.labelControl6.Location = new System.Drawing.Point(4, 45);
            this.labelControl6.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.labelControl6.Name = "labelControl6";
            this.tablePanel3.SetRow(this.labelControl6, 1);
            this.labelControl6.Size = new System.Drawing.Size(84, 16);
            this.labelControl6.TabIndex = 10;
            this.labelControl6.Text = "Thời gian chụp";
            // 
            // _txPatientName
            // 
            this.tablePanel5.SetColumn(this._txPatientName, 1);
            this._txPatientName.Location = new System.Drawing.Point(94, 3);
            this._txPatientName.Margin = new System.Windows.Forms.Padding(4, 2, 4, 0);
            this._txPatientName.Name = "_txPatientName";
            this._txPatientName.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txPatientName.Properties.Appearance.Options.UseFont = true;
            this.tablePanel5.SetRow(this._txPatientName, 0);
            this._txPatientName.Size = new System.Drawing.Size(88, 24);
            this._txPatientName.TabIndex = 3;
            this._txPatientName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textEdit_KeyDown);
            // 
            // _txAccession
            // 
            this._txAccession.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tablePanel5.SetColumn(this._txAccession, 3);
            this._txAccession.Location = new System.Drawing.Point(300, 3);
            this._txAccession.Margin = new System.Windows.Forms.Padding(4, 2, 4, 0);
            this._txAccession.Name = "_txAccession";
            this._txAccession.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txAccession.Properties.Appearance.Options.UseFont = true;
            this.tablePanel5.SetRow(this._txAccession, 0);
            this._txAccession.Size = new System.Drawing.Size(88, 24);
            this._txAccession.TabIndex = 5;
            this._txAccession.EditValueChanged += new System.EventHandler(this._txAccession_EditValueChanged);
            this._txAccession.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textEdit_KeyDown);
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl2.Appearance.Options.UseFont = true;
            this.tablePanel5.SetColumn(this.labelControl2, 0);
            this.labelControl2.Location = new System.Drawing.Point(4, 7);
            this.labelControl2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.labelControl2.Name = "labelControl2";
            this.tablePanel5.SetRow(this.labelControl2, 0);
            this.labelControl2.Size = new System.Drawing.Size(59, 16);
            this.labelControl2.TabIndex = 2;
            this.labelControl2.Text = "Tên Bệnh:";
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.Appearance.Options.UseFont = true;
            this.tablePanel2.SetColumn(this.labelControl1, 0);
            this.labelControl1.Location = new System.Drawing.Point(4, 42);
            this.labelControl1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.labelControl1.Name = "labelControl1";
            this.tablePanel2.SetRow(this.labelControl1, 1);
            this.labelControl1.Size = new System.Drawing.Size(81, 16);
            this.labelControl1.TabIndex = 0;
            this.labelControl1.Text = "Phương Thức:";
            // 
            // _txPatientID
            // 
            this.tablePanel2.SetColumn(this._txPatientID, 1);
            this._txPatientID.Location = new System.Drawing.Point(115, 4);
            this._txPatientID.Margin = new System.Windows.Forms.Padding(4, 2, 4, 0);
            this._txPatientID.Name = "_txPatientID";
            this._txPatientID.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txPatientID.Properties.Appearance.Options.UseFont = true;
            this.tablePanel2.SetRow(this._txPatientID, 0);
            this._txPatientID.Size = new System.Drawing.Size(278, 24);
            this._txPatientID.TabIndex = 1;
            this._txPatientID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textEdit_KeyDown);
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.tablePanel5.SetColumn(this.labelControl3, 2);
            this.labelControl3.Location = new System.Drawing.Point(201, 7);
            this.labelControl3.Margin = new System.Windows.Forms.Padding(15, 4, 4, 0);
            this.labelControl3.Name = "labelControl3";
            this.tablePanel5.SetRow(this.labelControl3, 0);
            this.labelControl3.Size = new System.Drawing.Size(70, 16);
            this.labelControl3.TabIndex = 4;
            this.labelControl3.Text = "Mã ca chụp:";
            // 
            // _btnSearch
            // 
            this._btnSearch.Appearance.BackColor = System.Drawing.Color.MediumTurquoise;
            this._btnSearch.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btnSearch.Appearance.ForeColor = System.Drawing.Color.White;
            this._btnSearch.Appearance.Options.UseBackColor = true;
            this._btnSearch.Appearance.Options.UseFont = true;
            this._btnSearch.Appearance.Options.UseForeColor = true;
            this.tablePanel4.SetColumn(this._btnSearch, 0);
            this.tablePanel4.SetColumnSpan(this._btnSearch, 2);
            this._btnSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this._btnSearch.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("_btnSearch.ImageOptions.Image")));
            this._btnSearch.Location = new System.Drawing.Point(4, 35);
            this._btnSearch.Margin = new System.Windows.Forms.Padding(4);
            this._btnSearch.Name = "_btnSearch";
            this.tablePanel4.SetRow(this._btnSearch, 1);
            this._btnSearch.Size = new System.Drawing.Size(186, 30);
            this._btnSearch.TabIndex = 1;
            this._btnSearch.Text = "Tìm kiếm";
            this._btnSearch.Click += new System.EventHandler(this._btnSearch_Click);
            // 
            // _cbCountResult
            // 
            this._cbCountResult.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tablePanel4.SetColumn(this._cbCountResult, 1);
            this._cbCountResult.EditValue = "50";
            this._cbCountResult.Location = new System.Drawing.Point(74, 4);
            this._cbCountResult.Margin = new System.Windows.Forms.Padding(4, 2, 4, 0);
            this._cbCountResult.Name = "_cbCountResult";
            this._cbCountResult.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._cbCountResult.Properties.Appearance.Options.UseFont = true;
            this._cbCountResult.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this._cbCountResult.Properties.Items.AddRange(new object[] {
            "50",
            "100",
            "200",
            "500",
            "1000",
            "2000"});
            this.tablePanel4.SetRow(this._cbCountResult, 0);
            this._cbCountResult.Size = new System.Drawing.Size(116, 24);
            this._cbCountResult.TabIndex = 1;
            // 
            // labelControl9
            // 
            this.labelControl9.Appearance.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl9.Appearance.Options.UseFont = true;
            this.tablePanel4.SetColumn(this.labelControl9, 0);
            this.labelControl9.Location = new System.Drawing.Point(4, 8);
            this.labelControl9.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.labelControl9.Name = "labelControl9";
            this.tablePanel4.SetRow(this.labelControl9, 0);
            this.labelControl9.Size = new System.Drawing.Size(56, 16);
            this.labelControl9.TabIndex = 15;
            this.labelControl9.Text = "Số lượng:";
            this.labelControl9.Click += new System.EventHandler(this.labelControl9_Click);
            // 
            // groupControl5
            // 
            this.groupControl5.AppearanceCaption.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupControl5.AppearanceCaption.Options.UseFont = true;
            this.groupControl5.Controls.Add(this._gridStudyList);
            this.groupControl5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupControl5.Location = new System.Drawing.Point(0, 75);
            this.groupControl5.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.groupControl5.Name = "groupControl5";
            this.groupControl5.Size = new System.Drawing.Size(1006, 439);
            this.groupControl5.TabIndex = 6;
            this.groupControl5.Text = "Danh sách ca chụp";
            // 
            // _gridStudyList
            // 
            this._gridStudyList.Dock = System.Windows.Forms.DockStyle.Fill;
            this._gridStudyList.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this._gridStudyList.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._gridStudyList.Location = new System.Drawing.Point(2, 23);
            this._gridStudyList.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            this._gridStudyList.LookAndFeel.UseDefaultLookAndFeel = false;
            this._gridStudyList.MainView = this._gridViewStudyList;
            this._gridStudyList.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this._gridStudyList.Name = "_gridStudyList";
            this._gridStudyList.Size = new System.Drawing.Size(1002, 414);
            this._gridStudyList.TabIndex = 1;
            this._gridStudyList.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this._gridViewStudyList,
            this.gridView1});
            // 
            // _gridViewStudyList
            // 
            this._gridViewStudyList.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._gridViewStudyList.Appearance.GroupRow.Options.UseFont = true;
            this._gridViewStudyList.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._gridViewStudyList.Appearance.HeaderPanel.Options.UseFont = true;
            this._gridViewStudyList.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._gridViewStudyList.Appearance.Row.Options.UseFont = true;
            this._gridViewStudyList.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumnStudyID,
            this.gridColumnPatientID,
            this.gridColumnPatientName,
            this.gridColumnPatientDate,
            this.gridColumnPatientSex,
            this.gridColumnStudyDate,
            this.gridColumnModalitiesInStudy,
            this.gridColumnAccessionNumber,
            this.gridColumnReferDr,
            this.gridColumnPatientDescription,
            this.gridColumnStudyInstanceUID});
            this._gridViewStudyList.DetailHeight = 548;
            this._gridViewStudyList.GridControl = this._gridStudyList;
            this._gridViewStudyList.GroupPanelText = "Study List";
            this._gridViewStudyList.Name = "_gridViewStudyList";
            this._gridViewStudyList.OptionsBehavior.Editable = false;
            this._gridViewStudyList.OptionsBehavior.EditorShowMode = DevExpress.Utils.EditorShowMode.MouseDownFocused;
            this._gridViewStudyList.OptionsView.ShowGroupPanel = false;
            this._gridViewStudyList.PopupMenuShowing += new DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventHandler(this._gridViewStudyList_PopupMenuShowing);
            this._gridViewStudyList.DoubleClick += new System.EventHandler(this._gridViewStudyList_DoubleClick);
            // 
            // gridColumnStudyID
            // 
            this.gridColumnStudyID.Caption = "ID";
            this.gridColumnStudyID.FieldName = "ID";
            this.gridColumnStudyID.MinWidth = 24;
            this.gridColumnStudyID.Name = "gridColumnStudyID";
            this.gridColumnStudyID.Width = 86;
            // 
            // gridColumnPatientID
            // 
            this.gridColumnPatientID.Caption = "Mã BN";
            this.gridColumnPatientID.FieldName = "PatientID";
            this.gridColumnPatientID.MinWidth = 23;
            this.gridColumnPatientID.Name = "gridColumnPatientID";
            this.gridColumnPatientID.Visible = true;
            this.gridColumnPatientID.VisibleIndex = 0;
            this.gridColumnPatientID.Width = 151;
            // 
            // gridColumnPatientName
            // 
            this.gridColumnPatientName.Caption = "Tên BN";
            this.gridColumnPatientName.FieldName = "PatientName";
            this.gridColumnPatientName.MinWidth = 23;
            this.gridColumnPatientName.Name = "gridColumnPatientName";
            this.gridColumnPatientName.Visible = true;
            this.gridColumnPatientName.VisibleIndex = 1;
            this.gridColumnPatientName.Width = 193;
            // 
            // gridColumnPatientDate
            // 
            this.gridColumnPatientDate.Caption = "Ngày Sinh";
            this.gridColumnPatientDate.FieldName = "PatientDate";
            this.gridColumnPatientDate.MinWidth = 23;
            this.gridColumnPatientDate.Name = "gridColumnPatientDate";
            this.gridColumnPatientDate.Visible = true;
            this.gridColumnPatientDate.VisibleIndex = 2;
            this.gridColumnPatientDate.Width = 132;
            // 
            // gridColumnPatientSex
            // 
            this.gridColumnPatientSex.Caption = "Giới tính";
            this.gridColumnPatientSex.FieldName = "PatientSex";
            this.gridColumnPatientSex.MinWidth = 23;
            this.gridColumnPatientSex.Name = "gridColumnPatientSex";
            this.gridColumnPatientSex.Visible = true;
            this.gridColumnPatientSex.VisibleIndex = 3;
            this.gridColumnPatientSex.Width = 49;
            // 
            // gridColumnStudyDate
            // 
            this.gridColumnStudyDate.Caption = "Thời gian thực hiện";
            this.gridColumnStudyDate.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm:ss";
            this.gridColumnStudyDate.FieldName = "StudyDate";
            this.gridColumnStudyDate.MinWidth = 23;
            this.gridColumnStudyDate.Name = "gridColumnStudyDate";
            this.gridColumnStudyDate.Visible = true;
            this.gridColumnStudyDate.VisibleIndex = 4;
            this.gridColumnStudyDate.Width = 170;
            // 
            // gridColumnModalitiesInStudy
            // 
            this.gridColumnModalitiesInStudy.Caption = "Phương thức chụp";
            this.gridColumnModalitiesInStudy.FieldName = "ModalitiesInStudy";
            this.gridColumnModalitiesInStudy.MinWidth = 24;
            this.gridColumnModalitiesInStudy.Name = "gridColumnModalitiesInStudy";
            this.gridColumnModalitiesInStudy.Visible = true;
            this.gridColumnModalitiesInStudy.VisibleIndex = 5;
            this.gridColumnModalitiesInStudy.Width = 94;
            // 
            // gridColumnAccessionNumber
            // 
            this.gridColumnAccessionNumber.Caption = "Mã yêu cầu";
            this.gridColumnAccessionNumber.FieldName = "AccessionNumber";
            this.gridColumnAccessionNumber.MinWidth = 23;
            this.gridColumnAccessionNumber.Name = "gridColumnAccessionNumber";
            this.gridColumnAccessionNumber.Visible = true;
            this.gridColumnAccessionNumber.VisibleIndex = 6;
            this.gridColumnAccessionNumber.Width = 170;
            // 
            // gridColumnReferDr
            // 
            this.gridColumnReferDr.Caption = "Bác sĩ/KTV";
            this.gridColumnReferDr.FieldName = "ReferD";
            this.gridColumnReferDr.MinWidth = 23;
            this.gridColumnReferDr.Name = "gridColumnReferDr";
            this.gridColumnReferDr.Visible = true;
            this.gridColumnReferDr.VisibleIndex = 7;
            this.gridColumnReferDr.Width = 199;
            // 
            // gridColumnPatientDescription
            // 
            this.gridColumnPatientDescription.Caption = "Ghi chú";
            this.gridColumnPatientDescription.FieldName = "PatientDescription";
            this.gridColumnPatientDescription.MinWidth = 23;
            this.gridColumnPatientDescription.Name = "gridColumnPatientDescription";
            this.gridColumnPatientDescription.Visible = true;
            this.gridColumnPatientDescription.VisibleIndex = 8;
            this.gridColumnPatientDescription.Width = 170;
            // 
            // gridColumnStudyInstanceUID
            // 
            this.gridColumnStudyInstanceUID.Caption = "gridColumn1";
            this.gridColumnStudyInstanceUID.FieldName = "StudyInstanceUID";
            this.gridColumnStudyInstanceUID.MinWidth = 24;
            this.gridColumnStudyInstanceUID.Name = "gridColumnStudyInstanceUID";
            this.gridColumnStudyInstanceUID.Width = 94;
            // 
            // gridView1
            // 
            this.gridView1.DetailHeight = 548;
            this.gridView1.GridControl = this._gridStudyList;
            this.gridView1.Name = "gridView1";
            // 
            // _gridContextMenuPACS
            // 
            this._gridContextMenuPACS.ImageScalingSize = new System.Drawing.Size(20, 20);
            this._gridContextMenuPACS.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._tsmOpenConclusion,
            this._tsmOpenViewer,
            this._tsmPrintFilm,
            this._tsmSuaCaChup,
            this._tsmSuaBN});
            this._gridContextMenuPACS.Name = "_gridContextMenu";
            this._gridContextMenuPACS.Size = new System.Drawing.Size(170, 114);
            // 
            // _tsmOpenConclusion
            // 
            this._tsmOpenConclusion.Name = "_tsmOpenConclusion";
            this._tsmOpenConclusion.Size = new System.Drawing.Size(169, 22);
            this._tsmOpenConclusion.Text = "Tạo kết luận";
            this._tsmOpenConclusion.Click += new System.EventHandler(this._tsmOpenConclusion_Click);
            // 
            // _tsmOpenViewer
            // 
            this._tsmOpenViewer.Name = "_tsmOpenViewer";
            this._tsmOpenViewer.Size = new System.Drawing.Size(169, 22);
            this._tsmOpenViewer.Text = "Mở trình xem ảnh";
            this._tsmOpenViewer.Click += new System.EventHandler(this._tsmOpenViewer_Click);
            // 
            // _tsmPrintFilm
            // 
            this._tsmPrintFilm.Name = "_tsmPrintFilm";
            this._tsmPrintFilm.Size = new System.Drawing.Size(169, 22);
            this._tsmPrintFilm.Text = "In Film";
            this._tsmPrintFilm.Click += new System.EventHandler(this._tsmPrintFilm_Click);
            // 
            // _tsmSuaCaChup
            // 
            this._tsmSuaCaChup.Name = "_tsmSuaCaChup";
            this._tsmSuaCaChup.Size = new System.Drawing.Size(169, 22);
            this._tsmSuaCaChup.Text = "Sửa ca chụp";
            this._tsmSuaCaChup.Click += new System.EventHandler(this._tsmSuaCaChup_Click);
            // 
            // _tsmSuaBN
            // 
            this._tsmSuaBN.Name = "_tsmSuaBN";
            this._tsmSuaBN.Size = new System.Drawing.Size(169, 22);
            this._tsmSuaBN.Text = "Sửa bệnh nhân";
            this._tsmSuaBN.Click += new System.EventHandler(this._tsmSuaBN_Click);
            // 
            // panelControl1
            // 
            this.panelControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Flat;
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControl1.Location = new System.Drawing.Point(0, 0);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1006, 92);
            this.panelControl1.TabIndex = 7;
            // 
            // tablePanel1
            // 
            this.tablePanel1.Appearance.BorderColor = System.Drawing.Color.Black;
            this.tablePanel1.Appearance.Options.UseBorderColor = true;
            this.tablePanel1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Style3D;
            this.tablePanel1.Columns.AddRange(new DevExpress.Utils.Layout.TablePanelColumn[] {
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 50F),
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 50F),
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 200F)});
            this.tablePanel1.Controls.Add(this.tablePanel4);
            this.tablePanel1.Controls.Add(this.tablePanel3);
            this.tablePanel1.Controls.Add(this.tablePanel2);
            this.tablePanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.tablePanel1.Location = new System.Drawing.Point(0, 0);
            this.tablePanel1.Name = "tablePanel1";
            this.tablePanel1.Rows.AddRange(new DevExpress.Utils.Layout.TablePanelRow[] {
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 26F)});
            this.tablePanel1.ShowGrid = DevExpress.Utils.DefaultBoolean.True;
            this.tablePanel1.Size = new System.Drawing.Size(1006, 75);
            this.tablePanel1.TabIndex = 8;
            // 
            // tablePanel4
            // 
            this.tablePanel1.SetColumn(this.tablePanel4, 2);
            this.tablePanel4.Columns.AddRange(new DevExpress.Utils.Layout.TablePanelColumn[] {
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 70F),
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 100F)});
            this.tablePanel4.Controls.Add(this.labelControl9);
            this.tablePanel4.Controls.Add(this._btnSearch);
            this.tablePanel4.Controls.Add(this._cbCountResult);
            this.tablePanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablePanel4.Location = new System.Drawing.Point(809, 3);
            this.tablePanel4.Name = "tablePanel4";
            this.tablePanel1.SetRow(this.tablePanel4, 0);
            this.tablePanel4.Rows.AddRange(new DevExpress.Utils.Layout.TablePanelRow[] {
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 31F),
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 26F)});
            this.tablePanel4.Size = new System.Drawing.Size(194, 69);
            this.tablePanel4.TabIndex = 11;
            // 
            // tablePanel3
            // 
            this.tablePanel1.SetColumn(this.tablePanel3, 1);
            this.tablePanel3.Columns.AddRange(new DevExpress.Utils.Layout.TablePanelColumn[] {
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 110F),
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 100F)});
            this.tablePanel3.Controls.Add(this.tablePanel5);
            this.tablePanel3.Controls.Add(this.tableLayoutPanel3);
            this.tablePanel3.Controls.Add(this.labelControl6);
            this.tablePanel3.Location = new System.Drawing.Point(406, 3);
            this.tablePanel3.Name = "tablePanel3";
            this.tablePanel1.SetRow(this.tablePanel3, 0);
            this.tablePanel3.Rows.AddRange(new DevExpress.Utils.Layout.TablePanelRow[] {
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 34F),
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 26F)});
            this.tablePanel3.Size = new System.Drawing.Size(397, 69);
            this.tablePanel3.TabIndex = 10;
            // 
            // tablePanel5
            // 
            this.tablePanel3.SetColumn(this.tablePanel5, 0);
            this.tablePanel5.Columns.AddRange(new DevExpress.Utils.Layout.TablePanelColumn[] {
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 90F),
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 50F),
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 110F),
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 50F)});
            this.tablePanel3.SetColumnSpan(this.tablePanel5, 2);
            this.tablePanel5.Controls.Add(this.labelControl3);
            this.tablePanel5.Controls.Add(this._txAccession);
            this.tablePanel5.Controls.Add(this.labelControl2);
            this.tablePanel5.Controls.Add(this._txPatientName);
            this.tablePanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablePanel5.Location = new System.Drawing.Point(3, 3);
            this.tablePanel5.Name = "tablePanel5";
            this.tablePanel3.SetRow(this.tablePanel5, 0);
            this.tablePanel5.Rows.AddRange(new DevExpress.Utils.Layout.TablePanelRow[] {
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 26F)});
            this.tablePanel5.Size = new System.Drawing.Size(391, 28);
            this.tablePanel5.TabIndex = 15;
            // 
            // tablePanel2
            // 
            this.tablePanel1.SetColumn(this.tablePanel2, 0);
            this.tablePanel2.Columns.AddRange(new DevExpress.Utils.Layout.TablePanelColumn[] {
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 111F),
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 100F)});
            this.tablePanel2.Controls.Add(this.labelControl4);
            this.tablePanel2.Controls.Add(this._ccbModalities);
            this.tablePanel2.Controls.Add(this.labelControl1);
            this.tablePanel2.Controls.Add(this._txPatientID);
            this.tablePanel2.Location = new System.Drawing.Point(3, 3);
            this.tablePanel2.Name = "tablePanel2";
            this.tablePanel1.SetRow(this.tablePanel2, 0);
            this.tablePanel2.Rows.AddRange(new DevExpress.Utils.Layout.TablePanelRow[] {
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 30F),
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 26F)});
            this.tablePanel2.Size = new System.Drawing.Size(397, 69);
            this.tablePanel2.TabIndex = 9;
            // 
            // labelControl4
            // 
            this.labelControl4.Appearance.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl4.Appearance.Options.UseFont = true;
            this.tablePanel2.SetColumn(this.labelControl4, 0);
            this.labelControl4.Location = new System.Drawing.Point(4, 8);
            this.labelControl4.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.labelControl4.Name = "labelControl4";
            this.tablePanel2.SetRow(this.labelControl4, 0);
            this.labelControl4.Size = new System.Drawing.Size(87, 16);
            this.labelControl4.TabIndex = 2;
            this.labelControl4.Text = "Mã Bệnh Nhân:";
            // 
            // OrthancControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupControl5);
            this.Controls.Add(this.tablePanel1);
            this.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.Name = "OrthancControl";
            this.Size = new System.Drawing.Size(1006, 514);
            this.Load += new System.EventHandler(this.OrthancControl_Load);
            this.tableLayoutPanel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._cbDateRange.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._dateFrom.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._dateFrom.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._dateTo.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._dateTo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._ccbModalities.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._txPatientName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._txAccession.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._txPatientID.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._cbCountResult.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl5)).EndInit();
            this.groupControl5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._gridStudyList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._gridViewStudyList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            this._gridContextMenuPACS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tablePanel1)).EndInit();
            this.tablePanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.tablePanel4)).EndInit();
            this.tablePanel4.ResumeLayout(false);
            this.tablePanel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tablePanel3)).EndInit();
            this.tablePanel3.ResumeLayout(false);
            this.tablePanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tablePanel5)).EndInit();
            this.tablePanel5.ResumeLayout(false);
            this.tablePanel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tablePanel2)).EndInit();
            this.tablePanel2.ResumeLayout(false);
            this.tablePanel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private DevExpress.XtraEditors.TextEdit _txPatientName;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.TextEdit _txPatientID;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.SimpleButton _btnSearch;
        private DevExpress.XtraEditors.LabelControl labelControl9;
        private DevExpress.XtraEditors.ComboBoxEdit _cbCountResult;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private DevExpress.XtraEditors.DateEdit _dateFrom;
        private DevExpress.XtraEditors.DateEdit _dateTo;
        private DevExpress.XtraEditors.ComboBoxEdit _cbDateRange;
        private DevExpress.XtraEditors.LabelControl labelControl6;
        private DevExpress.XtraEditors.TextEdit _txAccession;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.GroupControl groupControl5;
        private DevExpress.XtraGrid.GridControl _gridStudyList;
        private DevExpress.XtraGrid.Views.Grid.GridView _gridViewStudyList;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumnStudyID;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumnPatientID;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumnPatientName;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumnPatientDate;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumnPatientSex;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumnStudyDate;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumnModalitiesInStudy;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumnAccessionNumber;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumnReferDr;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumnPatientDescription;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumnStudyInstanceUID;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private System.Windows.Forms.ContextMenuStrip _gridContextMenuPACS;
        private System.Windows.Forms.ToolStripMenuItem _tsmOpenConclusion;
        private System.Windows.Forms.ToolStripMenuItem _tsmOpenViewer;
        private System.Windows.Forms.ToolStripMenuItem _tsmPrintFilm;
        private System.Windows.Forms.ToolStripMenuItem _tsmSuaCaChup;
        private System.Windows.Forms.ToolStripMenuItem _tsmSuaBN;
        private DevExpress.XtraEditors.CheckedComboBoxEdit _ccbModalities;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.Utils.Layout.TablePanel tablePanel3;
        private DevExpress.Utils.Layout.TablePanel tablePanel1;
        private DevExpress.Utils.Layout.TablePanel tablePanel4;
        private DevExpress.Utils.Layout.TablePanel tablePanel2;
        private DevExpress.Utils.Layout.TablePanel tablePanel5;
        private DevExpress.XtraEditors.LabelControl labelControl4;
    }
}
