using System.Windows.Forms;

namespace SSTA.Core
{
    public sealed class SystemClipboardProvider : IClipboardProvider
    {
        public bool ContainsText()
        {
            return Clipboard.ContainsText();
        }

        public string? GetText()
        {
            return Clipboard.ContainsText() ? Clipboard.GetText() : null;
        }
    }
}
