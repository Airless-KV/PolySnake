using System;
using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;
using System.IO;

namespace PolySnake_Launcher
{
    public static class CustomFontManager
    {
        public static PrivateFontCollection FontCollection = new PrivateFontCollection();
        public static FontFamily? CustomFontFamily { get; private set; }

        public static void Initialize()
        {
            try
            {
                string path = "C:\\Users\\Kahrd\\PolySnake\\PolySnake_Launcher\\Assets\\Minecraft.ttf";
                if (File.Exists(path))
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

            control.Font = new Font(CustomFontFamily, control.Font.Size, control.Font.Style);

            foreach (Control child in control.Controls)
            {
                ApplyToControl(child);
            }
        }
    }
}
