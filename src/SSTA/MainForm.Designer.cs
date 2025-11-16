namespace SSTA
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
                _clipboardTimer?.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.txtMainText = new System.Windows.Forms.TextBox();
            this.btnRead = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnReadClipboard = new System.Windows.Forms.Button();
            this.chkWatchClipboard = new System.Windows.Forms.CheckBox();
            this.cmbVoices = new System.Windows.Forms.ComboBox();
            this.lblVoices = new System.Windows.Forms.Label();
            this.trackSpeed = new System.Windows.Forms.TrackBar();
            this.trackVolume = new System.Windows.Forms.TrackBar();
            this.trackPitch = new System.Windows.Forms.TrackBar();
            this.lblSpeed = new System.Windows.Forms.Label();
            this.lblVolume = new System.Windows.Forms.Label();
            this.lblPitch = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.trackSpeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackVolume)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackPitch)).BeginInit();
            this.SuspendLayout();
            // 
            // txtMainText
            // 
            this.txtMainText.Location = new System.Drawing.Point(12, 12);
            this.txtMainText.Multiline = true;
            this.txtMainText.Name = "txtMainText";
            this.txtMainText.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtMainText.Size = new System.Drawing.Size(516, 180);
            this.txtMainText.TabIndex = 0;
            // 
            // btnRead
            // 
            this.btnRead.Location = new System.Drawing.Point(12, 198);
            this.btnRead.Name = "btnRead";
            this.btnRead.Size = new System.Drawing.Size(90, 32);
            this.btnRead.TabIndex = 1;
            this.btnRead.Text = "Read";
            this.btnRead.UseVisualStyleBackColor = true;
            this.btnRead.Click += new System.EventHandler(this.BtnReadClick);
            // 
            // btnPause
            // 
            this.btnPause.Location = new System.Drawing.Point(108, 198);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(90, 32);
            this.btnPause.TabIndex = 2;
            this.btnPause.Text = "Pause";
            this.btnPause.UseVisualStyleBackColor = true;
            this.btnPause.Click += new System.EventHandler(this.BtnPauseClick);
            // 
            // btnStop
            // 
            this.btnStop.Location = new System.Drawing.Point(204, 198);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(90, 32);
            this.btnStop.TabIndex = 3;
            this.btnStop.Text = "Stop";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.BtnStopClick);
            // 
            // btnReadClipboard
            // 
            this.btnReadClipboard.Location = new System.Drawing.Point(300, 198);
            this.btnReadClipboard.Name = "btnReadClipboard";
            this.btnReadClipboard.Size = new System.Drawing.Size(128, 32);
            this.btnReadClipboard.TabIndex = 4;
            this.btnReadClipboard.Text = "Read Clipboard";
            this.btnReadClipboard.UseVisualStyleBackColor = true;
            this.btnReadClipboard.Click += new System.EventHandler(this.BtnReadClipboardClick);
            // 
            // chkWatchClipboard
            // 
            this.chkWatchClipboard.AutoSize = true;
            this.chkWatchClipboard.Location = new System.Drawing.Point(434, 205);
            this.chkWatchClipboard.Name = "chkWatchClipboard";
            this.chkWatchClipboard.Size = new System.Drawing.Size(113, 19);
            this.chkWatchClipboard.TabIndex = 5;
            this.chkWatchClipboard.Text = "Watch clipboard";
            this.chkWatchClipboard.UseVisualStyleBackColor = true;
            this.chkWatchClipboard.CheckedChanged += new System.EventHandler(this.ChkWatchClipboardCheckedChanged);
            // 
            // cmbVoices
            // 
            this.cmbVoices.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVoices.FormattingEnabled = true;
            this.cmbVoices.Location = new System.Drawing.Point(83, 244);
            this.cmbVoices.Name = "cmbVoices";
            this.cmbVoices.Size = new System.Drawing.Size(445, 23);
            this.cmbVoices.TabIndex = 7;
            this.cmbVoices.SelectedIndexChanged += new System.EventHandler(this.CmbVoicesSelectedIndexChanged);
            // 
            // lblVoices
            // 
            this.lblVoices.AutoSize = true;
            this.lblVoices.Location = new System.Drawing.Point(12, 247);
            this.lblVoices.Name = "lblVoices";
            this.lblVoices.Size = new System.Drawing.Size(43, 15);
            this.lblVoices.TabIndex = 6;
            this.lblVoices.Text = "Voice:";
            // 
            // trackSpeed
            // 
            this.trackSpeed.LargeChange = 1;
            this.trackSpeed.Location = new System.Drawing.Point(83, 285);
            this.trackSpeed.Maximum = 5;
            this.trackSpeed.Minimum = -5;
            this.trackSpeed.Name = "trackSpeed";
            this.trackSpeed.Size = new System.Drawing.Size(445, 45);
            this.trackSpeed.TabIndex = 8;
            this.trackSpeed.TickFrequency = 1;
            this.trackSpeed.ValueChanged += new System.EventHandler(this.TrackSpeedValueChanged);
            // 
            // trackVolume
            // 
            this.trackVolume.Location = new System.Drawing.Point(83, 336);
            this.trackVolume.Maximum = 100;
            this.trackVolume.Name = "trackVolume";
            this.trackVolume.Size = new System.Drawing.Size(445, 45);
            this.trackVolume.TabIndex = 9;
            this.trackVolume.TickFrequency = 5;
            this.trackVolume.ValueChanged += new System.EventHandler(this.TrackVolumeValueChanged);
            // 
            // trackPitch
            // 
            this.trackPitch.Location = new System.Drawing.Point(83, 387);
            this.trackPitch.Maximum = 10;
            this.trackPitch.Minimum = -10;
            this.trackPitch.Name = "trackPitch";
            this.trackPitch.Size = new System.Drawing.Size(445, 45);
            this.trackPitch.TabIndex = 10;
            this.trackPitch.TickFrequency = 1;
            // 
            // lblSpeed
            // 
            this.lblSpeed.AutoSize = true;
            this.lblSpeed.Location = new System.Drawing.Point(12, 285);
            this.lblSpeed.Name = "lblSpeed";
            this.lblSpeed.Size = new System.Drawing.Size(42, 15);
            this.lblSpeed.TabIndex = 11;
            this.lblSpeed.Text = "Speed";
            // 
            // lblVolume
            // 
            this.lblVolume.AutoSize = true;
            this.lblVolume.Location = new System.Drawing.Point(12, 336);
            this.lblVolume.Name = "lblVolume";
            this.lblVolume.Size = new System.Drawing.Size(49, 15);
            this.lblVolume.TabIndex = 12;
            this.lblVolume.Text = "Volume";
            // 
            // lblPitch
            // 
            this.lblPitch.AutoSize = true;
            this.lblPitch.Location = new System.Drawing.Point(12, 387);
            this.lblPitch.Name = "lblPitch";
            this.lblPitch.Size = new System.Drawing.Size(36, 15);
            this.lblPitch.TabIndex = 13;
            this.lblPitch.Text = "Pitch";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(540, 438);
            this.Controls.Add(this.lblPitch);
            this.Controls.Add(this.lblVolume);
            this.Controls.Add(this.lblSpeed);
            this.Controls.Add(this.trackPitch);
            this.Controls.Add(this.trackVolume);
            this.Controls.Add(this.trackSpeed);
            this.Controls.Add(this.cmbVoices);
            this.Controls.Add(this.lblVoices);
            this.Controls.Add(this.chkWatchClipboard);
            this.Controls.Add(this.btnReadClipboard);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.btnPause);
            this.Controls.Add(this.btnRead);
            this.Controls.Add(this.txtMainText);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SSTA";
            ((System.ComponentModel.ISupportInitialize)(this.trackSpeed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackVolume)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackPitch)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtMainText;
        private System.Windows.Forms.Button btnRead;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnReadClipboard;
        private System.Windows.Forms.CheckBox chkWatchClipboard;
        private System.Windows.Forms.ComboBox cmbVoices;
        private System.Windows.Forms.Label lblVoices;
        private System.Windows.Forms.TrackBar trackSpeed;
        private System.Windows.Forms.TrackBar trackVolume;
        private System.Windows.Forms.TrackBar trackPitch;
        private System.Windows.Forms.Label lblSpeed;
        private System.Windows.Forms.Label lblVolume;
        private System.Windows.Forms.Label lblPitch;
    }
}
