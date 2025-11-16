using System;
using SSTA.Core;
using Xunit;

namespace SSTA.Tests
{
    public class TtsEngineTests
    {
        [Fact]
        public void Rate_IsClampedBetweenNegativeFiveAndFive()
        {
            var synthesizer = new FakeSpeechSynthesizer();
            var engine = new TtsEngine(synthesizer);

            engine.Rate = 10;
            Assert.Equal(5, synthesizer.Rate);

            engine.Rate = -10;
            Assert.Equal(-5, synthesizer.Rate);
        }

        [Fact]
        public void Volume_IsClampedBetweenZeroAndOneHundred()
        {
            var synthesizer = new FakeSpeechSynthesizer();
            var engine = new TtsEngine(synthesizer);

            engine.Volume = 500;
            Assert.Equal(100, synthesizer.Volume);

            engine.Volume = -12;
            Assert.Equal(0, synthesizer.Volume);
        }

        [Fact]
        public void BuildSsml_WrapsTextInSpeakAndProsody()
        {
            var engine = new TtsEngine(new FakeSpeechSynthesizer());
            var text = "<hello> & \"world\"";

            var ssml = engine.BuildSsml(text, 5);

            Assert.StartsWith("<speak", ssml, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("<prosody", ssml, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("&lt;hello&gt;", ssml);
            Assert.Contains("&amp;", ssml);
            Assert.Contains("pitch=\"+25%\"", ssml);
            Assert.EndsWith("</speak>", ssml, StringComparison.OrdinalIgnoreCase);
        }
    }

    internal sealed class FakeSpeechSynthesizer : ISpeechSynthesizer
    {
        public int Rate { get; set; }

        public int Volume { get; set; }

        public string? VoiceName { get; private set; }

        public bool WasSpeakCalled { get; private set; }

        public void SpeakAsync(string text)
        {
            WasSpeakCalled = true;
        }

        public void SpeakSsmlAsync(string ssml)
        {
            WasSpeakCalled = true;
        }

        public void Pause()
        {
        }

        public void Resume()
        {
        }

        public void SpeakAsyncCancelAll()
        {
        }

        public void SelectVoice(string voiceName)
        {
            VoiceName = voiceName;
        }

        public System.Collections.ObjectModel.ReadOnlyCollection<System.Speech.Synthesis.InstalledVoice> GetInstalledVoices()
        {
            return new System.Collections.ObjectModel.ReadOnlyCollection<System.Speech.Synthesis.InstalledVoice>(Array.Empty<System.Speech.Synthesis.InstalledVoice>());
        }

        public void Dispose()
        {
        }
    }
}
