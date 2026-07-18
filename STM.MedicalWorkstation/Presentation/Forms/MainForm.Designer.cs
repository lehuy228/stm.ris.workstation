
using System;

namespace STM.MedicalWorkstation
{
    partial class MainForm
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
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.dICOMToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this._tsmiOpenPet = new System.Windows.Forms.ToolStripMenuItem();
            this.hỗTrợToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this._tsmInstructionsUse = new System.Windows.Forms.ToolStripMenuItem();
            this._tsmAboutSoftware = new System.Windows.Forms.ToolStripMenuItem();
            this._tsmiLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this._tSSLUserName = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this._tssNguoiDung = new System.Windows.Forms.ToolStripStatusLabel();
            this._tabStudyList = new DevExpress.XtraTab.XtraTabPage();
            this.panelControl20 = new DevExpress.XtraEditors.PanelControl();
            this.panelControl21 = new DevExpress.XtraEditors.PanelControl();
            this.labelControl13 = new DevExpress.XtraEditors.LabelControl();
            this._lbSLCaChup = new DevExpress.XtraEditors.LabelControl();
            this._tabControlMain = new DevExpress.XtraTab.XtraTabControl();
            this._tabDSChiDinh = new DevExpress.XtraTab.XtraTabPage();
            this._gridContextMenuPACS = new System.Windows.Forms.ContextMenuStrip(this.components);
            this._tsmOpenConclusion = new System.Windows.Forms.ToolStripMenuItem();
            this._tsmOpenViewer = new System.Windows.Forms.ToolStripMenuItem();
            this._tsmPrintFilm = new System.Windows.Forms.ToolStripMenuItem();
            this._tsmSuaCaChup = new System.Windows.Forms.ToolStripMenuItem();
            this._gridContextMenuRIS = new System.Windows.Forms.ContextMenuStrip(this.components);
            this._tsmMenuTaoKLRIS = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl20)).BeginInit();
            this.panelControl20.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl21)).BeginInit();
            this.panelControl21.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._tabControlMain)).BeginInit();
            this._tabControlMain.SuspendLayout();
            this._gridContextMenuPACS.SuspendLayout();
            this._gridContextMenuRIS.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1,
            this.dICOMToolStripMenuItem,
            this.hỗTrợToolStripMenuItem,
            this._tsmiLogout});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(10, 3, 0, 3);
            this.menuStrip1.Size = new System.Drawing.Size(1924, 33);
            this.menuStrip1.TabIndex = 2;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStripMenuItem1.Image = global::STM.MedicalWorkstation.Properties.Resources.properties_16x16;
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(98, 27);
            this.toolStripMenuItem1.Text = "&Cài đặt";
            this.toolStripMenuItem1.Click += new System.EventHandler(this._tsmSetting_Click);
            // 
            // dICOMToolStripMenuItem
            // 
            this.dICOMToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._tsmiOpenPet});
            this.dICOMToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dICOMToolStripMenuItem.Name = "dICOMToolStripMenuItem";
            this.dICOMToolStripMenuItem.Size = new System.Drawing.Size(80, 27);
            this.dICOMToolStripMenuItem.Text = "DICOM";
            // 
            // _tsmiOpenPet
            // 
            this._tsmiOpenPet.Name = "_tsmiOpenPet";
            this._tsmiOpenPet.Size = new System.Drawing.Size(196, 28);
            this._tsmiOpenPet.Text = "Open PET/CT";
            this._tsmiOpenPet.Click += new System.EventHandler(this._tsmiOpenPet_Click);
            // 
            // hỗTrợToolStripMenuItem
            // 
            this.hỗTrợToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._tsmInstructionsUse,
            this._tsmAboutSoftware});
            this.hỗTrợToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.hỗTrợToolStripMenuItem.Image = global::STM.MedicalWorkstation.Properties.Resources.info_16x16;
            this.hỗTrợToolStripMenuItem.Name = "hỗTrợToolStripMenuItem";
            this.hỗTrợToolStripMenuItem.Size = new System.Drawing.Size(93, 27);
            this.hỗTrợToolStripMenuItem.Text = "Hỗ trợ";
            // 
            // _tsmInstructionsUse
            // 
            this._tsmInstructionsUse.Name = "_tsmInstructionsUse";
            this._tsmInstructionsUse.Size = new System.Drawing.Size(247, 28);
            this._tsmInstructionsUse.Text = "Hướng dẫn sử dụng";
            // 
            // _tsmAboutSoftware
            // 
            this._tsmAboutSoftware.Name = "_tsmAboutSoftware";
            this._tsmAboutSoftware.Size = new System.Drawing.Size(247, 28);
            this._tsmAboutSoftware.Text = "Về phần mềm";
            // 
            // _tsmiLogout
            // 
            this._tsmiLogout.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this._tsmiLogout.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._tsmiLogout.Image = global::STM.MedicalWorkstation.Properties.Resources.changeview_16x16;
            this._tsmiLogout.Name = "_tsmiLogout";
            this._tsmiLogout.Size = new System.Drawing.Size(123, 27);
            this._tsmiLogout.Text = "&Đăng xuất";
            this._tsmiLogout.Click += new System.EventHandler(this._tsmiLogout_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this._tSSLUserName,
            this.toolStripStatusLabel2,
            this._tssNguoiDung});
            this.statusStrip1.Location = new System.Drawing.Point(2, 2);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(0, 0, 24, 0);
            this.statusStrip1.Size = new System.Drawing.Size(1920, 51);
            this.statusStrip1.TabIndex = 3;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStripStatusLabel1.Margin = new System.Windows.Forms.Padding(15, 4, 0, 2);
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(133, 45);
            this.toolStripStatusLabel1.Text = "Tên đăng nhập:";
            this.toolStripStatusLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _tSSLUserName
            // 
            this._tSSLUserName.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._tSSLUserName.ForeColor = System.Drawing.Color.MediumTurquoise;
            this._tSSLUserName.Name = "_tSSLUserName";
            this._tSSLUserName.Size = new System.Drawing.Size(35, 45);
            this._tSSLUserName.Text = "NA";
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(133, 45);
            this.toolStripStatusLabel2.Text = "Người dùng:";
            this.toolStripStatusLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // _tssNguoiDung
            // 
            this._tssNguoiDung.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._tssNguoiDung.ForeColor = System.Drawing.Color.MediumTurquoise;
            this._tssNguoiDung.Name = "_tssNguoiDung";
            this._tssNguoiDung.Size = new System.Drawing.Size(35, 45);
            this._tssNguoiDung.Text = "NA";
            // 
            // _tabStudyList
            // 
            this._tabStudyList.Margin = new System.Windows.Forms.Padding(4, 8, 4, 8);
            this._tabStudyList.Name = "_tabStudyList";
            this._tabStudyList.Size = new System.Drawing.Size(1920, 599);
            this._tabStudyList.Tag = "_tabStudyOrthanc";
            this._tabStudyList.Text = "Danh sách ca chụp";
            // 
            // panelControl20
            // 
            this.panelControl20.Controls.Add(this.panelControl21);
            this.panelControl20.Controls.Add(this.statusStrip1);
            this.panelControl20.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelControl20.Location = new System.Drawing.Point(0, 666);
            this.panelControl20.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panelControl20.Name = "panelControl20";
            this.panelControl20.Size = new System.Drawing.Size(1924, 55);
            this.panelControl20.TabIndex = 5;
            // 
            // panelControl21
            // 
            this.panelControl21.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelControl21.Controls.Add(this.labelControl13);
            this.panelControl21.Controls.Add(this._lbSLCaChup);
            this.panelControl21.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelControl21.Location = new System.Drawing.Point(1601, 2);
            this.panelControl21.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            this.panelControl21.LookAndFeel.UseDefaultLookAndFeel = false;
            this.panelControl21.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panelControl21.Name = "panelControl21";
            this.panelControl21.Size = new System.Drawing.Size(321, 51);
            this.panelControl21.TabIndex = 4;
            // 
            // labelControl13
            // 
            this.labelControl13.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl13.Appearance.Options.UseFont = true;
            this.labelControl13.Dock = System.Windows.Forms.DockStyle.Right;
            this.labelControl13.Location = new System.Drawing.Point(183, 0);
            this.labelControl13.Margin = new System.Windows.Forms.Padding(6, 7, 6, 7);
            this.labelControl13.Name = "labelControl13";
            this.labelControl13.Padding = new System.Windows.Forms.Padding(6, 7, 6, 7);
            this.labelControl13.Size = new System.Drawing.Size(95, 35);
            this.labelControl13.TabIndex = 6;
            this.labelControl13.Text = "Số lượng:";
            // 
            // _lbSLCaChup
            // 
            this._lbSLCaChup.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._lbSLCaChup.Appearance.ForeColor = System.Drawing.Color.MediumTurquoise;
            this._lbSLCaChup.Appearance.Options.UseFont = true;
            this._lbSLCaChup.Appearance.Options.UseForeColor = true;
            this._lbSLCaChup.Dock = System.Windows.Forms.DockStyle.Right;
            this._lbSLCaChup.Location = new System.Drawing.Point(278, 0);
            this._lbSLCaChup.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this._lbSLCaChup.Name = "_lbSLCaChup";
            this._lbSLCaChup.Padding = new System.Windows.Forms.Padding(6, 7, 26, 7);
            this._lbSLCaChup.Size = new System.Drawing.Size(43, 35);
            this._lbSLCaChup.TabIndex = 7;
            this._lbSLCaChup.Text = "0";
            // 
            // _tabControlMain
            // 
            this._tabControlMain.AppearancePage.Header.BorderColor = System.Drawing.Color.White;
            this._tabControlMain.AppearancePage.Header.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._tabControlMain.AppearancePage.Header.Options.UseBorderColor = true;
            this._tabControlMain.AppearancePage.Header.Options.UseFont = true;
            this._tabControlMain.AppearancePage.HeaderActive.BorderColor = System.Drawing.Color.Black;
            this._tabControlMain.AppearancePage.HeaderActive.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._tabControlMain.AppearancePage.HeaderActive.Options.UseBorderColor = true;
            this._tabControlMain.AppearancePage.HeaderActive.Options.UseFont = true;
            this._tabControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tabControlMain.Location = new System.Drawing.Point(0, 33);
            this._tabControlMain.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            this._tabControlMain.LookAndFeel.UseDefaultLookAndFeel = false;
            this._tabControlMain.Margin = new System.Windows.Forms.Padding(4, 8, 4, 8);
            this._tabControlMain.Name = "_tabControlMain";
            this._tabControlMain.SelectedTabPage = this._tabStudyList;
            this._tabControlMain.Size = new System.Drawing.Size(1924, 633);
            this._tabControlMain.TabIndex = 5;
            this._tabControlMain.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this._tabStudyList,
            this._tabDSChiDinh});
            this._tabControlMain.Tag = "_tabDSCD";
            this._tabControlMain.SelectedPageChanged += new DevExpress.XtraTab.TabPageChangedEventHandler(this._tabControlMain_SelectedPageChanged);
            this._tabControlMain.CloseButtonClick += new System.EventHandler(this._tabControlMain_CloseButtonClick);
            // 
            // _tabDSChiDinh
            // 
            this._tabDSChiDinh.Name = "_tabDSChiDinh";
            this._tabDSChiDinh.Size = new System.Drawing.Size(1920, 599);
            this._tabDSChiDinh.Text = "Danh sách chỉ định";
            // 
            // _gridContextMenuPACS
            // 
            this._gridContextMenuPACS.ImageScalingSize = new System.Drawing.Size(20, 20);
            this._gridContextMenuPACS.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._tsmOpenConclusion,
            this._tsmOpenViewer,
            this._tsmPrintFilm,
            this._tsmSuaCaChup});
            this._gridContextMenuPACS.Name = "_gridContextMenu";
            this._gridContextMenuPACS.Size = new System.Drawing.Size(195, 100);
            // 
            // _tsmOpenConclusion
            // 
            this._tsmOpenConclusion.Name = "_tsmOpenConclusion";
            this._tsmOpenConclusion.Size = new System.Drawing.Size(194, 24);
            this._tsmOpenConclusion.Text = "Tạo kết luận";
            this._tsmOpenConclusion.Click += new System.EventHandler(this._tsmOpenConclusion_Click);
            // 
            // _tsmOpenViewer
            // 
            this._tsmOpenViewer.Name = "_tsmOpenViewer";
            this._tsmOpenViewer.Size = new System.Drawing.Size(194, 24);
            this._tsmOpenViewer.Text = "Mở trình xem ảnh";
            this._tsmOpenViewer.Click += new System.EventHandler(this._tsmOpenViewer_Click);
            // 
            // _tsmPrintFilm
            // 
            this._tsmPrintFilm.Name = "_tsmPrintFilm";
            this._tsmPrintFilm.Size = new System.Drawing.Size(194, 24);
            this._tsmPrintFilm.Text = "In Film";
            this._tsmPrintFilm.Click += new System.EventHandler(this._tsmPrintFilm_Click);
            // 
            // _tsmSuaCaChup
            // 
            this._tsmSuaCaChup.Name = "_tsmSuaCaChup";
            this._tsmSuaCaChup.Size = new System.Drawing.Size(194, 24);
            this._tsmSuaCaChup.Text = "Sửa ca chụp";
            this._tsmSuaCaChup.Click += new System.EventHandler(this._tsmSuaCaChup_Click);
            // 
            // _gridContextMenuRIS
            // 
            this._gridContextMenuRIS.ImageScalingSize = new System.Drawing.Size(20, 20);
            this._gridContextMenuRIS.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._tsmMenuTaoKLRIS});
            this._gridContextMenuRIS.Name = "contextMenuStrip1";
            this._gridContextMenuRIS.Size = new System.Drawing.Size(160, 28);
            // 
            // _tsmMenuTaoKLRIS
            // 
            this._tsmMenuTaoKLRIS.Name = "_tsmMenuTaoKLRIS";
            this._tsmMenuTaoKLRIS.Size = new System.Drawing.Size(159, 24);
            this._tsmMenuTaoKLRIS.Text = "Tạo kết luận";
            this._tsmMenuTaoKLRIS.Click += new System.EventHandler(this._tsmMenuTaoKLRIS_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 721);
            this.Controls.Add(this._tabControlMain);
            this.Controls.Add(this.panelControl20);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Name = "MainForm";
            this.Text = "STM Workstation";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MainForm_FormClosed);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl20)).EndInit();
            this.panelControl20.ResumeLayout(false);
            this.panelControl20.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl21)).EndInit();
            this.panelControl21.ResumeLayout(false);
            this.panelControl21.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._tabControlMain)).EndInit();
            this._tabControlMain.ResumeLayout(false);
            this._gridContextMenuPACS.ResumeLayout(false);
            this._gridContextMenuRIS.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel _tSSLUserName;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem _tsmiLogout;
        private System.Windows.Forms.ToolStripMenuItem dICOMToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem _tsmiOpenPet;
        private DevExpress.XtraTab.XtraTabPage _tabStudyList;
        private DevExpress.XtraTab.XtraTabControl _tabControlMain;
        private System.Windows.Forms.ContextMenuStrip _gridContextMenuPACS;
        private System.Windows.Forms.ToolStripMenuItem _tsmOpenConclusion;
        private System.Windows.Forms.ToolStripMenuItem _tsmOpenViewer;
        private System.Windows.Forms.ToolStripMenuItem _tsmPrintFilm;
        private DevExpress.XtraTab.XtraTabPage _tabDSChiDinh;
        private System.Windows.Forms.ToolStripMenuItem _tsmSuaCaChup;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private System.Windows.Forms.ToolStripStatusLabel _tssNguoiDung;
        private DevExpress.XtraEditors.LabelControl labelControl13;
        private DevExpress.XtraEditors.LabelControl _lbSLCaChup;
        private DevExpress.XtraEditors.PanelControl panelControl20;
        private DevExpress.XtraEditors.PanelControl panelControl21;
        private System.Windows.Forms.ContextMenuStrip _gridContextMenuRIS;
        private System.Windows.Forms.ToolStripMenuItem _tsmMenuTaoKLRIS;
        private System.Windows.Forms.ToolStripMenuItem hỗTrợToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem _tsmInstructionsUse;
        private System.Windows.Forms.ToolStripMenuItem _tsmAboutSoftware;
    }
}

