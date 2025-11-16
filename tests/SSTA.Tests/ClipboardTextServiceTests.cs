using SSTA.Core;
using Xunit;

namespace SSTA.Tests
{
    public class ClipboardTextServiceTests
    {
        [Fact]
        public void ReturnsTextWhenClipboardContainsText()
        {
            var provider = new TestClipboardProvider(hasText: true, "Hello");
            var service = new ClipboardTextService(provider);

            var result = service.GetClipboardTextOrNull();

            Assert.Equal("Hello", result);
        }

        [Fact]
        public void ReturnsNullWhenClipboardIsEmpty()
        {
            var provider = new TestClipboardProvider(hasText: false, text: null);
            var service = new ClipboardTextService(provider);

            var result = service.GetClipboardTextOrNull();

            Assert.Null(result);
        }

        private sealed class TestClipboardProvider : IClipboardProvider
        {
            private readonly bool _hasText;
            private readonly string? _text;

            public TestClipboardProvider(bool hasText, string? text)
            {
                _hasText = hasText;
                _text = text;
            }

            public bool ContainsText() => _hasText;

            public string? GetText() => _text;
        }
    }
}
