// Forms/ColorPalette.cs
// Central place for all colors used in the app.
// Change values here to restyle the entire UI.

using System.Drawing;

namespace TenderAlertSystem.Forms
{
    public static class ColorPalette
    {
        public static readonly Color HeaderBg    = Color.FromArgb(26,  54,  93);   // Dark navy
        public static readonly Color SidebarBg   = Color.FromArgb(31,  63, 105);   // Navy
        public static readonly Color SidebarHover= Color.FromArgb(42,  82, 128);
        public static readonly Color SidebarText = Color.FromArgb(180, 220, 255);
        public static readonly Color Background  = Color.FromArgb(240, 244, 250);  // Light blue-grey
        public static readonly Color CardBg      = Color.White;
        public static readonly Color Accent      = Color.FromArgb(0,   120, 215);  // Windows blue
        public static readonly Color AccentLight = Color.FromArgb(224, 240, 255);
        public static readonly Color TextDark    = Color.FromArgb(30,  30,  30);
        public static readonly Color TextMid     = Color.FromArgb(90,  90, 110);
        public static readonly Color TextLight   = Color.FromArgb(150, 150, 170);
        public static readonly Color Success     = Color.FromArgb(16,  124,  16);
        public static readonly Color Warning     = Color.FromArgb(200, 120,   0);
        public static readonly Color Danger      = Color.FromArgb(196,  43,  28);
        public static readonly Color BorderLight = Color.FromArgb(210, 220, 235);
        public static readonly Color RowAlt      = Color.FromArgb(248, 251, 255);
    }
}
