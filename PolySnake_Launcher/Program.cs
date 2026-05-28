using System;
using System.Drawing;
using System.Windows.Forms;

namespace PolySnake_Launcher
{
    /// <summary>
    /// Configuration driver and entry point of the PolySnake Launcher application.
    /// </summary>
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Initialize system configurations for WinForms rendering styles
            ApplicationConfiguration.Initialize();
            
            // Try to load custom TrueType fonts and apply globally as default control styles
            CustomFontManager.Initialize();
            if (CustomFontManager.CustomFontFamily != null)
            {
                Application.SetDefaultFont(new Font(CustomFontManager.CustomFontFamily, 10f));
            }
            
            // Execute launcher home screen
            Application.Run(new HomeForm());
        }
    }
}