namespace DeadlockSoundRecorder.Tabs
{
    partial class EditorTab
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
            this.customMediaPlayerLabel = new System.Windows.Forms.Label();
            this.originalMediaPlayerLabel = new System.Windows.Forms.Label();
            this.object_a47f5b7b_0687_4ec4_afdc_ee35129006a8 = new System.Windows.Forms.UserControl();
            this.gainLabel = new System.Windows.Forms.Label();
            this.isLoopedSwitch = new DeadlockSoundRecorder.Controls.CustomSwitch();
            this.installButton = new DeadlockSoundRecorder.Controls.CustomButton();
            this.createPackButton = new DeadlockSoundRecorder.Controls.CustomButton();
            this.packSelect = new DeadlockSoundRecorder.Controls.CustomComboBox();
            this.recordButton = new DeadlockSoundRecorder.Controls.CustomButton();
            this.customAudioPlayer = new DeadlockSoundRecorder.Controls.AudioPlayer();
            this.originalAudioPlayer = new DeadlockSoundRecorder.Controls.AudioPlayer();
            this.filesTreeView = new DeadlockSoundRecorder.CustomTreeView();
            this.deleteSelectedButton = new DeadlockSoundRecorder.Controls.CustomButton();
            this.gainSlider = new DeadlockSoundRecorder.Controls.CustomSlider();
            this.filesTreeViewInfoLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // customMediaPlayerLabel
            // 
            this.customMediaPlayerLabel.AutoSize = true;
            this.customMediaPlayerLabel.Location = new System.Drawing.Point(5, 505);
            this.customMediaPlayerLabel.Name = "customMediaPlayerLabel";
            this.customMediaPlayerLabel.Size = new System.Drawing.Size(45, 13);
            this.customMediaPlayerLabel.TabIndex = 22;
            this.customMediaPlayerLabel.Text = "Custom:";
            // 
            // originalMediaPlayerLabel
            // 
            this.originalMediaPlayerLabel.AutoSize = true;
            this.originalMediaPlayerLabel.Location = new System.Drawing.Point(5, 409);
            this.originalMediaPlayerLabel.Name = "originalMediaPlayerLabel";
            this.originalMediaPlayerLabel.Size = new System.Drawing.Size(45, 13);
            this.originalMediaPlayerLabel.TabIndex = 20;
            this.originalMediaPlayerLabel.Text = "Original:";
            // 
            // object_a47f5b7b_0687_4ec4_afdc_ee35129006a8
            // 
            this.object_a47f5b7b_0687_4ec4_afdc_ee35129006a8.BackColor = System.Drawing.SystemColors.Control;
            this.object_a47f5b7b_0687_4ec4_afdc_ee35129006a8.Location = new System.Drawing.Point(15, 15);
            this.object_a47f5b7b_0687_4ec4_afdc_ee35129006a8.Name = "object_a47f5b7b_0687_4ec4_afdc_ee35129006a8";
            this.object_a47f5b7b_0687_4ec4_afdc_ee35129006a8.Size = new System.Drawing.Size(299, 665);
            this.object_a47f5b7b_0687_4ec4_afdc_ee35129006a8.TabIndex = 0;
            this.object_a47f5b7b_0687_4ec4_afdc_ee35129006a8.Visible = false;
            // 
            // gainLabel
            // 
            this.gainLabel.AutoSize = true;
            this.gainLabel.Location = new System.Drawing.Point(5, 633);
            this.gainLabel.Name = "gainLabel";
            this.gainLabel.Size = new System.Drawing.Size(32, 13);
            this.gainLabel.TabIndex = 28;
            this.gainLabel.Text = "Gain:";
            // 
            // isLoopedSwitch
            // 
            this.isLoopedSwitch.BackColor = System.Drawing.Color.Transparent;
            this.isLoopedSwitch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.isLoopedSwitch.Enabled = false;
            this.isLoopedSwitch.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.isLoopedSwitch.KnobColor = System.Drawing.Color.White;
            this.isLoopedSwitch.Location = new System.Drawing.Point(8, 683);
            this.isLoopedSwitch.Name = "isLoopedSwitch";
            this.isLoopedSwitch.OffColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.isLoopedSwitch.OnColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(235)))), ((int)(((byte)(139)))));
            this.isLoopedSwitch.Size = new System.Drawing.Size(159, 26);
            this.isLoopedSwitch.TabIndex = 36;
            this.isLoopedSwitch.Text = "Loop";
            // 
            // installButton
            // 
            this.installButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.installButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.installButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.installButton.FlatAppearance.BorderSize = 0;
            this.installButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.installButton.ForeColor = System.Drawing.Color.White;
            this.installButton.Location = new System.Drawing.Point(8, 45);
            this.installButton.Name = "installButton";
            this.installButton.Padding = new System.Windows.Forms.Padding(4);
            this.installButton.Size = new System.Drawing.Size(282, 30);
            this.installButton.TabIndex = 35;
            this.installButton.Text = "Install VPK";
            this.installButton.UseVisualStyleBackColor = false;
            this.installButton.Click += new System.EventHandler(this.installButton_Click);
            // 
            // createPackButton
            // 
            this.createPackButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.createPackButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.createPackButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.createPackButton.FlatAppearance.BorderSize = 0;
            this.createPackButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.createPackButton.ForeColor = System.Drawing.Color.White;
            this.createPackButton.Location = new System.Drawing.Point(170, 11);
            this.createPackButton.Name = "createPackButton";
            this.createPackButton.Padding = new System.Windows.Forms.Padding(4);
            this.createPackButton.Size = new System.Drawing.Size(120, 30);
            this.createPackButton.TabIndex = 34;
            this.createPackButton.Text = "Create Pack";
            this.createPackButton.UseVisualStyleBackColor = false;
            this.createPackButton.Click += new System.EventHandler(this.createPackButton_Click);
            // 
            // packSelect
            // 
            this.packSelect.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.packSelect.DataSource = null;
            this.packSelect.Location = new System.Drawing.Point(8, 11);
            this.packSelect.Margin = new System.Windows.Forms.Padding(0);
            this.packSelect.Name = "packSelect";
            this.packSelect.SelectedIndex = -1;
            this.packSelect.SelectedItem = null;
            this.packSelect.SelectedValue = null;
            this.packSelect.Size = new System.Drawing.Size(159, 30);
            this.packSelect.TabIndex = 33;
            // 
            // recordButton
            // 
            this.recordButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.recordButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.recordButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.recordButton.Enabled = false;
            this.recordButton.FlatAppearance.BorderSize = 0;
            this.recordButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.recordButton.ForeColor = System.Drawing.Color.White;
            this.recordButton.Location = new System.Drawing.Point(8, 595);
            this.recordButton.Name = "recordButton";
            this.recordButton.Padding = new System.Windows.Forms.Padding(4);
            this.recordButton.Size = new System.Drawing.Size(282, 30);
            this.recordButton.TabIndex = 32;
            this.recordButton.Text = "Record [F5]";
            this.recordButton.UseVisualStyleBackColor = false;
            this.recordButton.Click += new System.EventHandler(this.recordButton_Click);
            // 
            // customAudioPlayer
            // 
            this.customAudioPlayer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.customAudioPlayer.AudioFilePath = null;
            this.customAudioPlayer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.customAudioPlayer.Location = new System.Drawing.Point(8, 523);
            this.customAudioPlayer.Margin = new System.Windows.Forms.Padding(0);
            this.customAudioPlayer.Name = "customAudioPlayer";
            this.customAudioPlayer.Padding = new System.Windows.Forms.Padding(4);
            this.customAudioPlayer.Size = new System.Drawing.Size(282, 69);
            this.customAudioPlayer.TabIndex = 31;
            // 
            // originalAudioPlayer
            // 
            this.originalAudioPlayer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.originalAudioPlayer.AudioFilePath = null;
            this.originalAudioPlayer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.originalAudioPlayer.Location = new System.Drawing.Point(8, 427);
            this.originalAudioPlayer.Margin = new System.Windows.Forms.Padding(0);
            this.originalAudioPlayer.Name = "originalAudioPlayer";
            this.originalAudioPlayer.Padding = new System.Windows.Forms.Padding(4);
            this.originalAudioPlayer.Size = new System.Drawing.Size(282, 69);
            this.originalAudioPlayer.TabIndex = 30;
            // 
            // filesTreeView
            // 
            this.filesTreeView.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.filesTreeView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.filesTreeView.ForeColor = System.Drawing.Color.White;
            this.filesTreeView.Location = new System.Drawing.Point(8, 81);
            this.filesTreeView.Name = "filesTreeView";
            this.filesTreeView.Padding = new System.Windows.Forms.Padding(4);
            this.filesTreeView.ScrollBarDragColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(235)))), ((int)(((byte)(139)))));
            this.filesTreeView.ScrollBarHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.filesTreeView.ScrollBarThumbColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.filesTreeView.ScrollBarTrackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.filesTreeView.ScrollBarWidth = 12;
            this.filesTreeView.SelectedNode = null;
            this.filesTreeView.Size = new System.Drawing.Size(283, 320);
            this.filesTreeView.TabIndex = 29;
            this.filesTreeView.TreeBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.filesTreeView.TreeForeColor = System.Drawing.Color.White;
            // 
            // deleteSelectedButton
            // 
            this.deleteSelectedButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.deleteSelectedButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(85)))), ((int)(((byte)(73)))));
            this.deleteSelectedButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.deleteSelectedButton.Enabled = false;
            this.deleteSelectedButton.FlatAppearance.BorderSize = 0;
            this.deleteSelectedButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.deleteSelectedButton.ForeColor = System.Drawing.Color.White;
            this.deleteSelectedButton.Location = new System.Drawing.Point(8, 719);
            this.deleteSelectedButton.Name = "deleteSelectedButton";
            this.deleteSelectedButton.Padding = new System.Windows.Forms.Padding(4);
            this.deleteSelectedButton.Size = new System.Drawing.Size(282, 30);
            this.deleteSelectedButton.TabIndex = 37;
            this.deleteSelectedButton.Text = "Delete selected [DEL]";
            this.deleteSelectedButton.UseVisualStyleBackColor = false;
            this.deleteSelectedButton.Variant = DeadlockSoundRecorder.Controls.ButtonVariant.Destructive;
            this.deleteSelectedButton.Click += new System.EventHandler(this.deleteSelectedButton_Click);
            // 
            // gainSlider
            // 
            this.gainSlider.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gainSlider.Cursor = System.Windows.Forms.Cursors.Hand;
            this.gainSlider.ForeColor = System.Drawing.Color.White;
            this.gainSlider.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(235)))), ((int)(((byte)(139)))));
            this.gainSlider.Location = new System.Drawing.Point(8, 650);
            this.gainSlider.Maximum = 12;
            this.gainSlider.Minimum = -12;
            this.gainSlider.Name = "gainSlider";
            this.gainSlider.ProgressColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(235)))), ((int)(((byte)(139)))));
            this.gainSlider.Size = new System.Drawing.Size(283, 32);
            this.gainSlider.TabIndex = 38;
            this.gainSlider.Text = "customSlider1";
            this.gainSlider.ThumbColor = System.Drawing.Color.White;
            this.gainSlider.TrackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.gainSlider.Value = 12;
            // 
            // filesTreeViewInfoLabel
            // 
            this.filesTreeViewInfoLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.filesTreeViewInfoLabel.Location = new System.Drawing.Point(8, 81);
            this.filesTreeViewInfoLabel.Name = "filesTreeViewInfoLabel";
            this.filesTreeViewInfoLabel.Padding = new System.Windows.Forms.Padding(16);
            this.filesTreeViewInfoLabel.Size = new System.Drawing.Size(291, 60);
            this.filesTreeViewInfoLabel.TabIndex = 39;
            this.filesTreeViewInfoLabel.Text = "Set the game folder and decompile sources in the settings to load audio files";
            this.filesTreeViewInfoLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // EditorTab
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.filesTreeViewInfoLabel);
            this.Controls.Add(this.gainSlider);
            this.Controls.Add(this.deleteSelectedButton);
            this.Controls.Add(this.isLoopedSwitch);
            this.Controls.Add(this.installButton);
            this.Controls.Add(this.createPackButton);
            this.Controls.Add(this.packSelect);
            this.Controls.Add(this.recordButton);
            this.Controls.Add(this.customAudioPlayer);
            this.Controls.Add(this.originalAudioPlayer);
            this.Controls.Add(this.filesTreeView);
            this.Controls.Add(this.gainLabel);
            this.Controls.Add(this.customMediaPlayerLabel);
            this.Controls.Add(this.originalMediaPlayerLabel);
            this.Name = "EditorTab";
            this.Size = new System.Drawing.Size(299, 773);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label customMediaPlayerLabel;
        private System.Windows.Forms.Label originalMediaPlayerLabel;
        private System.Windows.Forms.UserControl object_a47f5b7b_0687_4ec4_afdc_ee35129006a8;
        private System.Windows.Forms.Label gainLabel;
        private CustomTreeView filesTreeView;
        private Controls.AudioPlayer originalAudioPlayer;
        private Controls.AudioPlayer customAudioPlayer;
        private Controls.CustomButton recordButton;
        private Controls.CustomComboBox packSelect;
        private Controls.CustomButton createPackButton;
        private Controls.CustomButton installButton;
        private Controls.CustomSwitch isLoopedSwitch;
        private Controls.CustomButton deleteSelectedButton;
        private Controls.CustomSlider gainSlider;
        private System.Windows.Forms.Label filesTreeViewInfoLabel;
    }
}
