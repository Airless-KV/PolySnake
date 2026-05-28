using System;
using System.Drawing;
using System.Windows.Forms;

namespace PolySnake_Launcher
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            
            CustomFontManager.Initialize();
            if (CustomFontManager.CustomFontFamily != null)
            {
                Application.SetDefaultFont(new Font(CustomFontManager.CustomFontFamily, 10f));
            }
            
            Application.Run(new HomeForm());
        }
    }
}