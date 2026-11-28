using System;
using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;
using System.IO;

namespace PolySnake_Launcher
{
    /// <summary>
    /// Utility class responsible for managing and applying a custom TrueType font (.ttf) 
    /// dynamically across all UI controls in the Windows Forms application.
    /// </summary>
    public static class CustomFontManager
    {
        public static PrivateFontCollection FontCollection = new PrivateFontCollection();

        public static FontFamily? CustomFontFamily { get; private set; }

        public static void Initialize()
        {
            try
            {
                string? path = PathResolver.FindExistingFile(
                    Path.Combine("Assets", "Minecraft.ttf"),
                    Path.Combine("PolySnake_Launcher", "Assets", "Minecraft.ttf"));
                if (path != null)
                {
                    FontCollection.AddFontFile(path);
                    CustomFontFamily = FontCollection.Families[0];
                }
                else
                {
                    CustomFontFamily = SystemFonts.DefaultFont.FontFamily;
                }
            }
            catch
            {
                CustomFontFamily = SystemFonts.DefaultFont.FontFamily;
            }
        }

        public static void ApplyToControl(Control control)
        {
            if (CustomFontFamily == null) return;

            // Apply font family update while retaining size and styling attributes
            control.Font = new Font(CustomFontFamily, control.Font.Size, control.Font.Style);

            // Recurse into child controls
            foreach (Control child in control.Controls)
            {
                ApplyToControl(child);
            }
        }
    }
}
