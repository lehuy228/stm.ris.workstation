using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;

namespace STM.MedicalWorkstation.Presentation.Theme
{
    /// <summary>
    /// Cấu hình giao diện toàn cục của ứng dụng (skin tối kiểu Visual Studio Dark).
    /// Đây là NƠI DUY NHẤT định nghĩa skin, font và màu — đổi ở đây là toàn bộ app đổi theo,
    /// không hardcode font/màu trong từng màn hình.
    ///
    /// Cách dùng:
    ///  - Program.Main gọi <see cref="Apply"/> một lần trước khi tạo form đầu tiên.
    ///  - Mỗi Form/UserControl gọi <see cref="ApplyTo"/> ngay sau InitializeComponent().
    /// </summary>
    public static class AppTheme
    {
        public const string SkinName = "Visual Studio 2013 Dark";

        // ---- Font dùng chung: đổi 1 chỗ này là chữ toàn ứng dụng đổi theo ----
        public static readonly Font DefaultFont = new Font("Segoe UI", 9.75F);

        // ---- Bảng màu dùng chung ----
        /// <summary>Nền chung cho các bề mặt (form, panel, ô nhập của control WinForms chuẩn).</summary>
        public static readonly Color SurfaceColor = Color.FromArgb(45, 45, 48);

        /// <summary>Nền menu xổ xuống / vùng chìm sâu hơn nền chung.</summary>
        public static readonly Color DropDownColor = Color.FromArgb(27, 27, 28);

        /// <summary>Nền khi rê chuột lên menu/nút.</summary>
        public static readonly Color HoverColor = Color.FromArgb(62, 62, 64);

        /// <summary>Màu viền/đường phân cách.</summary>
        public static readonly Color BorderColor = Color.FromArgb(51, 51, 55);

        /// <summary>Nền tab đang được chọn.</summary>
        public static readonly Color HeaderActiveColor = Color.FromArgb(63, 63, 70);

        /// <summary>Màu chữ mặc định trên nền tối.</summary>
        public static readonly Color TextColor = Color.FromArgb(241, 241, 241);

        /// <summary>Màu nhấn (tên người dùng, số liệu nổi bật...).</summary>
        public static readonly Color AccentColor = Color.MediumTurquoise;

        /// <summary>Màu nhấn xanh kiểu Visual Studio (viền chọn, nút nhấn...).</summary>
        public static readonly Color AccentBlueColor = Color.FromArgb(0, 122, 204);

        /// <summary>Màu cảnh báo/nổi bật đỏ, đủ sáng để đọc trên nền tối.</summary>
        public static readonly Color WarningTextColor = Color.FromArgb(255, 120, 120);

        /// <summary>
        /// Áp dụng skin tối + font mặc định cho toàn bộ ứng dụng.
        /// Gọi một lần duy nhất trong Program.Main trước khi tạo form đầu tiên.
        /// </summary>
        public static void Apply()
        {
            DevExpress.Skins.SkinManager.EnableFormSkins();
            UserLookAndFeel.Default.SetSkinStyle(SkinStyle.VisualStudio2013Dark);

            // Font mặc định cho mọi control DevExpress — control nào không tự đặt font sẽ dùng font này.
            WindowsFormsSettings.DefaultFont = DefaultFont;
            AppearanceObject.DefaultFont = DefaultFont;

            ToolStripManager.Renderer = new VsDarkToolStripRenderer();
        }

        /// <summary>
        /// Chuẩn hóa đệ quy toàn bộ cây control về theme chung:
        ///  - gắn lại skin cho control DevExpress bị tách khỏi skin (UseDefaultLookAndFeel = false trong Designer);
        ///  - bỏ các font tự đặt rải rác để mọi chữ dùng <see cref="DefaultFont"/>;
        ///  - tô màu các control WinForms chuẩn (ComboBox, NumericUpDown, TextBox...) không được skin xử lý.
        /// Gọi một lần trong constructor của Form/UserControl, ngay sau InitializeComponent().
        /// </summary>
        public static void ApplyTo(Control root)
        {
            // Phải khóa chiều cao các ô nhập liệu TRƯỚC khi style bất kỳ control nào khác:
            // đổi Font của control cha (bên dưới) sẽ cascade Font ambient xuống toàn bộ con,
            // khiến AutoHeight của BaseEdit co lại theo font mới nếu chưa bị khóa từ đầu.
            LockEditHeights(root);
            StyleControl(root);
            foreach (Control child in root.Controls)
                ApplyTo(child);
        }

        private static void LockEditHeights(Control control)
        {
            if (control is BaseEdit edit)
            {
                var originalHeight = edit.Height;
                edit.Properties.AutoHeight = false;
                edit.Height = originalHeight;
            }
            foreach (Control child in control.Controls)
                LockEditHeights(child);
        }

