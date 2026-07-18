
namespace STM.MedicalWorkstation.Presentation.Configuration
{
    partial class SignatureControlManager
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
            if (disposing)
            {
                // Clean up any managed resources
            }
            // Note: XtraUserControl may not have virtual Dispose(bool), so we don't call base.Dispose(disposing)
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupControl5 = new DevExpress.XtraEditors.GroupControl();
            this._gridDSChuKy = new DevExpress.XtraGrid.GridControl();
            this._gridViewDSChuKy = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumnStudyID = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumnMaBS = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumnModalitiesInStudy = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumnTenBS = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumnNgayTao = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumnCapNhat = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumnActionLayout = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemButtonEdit3 = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this._btnSearch = new DevExpress.XtraEditors.SimpleButton();
            this._btnAdd = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl5)).BeginInit();
            this.groupControl5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._gridDSChuKy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._gridViewDSChuKy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemButtonEdit3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupControl5
            // 
            this.groupControl5.AppearanceCaption.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupControl5.AppearanceCaption.Options.UseFont = true;
            this.groupControl5.Controls.Add(this._gridDSChuKy);
            this.groupControl5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupControl5.Location = new System.Drawing.Point(0, 43);
            this.groupControl5.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.groupControl5.Name = "groupControl5";
            this.groupControl5.Size = new System.Drawing.Size(938, 522);
            this.groupControl5.TabIndex = 3;
            this.groupControl5.Text = "Danh sách ca chụp";
            // 
            // _gridDSChuKy
            // 
            this._gridDSChuKy.Dock = System.Windows.Forms.DockStyle.Fill;
            this._gridDSChuKy.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this._gridDSChuKy.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._gridDSChuKy.Location = new System.Drawing.Point(2, 28);
            this._gridDSChuKy.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            this._gridDSChuKy.LookAndFeel.UseDefaultLookAndFeel = false;
            this._gridDSChuKy.MainView = this._gridViewDSChuKy;
            this._gridDSChuKy.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this._gridDSChuKy.Name = "_gridDSChuKy";
            this._gridDSChuKy.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemButtonEdit3});
            this._gridDSChuKy.Size = new System.Drawing.Size(934, 492);
            this._gridDSChuKy.TabIndex = 2;
            this._gridDSChuKy.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this._gridViewDSChuKy,
            this.gridView1});
            // 
            // _gridViewDSChuKy
            // 
            this._gridViewDSChuKy.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._gridViewDSChuKy.Appearance.GroupRow.Options.UseFont = true;
            this._gridViewDSChuKy.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._gridViewDSChuKy.Appearance.HeaderPanel.Options.UseFont = true;
            this._gridViewDSChuKy.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._gridViewDSChuKy.Appearance.Row.Options.UseFont = true;
            this._gridViewDSChuKy.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumnStudyID,
            this.gridColumnMaBS,
            this.gridColumnModalitiesInStudy,
            this.gridColumnTenBS,
            this.gridColumnNgayTao,
            this.gridColumnCapNhat,
            this.gridColumnActionLayout});
            this._gridViewDSChuKy.DetailHeight = 674;
            this._gridViewDSChuKy.GridControl = this._gridDSChuKy;
            this._gridViewDSChuKy.GroupPanelText = "Study List";
            this._gridViewDSChuKy.Name = "_gridViewDSChuKy";
            this._gridViewDSChuKy.OptionsBehavior.Editable = false;
            this._gridViewDSChuKy.OptionsBehavior.EditorShowMode = DevExpress.Utils.EditorShowMode.MouseDownFocused;
            this._gridViewDSChuKy.OptionsView.ShowGroupPanel = false;
            this._gridViewDSChuKy.RowCellClick += new DevExpress.XtraGrid.Views.Grid.RowCellClickEventHandler(this._gridViewDSChuKy_RowCellClick);
            this._gridViewDSChuKy.DoubleClick += new System.EventHandler(this._gridViewDSChuKy_DoubleClick);
            // 
            // gridColumnStudyID
            // 
            this.gridColumnStudyID.Caption = "ID";
            this.gridColumnStudyID.FieldName = "ID";
            this.gridColumnStudyID.MinWidth = 37;
            this.gridColumnStudyID.Name = "gridColumnStudyID";
            this.gridColumnStudyID.Width = 135;
            // 
            // gridColumnMaBS
            // 
            this.gridColumnMaBS.Caption = "Mã Bác Sĩ";
            this.gridColumnMaBS.FieldName = "MaNhanVien";
            this.gridColumnMaBS.MaxWidth = 234;
            this.gridColumnMaBS.MinWidth = 36;
            this.gridColumnMaBS.Name = "gridColumnMaBS";
            this.gridColumnMaBS.Visible = true;
            this.gridColumnMaBS.VisibleIndex = 0;
            this.gridColumnMaBS.Width = 234;
            // 
            // gridColumnModalitiesInStudy
            // 
            this.gridColumnModalitiesInStudy.Caption = "CCCD";
            this.gridColumnModalitiesInStudy.FieldName = "CanCuocNhanVien";
            this.gridColumnModalitiesInStudy.MinWidth = 37;
            this.gridColumnModalitiesInStudy.Name = "gridColumnModalitiesInStudy";
            this.gridColumnModalitiesInStudy.Visible = true;
            this.gridColumnModalitiesInStudy.VisibleIndex = 1;
            this.gridColumnModalitiesInStudy.Width = 146;
            // 
            // gridColumnTenBS
            // 
            this.gridColumnTenBS.Caption = "Tên Bác sĩ";
            this.gridColumnTenBS.FieldName = "TenNhanVien";
            this.gridColumnTenBS.MinWidth = 36;
            this.gridColumnTenBS.Name = "gridColumnTenBS";
            this.gridColumnTenBS.Visible = true;
            this.gridColumnTenBS.VisibleIndex = 2;
            this.gridColumnTenBS.Width = 301;
            // 
            // gridColumnNgayTao
            // 
            this.gridColumnNgayTao.Caption = "Ngày tạo";
            this.gridColumnNgayTao.FieldName = "CreatedAt";
            this.gridColumnNgayTao.MaxWidth = 200;
            this.gridColumnNgayTao.MinWidth = 25;
            this.gridColumnNgayTao.Name = "gridColumnNgayTao";
            this.gridColumnNgayTao.Visible = true;
            this.gridColumnNgayTao.VisibleIndex = 3;
            this.gridColumnNgayTao.Width = 94;
            // 
            // gridColumnCapNhat
            // 
            this.gridColumnCapNhat.Caption = "Cập nhật";
            this.gridColumnCapNhat.FieldName = "UpdatedAt";
            this.gridColumnCapNhat.MaxWidth = 200;
            this.gridColumnCapNhat.MinWidth = 25;
            this.gridColumnCapNhat.Name = "gridColumnCapNhat";
            this.gridColumnCapNhat.Visible = true;
            this.gridColumnCapNhat.VisibleIndex = 4;
            this.gridColumnCapNhat.Width = 94;
            // 
            // gridColumnActionLayout
            // 
            this.gridColumnActionLayout.ColumnEdit = this.repositoryItemButtonEdit3;
            this.gridColumnActionLayout.MaxWidth = 50;
            this.gridColumnActionLayout.MinWidth = 25;
            this.gridColumnActionLayout.Name = "gridColumnActionLayout";
            this.gridColumnActionLayout.Visible = true;
            this.gridColumnActionLayout.VisibleIndex = 5;
            this.gridColumnActionLayout.Width = 50;
            // 
            // repositoryItemButtonEdit3
            // 
            this.repositoryItemButtonEdit3.AutoHeight = false;
            this.repositoryItemButtonEdit3.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph)});
            this.repositoryItemButtonEdit3.Name = "repositoryItemButtonEdit3";
            this.repositoryItemButtonEdit3.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;
            // 
            // gridView1
            // 
            this.gridView1.DetailHeight = 674;
            this.gridView1.GridControl = this._gridDSChuKy;
            this.gridView1.Name = "gridView1";
            // 
            // panelControl1
            // 
            this.panelControl1.Controls.Add(this._btnSearch);
            this.panelControl1.Controls.Add(this._btnAdd);
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControl1.Location = new System.Drawing.Point(0, 0);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(938, 43);
            this.panelControl1.TabIndex = 4;
            // 
            // _btnSearch
            // 
            this._btnSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnSearch.ImageOptions.Image = global::STM.MedicalWorkstation.Properties.Resources.search_16x16;
            this._btnSearch.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter;
            this._btnSearch.Location = new System.Drawing.Point(707, 5);
            this._btnSearch.Name = "_btnSearch";
            this._btnSearch.Size = new System.Drawing.Size(110, 29);
            this._btnSearch.TabIndex = 1;
            this._btnSearch.Text = "Tìm kiếm";
            this._btnSearch.Click += new System.EventHandler(this._btnSearch_Click);
            // 
            // _btnAdd
            // 
            this._btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnAdd.ImageOptions.Image = global::STM.MedicalWorkstation.Properties.Resources.add_16x16;
            this._btnAdd.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter;
            this._btnAdd.Location = new System.Drawing.Point(823, 5);
            this._btnAdd.Name = "_btnAdd";
            this._btnAdd.Size = new System.Drawing.Size(110, 29);
            this._btnAdd.TabIndex = 0;
            this._btnAdd.Text = "Thêm mới";
            this._btnAdd.Click += new System.EventHandler(this._btnAdd_Click);
            // 
            // SignatureControlManager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupControl5);
            this.Controls.Add(this.panelControl1);
            this.Name = "SignatureControlManager";
            this.Size = new System.Drawing.Size(938, 565);
            this.Load += new System.EventHandler(this.SignatureControlManager_Load);
            ((System.ComponentModel.ISupportInitialize)(this.groupControl5)).EndInit();
            this.groupControl5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._gridDSChuKy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._gridViewDSChuKy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemButtonEdit3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.GroupControl groupControl5;
        private DevExpress.XtraGrid.GridControl _gridDSChuKy;
        private DevExpress.XtraGrid.Views.Grid.GridView _gridViewDSChuKy;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumnStudyID;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumnMaBS;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumnModalitiesInStudy;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumnTenBS;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumnNgayTao;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumnCapNhat;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraEditors.SimpleButton _btnAdd;
        private DevExpress.XtraEditors.SimpleButton _btnSearch;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumnActionLayout;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit repositoryItemButtonEdit1;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit repositoryItemButtonEdit3;
    }
}
