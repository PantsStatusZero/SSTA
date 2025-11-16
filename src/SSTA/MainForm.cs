using System;
using System.Linq;
using System.Windows.Forms;
using SSTA.Core;

namespace SSTA
{
    public partial class MainForm : Form
    {
        private readonly TtsEngine _ttsEngine;
        private readonly ClipboardTextService _clipboardTextService;
        private readonly Timer _clipboardTimer;

        public MainForm(TtsEngine ttsEngine, ClipboardTextService clipboardTextService)
        {
            _ttsEngine = ttsEngine ?? throw new ArgumentNullException(nameof(ttsEngine));
            _clipboardTextService = clipboardTextService ?? throw new ArgumentNullException(nameof(clipboardTextService));

            InitializeComponent();

            _clipboardTimer = new Timer { Interval = 1500 };
            _clipboardTimer.Tick += ClipboardTimerOnTick;

            trackSpeed.Value = _ttsEngine.Rate;
            trackVolume.Value = _ttsEngine.Volume;

            Load += (_, _) => InitializeUiState();
        }

        private void InitializeUiState()
        {
            PopulateVoices();
        }

        private void PopulateVoices()
        {
            cmbVoices.Items.Clear();
            var voices = _ttsEngine.GetInstalledVoiceNames();
            if (voices.Count == 0)
            {
                cmbVoices.Items.Add("No voices detected");
                cmbVoices.Enabled = false;
                return;
            }

            foreach (var voice in voices.OrderBy(v => v))
            {
                cmbVoices.Items.Add(voice);
            }

            cmbVoices.Enabled = true;
            if (!string.IsNullOrWhiteSpace(_ttsEngine.VoiceName))
            {
                var index = cmbVoices.FindStringExact(_ttsEngine.VoiceName);
                if (index >= 0)
                {
                    cmbVoices.SelectedIndex = index;
                    return;
                }
            }

            cmbVoices.SelectedIndex = 0;
        }

        private void BtnReadClick(object? sender, EventArgs e)
        {
            SpeakCurrentText();
        }

        private void BtnPauseClick(object? sender, EventArgs e)
        {
            _ttsEngine.Pause();
        }

        private void BtnStopClick(object? sender, EventArgs e)
        {
            _ttsEngine.Stop();
        }

        private void BtnReadClipboardClick(object? sender, EventArgs e)
        {
            TryReadClipboardTextAndSpeak();
        }

        private void ChkWatchClipboardCheckedChanged(object? sender, EventArgs e)
        {
            if (chkWatchClipboard.Checked)
            {
                _clipboardTimer.Start();
            }
            else
            {
                _clipboardTimer.Stop();
            }
        }

        private void CmbVoicesSelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbVoices.SelectedItem is string voiceName && cmbVoices.Enabled)
            {
                _ttsEngine.VoiceName = voiceName;
            }
        }

        private void TrackSpeedValueChanged(object? sender, EventArgs e)
        {
            _ttsEngine.Rate = trackSpeed.Value;
        }

        private void TrackVolumeValueChanged(object? sender, EventArgs e)
        {
            _ttsEngine.Volume = trackVolume.Value;
        }

        private void ClipboardTimerOnTick(object? sender, EventArgs e)
        {
            if (!chkWatchClipboard.Checked)
            {
                return;
            }

            TryReadClipboardTextAndSpeak();
        }

        private void SpeakCurrentText()
        {
            var text = txtMainText.Text;
            if (string.IsNullOrWhiteSpace(text))
            {
                return;
            }

            var pitch = trackPitch.Value;
            if (pitch == 0)
            {
                _ttsEngine.SpeakAsync(text);
            }
            else
            {
                _ttsEngine.SpeakWithPitchAsync(text, pitch);
            }
        }

        private void TryReadClipboardTextAndSpeak()
        {
            var clipboardText = _clipboardTextService.GetClipboardTextOrNull();
            if (string.IsNullOrEmpty(clipboardText))
            {
                return;
            }

            txtMainText.Text = clipboardText;
            SpeakCurrentText();
        }
    }
}