        private static void StyleControl(Control control)
        {
            ReattachSkin(control);

            switch (control)
            {
                case GridControl grid:
                    foreach (var view in grid.ViewCollection.OfType<GridView>())
                    {
                        view.Appearance.Row.Options.UseFont = false;
                        view.Appearance.HeaderPanel.Options.UseFont = false;
                        view.Appearance.GroupRow.Options.UseFont = false;
                    }
                    break;

                case XtraTabControl tabControl:
                    tabControl.BackColor = SurfaceColor;
                    tabControl.AppearancePage.PageClient.BackColor = SurfaceColor;
                    tabControl.AppearancePage.PageClient.Options.UseBackColor = true;
                    tabControl.AppearancePage.Header.BackColor = SurfaceColor;
                    tabControl.AppearancePage.Header.ForeColor = TextColor;
                    tabControl.AppearancePage.Header.Options.UseBackColor = true;
                    tabControl.AppearancePage.Header.Options.UseForeColor = true;
                    tabControl.AppearancePage.HeaderActive.BackColor = HeaderActiveColor;
                    tabControl.AppearancePage.HeaderActive.ForeColor = TextColor;
                    tabControl.AppearancePage.HeaderActive.Options.UseBackColor = true;
                    tabControl.AppearancePage.HeaderActive.Options.UseForeColor = true;
                    break;

                case XtraTabPage tabPage:
                    tabPage.Appearance.PageClient.BackColor = SurfaceColor;
                    tabPage.Appearance.PageClient.Options.UseBackColor = true;
                    break;

                case GroupControl group:
                    group.AppearanceCaption.Options.UseFont = false;
                    break;

                case BaseEdit edit:
                    // Không ép UseFont = false ở đây: nhiều control đã được set font riêng
                    // (kích thước chữ lớn hơn mặc định) trong Designer — ép về font skin mặc định
                    // sẽ làm AutoHeight tính lại chiều cao nhỏ hơn thiết kế.
                    break;

                case SimpleButton button:
                    button.Appearance.Options.UseFont = false;
                    break;

                case LabelControl label:
                    label.Appearance.Options.UseFont = false;
                    break;

                case System.Windows.Forms.ComboBox comboBox:
                    comboBox.FlatStyle = FlatStyle.Flat;
                    comboBox.BackColor = SurfaceColor;
                    comboBox.ForeColor = TextColor;
                    comboBox.Font = DefaultFont;
                    break;

                case NumericUpDown numeric:
                    numeric.BorderStyle = BorderStyle.FixedSingle;
                    numeric.BackColor = SurfaceColor;
                    numeric.ForeColor = TextColor;
                    numeric.Font = DefaultFont;
                    break;

                case TextBoxBase textBox:
                    textBox.BackColor = SurfaceColor;
                    textBox.ForeColor = TextColor;
                    textBox.Font = DefaultFont;
                    break;

                case ToolStrip toolStrip: // MenuStrip, StatusStrip
                    toolStrip.BackColor = SurfaceColor;
                    toolStrip.ForeColor = TextColor;
                    toolStrip.Font = DefaultFont;
                    break;

                case GroupBox groupBox:
                    groupBox.BackColor = SurfaceColor;
                    groupBox.ForeColor = TextColor;
                    groupBox.Font = DefaultFont;
                    break;

                case Label plainLabel:
                    plainLabel.ForeColor = TextColor;
                    plainLabel.Font = DefaultFont;
                    break;

                case Form form:
                    form.BackColor = SurfaceColor;
                    form.ForeColor = TextColor;
                    form.Font = DefaultFont;
                    break;

                case UserControl userControl:
                    userControl.BackColor = SurfaceColor;
                    userControl.ForeColor = TextColor;
                    userControl.Font = DefaultFont;
                    break;

                case Panel panel: // gồm cả TableLayoutPanel/FlowLayoutPanel
                    panel.BackColor = SurfaceColor;
                    panel.ForeColor = TextColor;
                    break;
            }
        }

        /// <summary>
        /// Control DevExpress nào bị Designer tách khỏi skin chung (UseDefaultLookAndFeel = false)
        /// sẽ được gắn lại để ăn theo skin tối toàn cục.
        /// </summary>
        private static void ReattachSkin(Control control)
        {
            // Lưu ý: một số control khai báo LookAndFeel bằng kiểu con (vd: XtraScrollableControl
            // dùng ContainerUserLookAndFeel) nên phải so bằng IsAssignableFrom, không so bằng ==.
            var lookAndFeel = control.GetType().GetProperties()
                .FirstOrDefault(p => p.Name == "LookAndFeel"
                    && typeof(UserLookAndFeel).IsAssignableFrom(p.PropertyType)
                    && p.GetIndexParameters().Length == 0)
                ?.GetValue(control, null) as UserLookAndFeel;
            if (lookAndFeel != null)
                lookAndFeel.UseDefaultLookAndFeel = true;
        }
    }
}
