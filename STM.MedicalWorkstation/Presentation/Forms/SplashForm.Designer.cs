
namespace STM.MedicalWorkstation.Presentation.Forms
{
    partial class SplashForm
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
            this._lblAppName = new DevExpress.XtraEditors.LabelControl();
            this._lblVersion = new DevExpress.XtraEditors.LabelControl();
            this._lblStatus = new DevExpress.XtraEditors.LabelControl();
            this._progressBar = new System.Windows.Forms.ProgressBar();
            this.SuspendLayout();
            //
            // _lblAppName
            //
            this._lblAppName.Appearance.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this._lblAppName.Appearance.Options.UseFont = true;
            this._lblAppName.Location = new System.Drawing.Point(24, 30);
            this._lblAppName.Name = "_lblAppName";
            this._lblAppName.Size = new System.Drawing.Size(220, 24);
            this._lblAppName.TabIndex = 0;
            this._lblAppName.Text = "STM Medical Workstation";
            //
            // _lblVersion
            //
            this._lblVersion.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._lblVersion.Appearance.Options.UseFont = true;
            this._lblVersion.Appearance.ForeColor = System.Drawing.Color.Gray;
            this._lblVersion.Location = new System.Drawing.Point(24, 60);
            this._lblVersion.Name = "_lblVersion";
            this._lblVersion.Size = new System.Drawing.Size(60, 16);
            this._lblVersion.TabIndex = 1;
            this._lblVersion.Text = "v1.0.0.0";
            //
            // _lblStatus
            //
            this._lblStatus.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._lblStatus.Appearance.Options.UseFont = true;
            this._lblStatus.Location = new System.Drawing.Point(24, 122);
            this._lblStatus.Name = "_lblStatus";
            this._lblStatus.Size = new System.Drawing.Size(180, 16);
            this._lblStatus.TabIndex = 2;
            this._lblStatus.Text = "Đang khởi động...";
            //
            // _progressBar
            //
            this._progressBar.Location = new System.Drawing.Point(24, 145);
            this._progressBar.Name = "_progressBar";
            this._progressBar.Size = new System.Drawing.Size(352, 12);
            this._progressBar.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this._progressBar.MarqueeAnimationSpeed = 30;
            this._progressBar.TabIndex = 3;
            //
            // SplashForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 190);
            this.Controls.Add(this._progressBar);
            this.Controls.Add(this._lblStatus);
            this.Controls.Add(this._lblVersion);
            this.Controls.Add(this._lblAppName);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "SplashForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.LabelControl _lblAppName;
        private DevExpress.XtraEditors.LabelControl _lblVersion;
        private DevExpress.XtraEditors.LabelControl _lblStatus;
        private System.Windows.Forms.ProgressBar _progressBar;
    }
}
