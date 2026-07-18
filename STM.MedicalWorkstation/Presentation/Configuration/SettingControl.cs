using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace STM.MedicalWorkstation.Presentation.Configuration
{
    public partial class SettingControl : XtraUserControl
    {
        private readonly Dictionary<string, Control> _pages = new Dictionary<string, Control>();

        public SettingControl()
        {
            InitializeComponent();
        }

        private void SettingControl_Load(object sender, EventArgs e)
        {
            SelectPage(_btnNavTemplate);
        }

        private void NavButton_Click(object sender, EventArgs e)
        {
            SelectPage((SimpleButton)sender);
        }

        private void SelectPage(SimpleButton button)
        {
            foreach (var navButton in new[] { _btnNavTemplate, _btnNavShortcut, _btnNavServer, _btnNavPassword })
            {
                bool selected = navButton == button;
                navButton.Appearance.Font = new Font("Segoe UI", 10.2F, selected ? FontStyle.Bold : FontStyle.Regular);
                navButton.Appearance.Options.UseFont = true;
            }

            if (!_pages.TryGetValue(button.Name, out var page))
            {
                page = CreatePage(button.Name);
                page.Dock = DockStyle.Fill;
                _pages[button.Name] = page;
                _panelContent.Controls.Add(page);
            }

            page.BringToFront();
        }

        private Control CreatePage(string navButtonName)
        {
            switch (navButtonName)
            {
                case nameof(_btnNavTemplate):
                    return new ReportTemplateManager();
                case nameof(_btnNavShortcut):
                    return new ShortcutSettingControl();
                case nameof(_btnNavServer):
                    return new ServerSettingControl();
                case nameof(_btnNavPassword):
                    return new ChangePasswordControl();
                default:
                    throw new ArgumentOutOfRangeException(nameof(navButtonName), navButtonName, null);
            }
        }
    }
}
