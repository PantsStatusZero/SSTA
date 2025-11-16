using System;
using System.Windows.Forms;
using SSTA.Core;

namespace SSTA
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using var ttsEngine = new TtsEngine();
            var clipboardProvider = new SystemClipboardProvider();
            var clipboardService = new ClipboardTextService(clipboardProvider);

            Application.Run(new MainForm(ttsEngine, clipboardService));
        }
    }
}
