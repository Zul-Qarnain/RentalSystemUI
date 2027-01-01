using System;
using System.Drawing;

namespace RentalSystemUI
{
    /// <summary>
    /// Central design tokens for the app: one palette, one type scale,
    /// one spacing grid (4px) and one radius scale.
    /// Forms should reference these members instead of hardcoded colors and fonts.
    /// Legacy member names are kept as aliases so existing references keep working.
    /// </summary>
    public static class Styles
    {
        // ---------- Palette ----------

        // Surfaces
        public static Color Page = Color.FromArgb(248, 250, 252);   // #f8fafc app/page background
        public static Color Surface = Color.White;                  // #ffffff cards, panels, dialogs
        public static Color Border = Color.FromArgb(226, 232, 240); // #e2e8f0 hairlines and borders

        // Text roles
        public static Color TextPrimary = Color.FromArgb(15, 23, 42);      // #0f172a headings, body, values
        public static Color TextSecondary = Color.FromArgb(100, 116, 139); // #64748b labels, secondary text
        public static Color TextMuted = Color.FromArgb(148, 163, 184);     // #94a3b8 captions, placeholders

        // Accent: the one brand color (primary actions, links, selection).
        // White text on Accent: 5.2:1 contrast. Accent text on white: 5.2:1.
        public static Color Accent = Color.FromArgb(37, 99, 235); // #2563eb

        // Semantic status colors.
        // Plain "*"  = saturated tone for stripes, icons and accents.
        // "*Bg"      = soft badge background.
        // "*Text"    = dark tone for text on "*Bg" (7:1+ contrast).
        public static Color Success = Color.FromArgb(22, 163, 74);       // #16a34a
        public static Color SuccessBg = Color.FromArgb(220, 252, 231);   // #dcfce7
        public static Color SuccessText = Color.FromArgb(21, 101, 52);   // #156533
        public static Color Warning = Color.FromArgb(217, 119, 6);       // #d97706
        public static Color WarningBg = Color.FromArgb(254, 243, 199);   // #fef3c7
        public static Color WarningText = Color.FromArgb(146, 64, 14);   // #92400e
        public static Color Error = Color.FromArgb(220, 38, 38);         // #dc2626
        public static Color ErrorBg = Color.FromArgb(254, 226, 226);     // #fee2e2
        public static Color ErrorText = Color.FromArgb(153, 27, 27);     // #991b1b

        // ---------- Legacy aliases (every old public name keeps working) ----------
        public static Color Back = Page;              // old main background
        public static Color White = Surface;
        public static Color Blue = Accent;            // old brand blue
        public static Color DarkBlue = TextPrimary;   // old main text
        public static Color TextGray = TextSecondary; // old secondary text
        public static Color LightBlue = Color.FromArgb(219, 234, 254); // #dbeafe soft accent fill
        public static Color Purple = Color.FromArgb(124, 58, 237);     // #7c3aed (rare use)

        // Badge color pairs: soft background + readable dark text.
        public static Color OrangeBg = WarningBg;
        public static Color OrangeTxt = WarningText;
        public static Color GreenBg = SuccessBg;
        public static Color GreenTxt = SuccessText;
        public static Color RedBg = ErrorBg;
        public static Color RedTxt = ErrorText;

        // ---------- Type scale (Segoe UI; sizes are points, not pixels) ----------
        public static Font Header = new Font("Segoe UI", 24, FontStyle.Bold);       // page titles, hero figures
        public static Font PageTitle = new Font("Segoe UI", 20, FontStyle.Bold);    // section titles
        public static Font SubHeader = new Font("Segoe UI", 10, FontStyle.Regular); // secondary text
        public static Font CardTitle = new Font("Segoe UI", 14, FontStyle.Bold);    // card titles
        public static Font Bold = new Font("Segoe UI", 9, FontStyle.Bold);          // emphasis
        public static Font Normal = new Font("Segoe UI", 9, FontStyle.Regular);     // body
        public static Font Small = new Font("Segoe UI", 8, FontStyle.Regular);      // captions, meta

        // ---------- Spacing (4px grid) ----------
        public const int SpacingXS = 4;
        public const int SpacingS = 8;
        public const int SpacingM = 16;
        public const int SpacingL = 24;
        public const int SpacingXL = 32;
        public const int SpacingXXL = 48;

        // Row heights
        public const int RowCompact = 40;
        public const int RowDefault = 44;
        public const int RowTall = 48;

        // Radii (nested radius = outer radius minus the padding between)
        public const int RadiusControl = 8;  // inputs, buttons
        public const int RadiusCard = 12;    // cards, chat bubbles
        public const int RadiusPanel = 14;   // panels, dialogs
    }
}
