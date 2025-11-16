using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security;
using System.Speech.Synthesis;

namespace SSTA.Core
{
    /// <summary>
    /// Wraps <see cref="SpeechSynthesizer"/> to provide a testable abstraction over SAPI 5 voices.
    /// </summary>
    public sealed class TtsEngine : IDisposable
    {
        private readonly ISpeechSynthesizer _synthesizer;
        private bool _disposed;

        public TtsEngine()
            : this(new SystemSpeechSynthesizer())
        {
        }

        public TtsEngine(ISpeechSynthesizer synthesizer)
        {
            _synthesizer = synthesizer ?? throw new ArgumentNullException(nameof(synthesizer));
        }

        public int Rate
        {
            get => _synthesizer.Rate;
            set => _synthesizer.Rate = Clamp(value, -5, 5);
        }

        public int Volume
        {
            get => _synthesizer.Volume;
            set => _synthesizer.Volume = Clamp(value, 0, 100);
        }

        public string? VoiceName
        {
            get => _synthesizer.VoiceName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    return;
                }

                _synthesizer.SelectVoice(value);
            }
        }

        public void SpeakAsync(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                throw new ArgumentException("Text must not be empty.", nameof(text));
            }

            _synthesizer.SpeakAsync(text);
        }

        public void SpeakWithPitchAsync(string text, int pitchValue)
        {
            var ssml = BuildSsml(text, pitchValue);
            _synthesizer.SpeakSsmlAsync(ssml);
        }

        public void Pause()
        {
            _synthesizer.Pause();
        }

        public void Resume()
        {
            _synthesizer.Resume();
        }

        public void Stop()
        {
            _synthesizer.SpeakAsyncCancelAll();
        }

        public IReadOnlyList<string> GetInstalledVoiceNames()
        {
            ReadOnlyCollection<InstalledVoice> voices = _synthesizer.GetInstalledVoices();
            return voices
                .Where(v => v?.VoiceInfo != null)
                .Select(v => v.VoiceInfo.Name)
                .ToList();
        }

        public string BuildSsml(string text, int pitchValue)
        {
            if (text == null)
            {
                throw new ArgumentNullException(nameof(text));
            }

            var escapedText = SecurityElement.Escape(text) ?? string.Empty;
            var pitch = FormatPitch(pitchValue);
            return $"<speak version=\"1.0\" xml:lang=\"en-US\"><prosody pitch=\"{pitch}\">{escapedText}</prosody></speak>";
        }

        private static string FormatPitch(int pitchValue)
        {
            const int min = -10;
            const int max = 10;
            int clamped = Clamp(pitchValue, min, max);
            int percentage = clamped * 5;
            string prefix = percentage > 0 ? "+" : string.Empty;
            return percentage == 0 ? "default" : $"{prefix}{percentage}%";
        }

        private static int Clamp(int value, int min, int max)
        {
            if (value < min)
            {
                return min;
            }

            if (value > max)
            {
                return max;
            }

            return value;
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _synthesizer.Dispose();
            _disposed = true;
        }
    }

    public interface ISpeechSynthesizer : IDisposable
    {
        int Rate { get; set; }
        int Volume { get; set; }
        string? VoiceName { get; }
        void SpeakAsync(string text);
        void SpeakSsmlAsync(string ssml);
        void Pause();
        void Resume();
        void SpeakAsyncCancelAll();
        void SelectVoice(string voiceName);
        ReadOnlyCollection<InstalledVoice> GetInstalledVoices();
    }

    internal sealed class SystemSpeechSynthesizer : ISpeechSynthesizer
    {
        private readonly SpeechSynthesizer _inner = new SpeechSynthesizer();

        public int Rate
        {
            get => _inner.Rate;
            set => _inner.Rate = value;
        }

        public int Volume
        {
            get => _inner.Volume;
            set => _inner.Volume = value;
        }

        public string? VoiceName => _inner.Voice?.Name;

        public void SpeakAsync(string text)
        {
            _inner.SpeakAsync(text);
        }

        public void SpeakSsmlAsync(string ssml)
        {
            _inner.SpeakSsmlAsync(ssml);
        }

        public void Pause()
        {
            _inner.Pause();
        }

        public void Resume()
        {
            _inner.Resume();
        }

        public void SpeakAsyncCancelAll()
        {
            _inner.SpeakAsyncCancelAll();
        }

        public void SelectVoice(string voiceName)
        {
            _inner.SelectVoice(voiceName);
        }

        public ReadOnlyCollection<InstalledVoice> GetInstalledVoices()
        {
            return _inner.GetInstalledVoices();
        }

        public void Dispose()
        {
            _inner.Dispose();
        }
    }
}
