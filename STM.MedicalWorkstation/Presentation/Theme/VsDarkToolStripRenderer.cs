using System.Drawing;
using System.Windows.Forms;

namespace STM.MedicalWorkstation.Presentation.Theme
{
    /// <summary>
    /// Bảng màu tối kiểu Visual Studio Dark cho MenuStrip/StatusStrip/ContextMenuStrip
    /// (các control WinForms chuẩn không được DevExpress skin xử lý).
    /// </summary>
    public class VsDarkColorTable : ProfessionalColorTable
    {
        private static readonly Color Bg = AppTheme.SurfaceColor;
        private static readonly Color DropDownBg = AppTheme.DropDownColor;
        private static readonly Color HoverBg = AppTheme.HoverColor;
        private static readonly Color BorderColor = AppTheme.BorderColor;
        private static readonly Color Accent = AppTheme.AccentBlueColor;

        public override Color MenuStripGradientBegin => Bg;
        public override Color MenuStripGradientEnd => Bg;
        public override Color StatusStripGradientBegin => Bg;
        public override Color StatusStripGradientEnd => Bg;
        public override Color ToolStripGradientBegin => Bg;
        public override Color ToolStripGradientMiddle => Bg;
        public override Color ToolStripGradientEnd => Bg;
        public override Color ToolStripDropDownBackground => DropDownBg;
        public override Color ToolStripBorder => BorderColor;
        public override Color ImageMarginGradientBegin => DropDownBg;
        public override Color ImageMarginGradientMiddle => DropDownBg;
        public override Color ImageMarginGradientEnd => DropDownBg;
        public override Color MenuBorder => BorderColor;
        public override Color MenuItemBorder => Accent;
        public override Color MenuItemSelected => HoverBg;
        public override Color MenuItemSelectedGradientBegin => HoverBg;
        public override Color MenuItemSelectedGradientEnd => HoverBg;
        public override Color MenuItemPressedGradientBegin => DropDownBg;
        public override Color MenuItemPressedGradientMiddle => DropDownBg;
        public override Color MenuItemPressedGradientEnd => DropDownBg;
        public override Color ButtonSelectedGradientBegin => HoverBg;
        public override Color ButtonSelectedGradientMiddle => HoverBg;
        public override Color ButtonSelectedGradientEnd => HoverBg;
        public override Color ButtonSelectedBorder => Accent;
        public override Color ButtonPressedGradientBegin => Accent;
        public override Color ButtonPressedGradientMiddle => Accent;
        public override Color ButtonPressedGradientEnd => Accent;
        public override Color SeparatorDark => BorderColor;
        public override Color SeparatorLight => BorderColor;
        public override Color CheckBackground => Accent;
        public override Color CheckSelectedBackground => Accent;
        public override Color CheckPressedBackground => Accent;
        public override Color GripDark => BorderColor;
        public override Color GripLight => Bg;
    }

    public class VsDarkToolStripRenderer : ToolStripProfessionalRenderer
    {
        private static readonly Color DefaultText = AppTheme.TextColor;

        public VsDarkToolStripRenderer() : base(new VsDarkColorTable())
        {
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            // Chỉ đổi màu chữ khi item còn dùng màu mặc định (đen) — giữ các màu accent tự đặt.
            if (e.TextColor == SystemColors.ControlText || e.TextColor.ToArgb() == Color.Black.ToArgb())
                e.TextColor = DefaultText;
            base.OnRenderItemText(e);
        }

        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            e.ArrowColor = DefaultText;
            base.OnRenderArrow(e);
        }
    }
}
