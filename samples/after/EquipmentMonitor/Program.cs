using System;
using System.Drawing;
using System.Windows.Forms;

namespace EquipmentMonitor
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            // Must run before the first window is created.
            // The .NET Framework app was laid out with Microsoft Sans Serif 8.25pt.
            // .NET Core 3.0+ defaults to Segoe UI 9pt, which makes labels wider and taller,
            // so hand-placed controls overlap or get clipped. Pin the old font first,
            // check every form, and move to the new font later as a separate change.
            Application.SetDefaultFont(new Font("Microsoft Sans Serif", 8.25f));

            // .NET Framework apps without a manifest ran as "DPI unaware" (Windows stretched them).
            // SystemAware is the closest safe choice for forms designed at 96 DPI.
            Application.SetHighDpiMode(HighDpiMode.SystemAware);

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
