namespace SSTA.Core
{
    public interface IClipboardProvider
    {
        bool ContainsText();

        string? GetText();
    }
}
