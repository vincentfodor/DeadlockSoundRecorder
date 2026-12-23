namespace DeadlockSoundRecorder.Tabs
{
    partial class VoicesTab
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.presetComboBoxLabel = new System.Windows.Forms.Label();
            this.effectsRack = new DeadlockSoundRecorder.Controls.EffectsRack();
            this.createVoiceButton = new DeadlockSoundRecorder.Controls.CustomButton();
            this.voiceComboBox = new DeadlockSoundRecorder.Controls.PresetComboBox();
            this.recordButton = new DeadlockSoundRecorder.Controls.CustomButton();
            this.audioPlayer = new DeadlockSoundRecorder.Controls.AudioPlayer();
            this.SuspendLayout();
            // 
            // presetComboBoxLabel
            // 
            this.presetComboBoxLabel.AutoSize = true;
            this.presetComboBoxLabel.Location = new System.Drawing.Point(5, 8);
            this.presetComboBoxLabel.Name = "presetComboBoxLabel";
            this.presetComboBoxLabel.Size = new System.Drawing.Size(34, 13);
            this.presetComboBoxLabel.TabIndex = 56;
            this.presetComboBoxLabel.Text = "Voice";
            // 
            // effectsRack
            // 
            this.effectsRack.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.effectsRack.Enabled = false;
            this.effectsRack.Location = new System.Drawing.Point(8, 178);
            this.effectsRack.Name = "effectsRack";
            this.effectsRack.Size = new System.Drawing.Size(595, 200);
            this.effectsRack.TabIndex = 58;
            this.effectsRack.VoiceEnabled = false;
            // 
            // createVoiceButton
            // 
            this.createVoiceButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.createVoiceButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.createVoiceButton.FlatAppearance.BorderSize = 0;
            this.createVoiceButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.createVoiceButton.ForeColor = System.Drawing.Color.White;
            this.createVoiceButton.Location = new System.Drawing.Point(170, 25);
            this.createVoiceButton.Name = "createVoiceButton";
            this.createVoiceButton.Padding = new System.Windows.Forms.Padding(4);
            this.createVoiceButton.Size = new System.Drawing.Size(120, 30);
            this.createVoiceButton.TabIndex = 57;
            this.createVoiceButton.Text = "Create Voice";
            this.createVoiceButton.UseVisualStyleBackColor = false;
            this.createVoiceButton.Click += new System.EventHandler(this.createVoiceButton_Click);
            // 
            // voiceComboBox
            // 
            this.voiceComboBox.DataSource = null;
            this.voiceComboBox.DisplayMember = "";
            this.voiceComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.voiceComboBox.Location = new System.Drawing.Point(8, 25);
            this.voiceComboBox.Margin = new System.Windows.Forms.Padding(6, 0, 0, 6);
            this.voiceComboBox.Name = "voiceComboBox";
            this.voiceComboBox.PlaceholderText = "";
            this.voiceComboBox.SelectedIndex = -1;
            this.voiceComboBox.SelectedItem = null;
            this.voiceComboBox.SelectedValue = null;
            this.voiceComboBox.Size = new System.Drawing.Size(159, 30);
            this.voiceComboBox.TabIndex = 55;
            this.voiceComboBox.ValueMember = "";
            // 
            // recordButton
            // 
            this.recordButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.recordButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.recordButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.recordButton.FlatAppearance.BorderSize = 0;
            this.recordButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.recordButton.ForeColor = System.Drawing.Color.White;
            this.recordButton.Location = new System.Drawing.Point(467, 137);
            this.recordButton.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.recordButton.Name = "recordButton";
            this.recordButton.Padding = new System.Windows.Forms.Padding(4);
            this.recordButton.Size = new System.Drawing.Size(136, 30);
            this.recordButton.TabIndex = 1;
            this.recordButton.Text = "Record [F5]";
            this.recordButton.UseVisualStyleBackColor = false;
            this.recordButton.Click += new System.EventHandler(this.recordButton_Click);
            // 
            // audioPlayer
            // 
            this.audioPlayer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.audioPlayer.AudioFilePath = null;
            this.audioPlayer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.audioPlayer.Location = new System.Drawing.Point(8, 61);
            this.audioPlayer.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.audioPlayer.Name = "audioPlayer";
            this.audioPlayer.Padding = new System.Windows.Forms.Padding(4);
            this.audioPlayer.Size = new System.Drawing.Size(595, 68);
            this.audioPlayer.TabIndex = 0;
            this.audioPlayer.TrimEnd = System.TimeSpan.Parse("00:00:00");
            this.audioPlayer.TrimHandlesEnabled = false;
            this.audioPlayer.TrimStart = System.TimeSpan.Parse("00:00:00");
            // 
            // VoicesTab
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.effectsRack);
            this.Controls.Add(this.createVoiceButton);
            this.Controls.Add(this.presetComboBoxLabel);
            this.Controls.Add(this.voiceComboBox);
            this.Controls.Add(this.recordButton);
            this.Controls.Add(this.audioPlayer);
            this.Name = "VoicesTab";
            this.Padding = new System.Windows.Forms.Padding(8);
            this.Size = new System.Drawing.Size(611, 403);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Controls.AudioPlayer audioPlayer;
        private Controls.CustomButton recordButton;
        private System.Windows.Forms.Label presetComboBoxLabel;
        private Controls.PresetComboBox voiceComboBox;
        private Controls.CustomButton createVoiceButton;
        private Controls.EffectsRack effectsRack;
    }
}
