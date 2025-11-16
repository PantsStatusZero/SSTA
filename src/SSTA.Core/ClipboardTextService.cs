using System;

namespace SSTA.Core
{
    public sealed class ClipboardTextService
    {
        private readonly IClipboardProvider _clipboardProvider;

        public ClipboardTextService(IClipboardProvider clipboardProvider)
        {
            _clipboardProvider = clipboardProvider ?? throw new ArgumentNullException(nameof(clipboardProvider));
        }

        public string? GetClipboardTextOrNull()
        {
            if (!_clipboardProvider.ContainsText())
            {
                return null;
            }

            return _clipboardProvider.GetText();
        }
    }
}
