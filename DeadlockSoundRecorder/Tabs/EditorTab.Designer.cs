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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditorTab));
            this.deleteSelectedButton = new System.Windows.Forms.Button();
            this.gainTrackBar = new System.Windows.Forms.TrackBar();
            this.installButton = new System.Windows.Forms.Button();
            this.recordButton = new System.Windows.Forms.Button();
            this.customMediaPlayerLabel = new System.Windows.Forms.Label();
            this.customMediaPlayer = new AxWMPLib.AxWindowsMediaPlayer();
            this.originalMediaPlayerLabel = new System.Windows.Forms.Label();
            this.createPackButton = new System.Windows.Forms.Button();
            this.packSelect = new System.Windows.Forms.ComboBox();
            this.originalMediaPlayer = new AxWMPLib.AxWindowsMediaPlayer();
            this.filesTreeView = new System.Windows.Forms.TreeView();
            this.isLoopedCheckBox = new System.Windows.Forms.CheckBox();
            this.object_a47f5b7b_0687_4ec4_afdc_ee35129006a8 = new System.Windows.Forms.UserControl();
            this.gainLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gainTrackBar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.customMediaPlayer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.originalMediaPlayer)).BeginInit();
            this.SuspendLayout();
            // 
            // deleteSelectedButton
            // 
            this.deleteSelectedButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.deleteSelectedButton.BackColor = System.Drawing.Color.IndianRed;
            this.deleteSelectedButton.Enabled = false;
            this.deleteSelectedButton.FlatAppearance.BorderSize = 0;
            this.deleteSelectedButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.deleteSelectedButton.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.deleteSelectedButton.Location = new System.Drawing.Point(8, 651);
            this.deleteSelectedButton.Name = "deleteSelectedButton";
            this.deleteSelectedButton.Size = new System.Drawing.Size(283, 23);
            this.deleteSelectedButton.TabIndex = 26;
            this.deleteSelectedButton.Text = "Delete selected";
            this.deleteSelectedButton.UseVisualStyleBackColor = true;
            this.deleteSelectedButton.Click += new System.EventHandler(this.deleteSelectedButton_Click);
            // 
            // gainTrackBar
            // 
            this.gainTrackBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gainTrackBar.Location = new System.Drawing.Point(8, 600);
            this.gainTrackBar.Minimum = -10;
            this.gainTrackBar.Name = "gainTrackBar";
            this.gainTrackBar.Size = new System.Drawing.Size(283, 45);
            this.gainTrackBar.TabIndex = 25;
            // 
            // installButton
            // 
            this.installButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.installButton.Location = new System.Drawing.Point(8, 39);
            this.installButton.Name = "installButton";
            this.installButton.Size = new System.Drawing.Size(282, 23);
            this.installButton.TabIndex = 24;
            this.installButton.Text = "Install VPK";
            this.installButton.UseVisualStyleBackColor = true;
            this.installButton.Click += new System.EventHandler(this.installButton_Click);
            // 
            // recordButton
            // 
            this.recordButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.recordButton.Enabled = false;
            this.recordButton.Location = new System.Drawing.Point(8, 550);
            this.recordButton.Name = "recordButton";
            this.recordButton.Size = new System.Drawing.Size(283, 23);
            this.recordButton.TabIndex = 23;
            this.recordButton.Text = "Record [F5]";
            this.recordButton.UseVisualStyleBackColor = true;
            // 
            // customMediaPlayerLabel
            // 
            this.customMediaPlayerLabel.AutoSize = true;
            this.customMediaPlayerLabel.Location = new System.Drawing.Point(8, 459);
            this.customMediaPlayerLabel.Name = "customMediaPlayerLabel";
            this.customMediaPlayerLabel.Size = new System.Drawing.Size(45, 13);
            this.customMediaPlayerLabel.TabIndex = 22;
            this.customMediaPlayerLabel.Text = "Custom:";
            // 
            // customMediaPlayer
            // 
            this.customMediaPlayer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.customMediaPlayer.Enabled = true;
            this.customMediaPlayer.Location = new System.Drawing.Point(8, 475);
            this.customMediaPlayer.Name = "customMediaPlayer";
            this.customMediaPlayer.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("customMediaPlayer.OcxState")));
            this.customMediaPlayer.Size = new System.Drawing.Size(283, 45);
            this.customMediaPlayer.TabIndex = 21;
            // 
            // originalMediaPlayerLabel
            // 
            this.originalMediaPlayerLabel.AutoSize = true;
            this.originalMediaPlayerLabel.Location = new System.Drawing.Point(8, 391);
            this.originalMediaPlayerLabel.Name = "originalMediaPlayerLabel";
            this.originalMediaPlayerLabel.Size = new System.Drawing.Size(45, 13);
            this.originalMediaPlayerLabel.TabIndex = 20;
            this.originalMediaPlayerLabel.Text = "Original:";
            // 
            // createPackButton
            // 
            this.createPackButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.createPackButton.Location = new System.Drawing.Point(215, 11);
            this.createPackButton.Name = "createPackButton";
            this.createPackButton.Size = new System.Drawing.Size(75, 23);
            this.createPackButton.TabIndex = 19;
            this.createPackButton.Text = "New Pack";
            this.createPackButton.UseVisualStyleBackColor = true;
            this.createPackButton.Click += new System.EventHandler(this.CreatePackButton_Click);
            // 
            // packSelect
            // 
            this.packSelect.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.packSelect.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.packSelect.FormattingEnabled = true;
            this.packSelect.Location = new System.Drawing.Point(8, 11);
            this.packSelect.Name = "packSelect";
            this.packSelect.Size = new System.Drawing.Size(201, 21);
            this.packSelect.TabIndex = 18;
            // 
            // originalMediaPlayer
            // 
            this.originalMediaPlayer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.originalMediaPlayer.Enabled = true;
            this.originalMediaPlayer.Location = new System.Drawing.Point(8, 407);
            this.originalMediaPlayer.Name = "originalMediaPlayer";
            this.originalMediaPlayer.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("originalMediaPlayer.OcxState")));
            this.originalMediaPlayer.Size = new System.Drawing.Size(283, 45);
            this.originalMediaPlayer.TabIndex = 16;
            // 
            // filesTreeView
            // 
            this.filesTreeView.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.filesTreeView.Enabled = false;
            this.filesTreeView.Location = new System.Drawing.Point(8, 68);
            this.filesTreeView.Name = "filesTreeView";
            this.filesTreeView.Size = new System.Drawing.Size(283, 316);
            this.filesTreeView.TabIndex = 17;
            // 
            // isLoopedCheckBox
            // 
            this.isLoopedCheckBox.AutoSize = true;
            this.isLoopedCheckBox.Enabled = false;
            this.isLoopedCheckBox.Location = new System.Drawing.Point(8, 527);
            this.isLoopedCheckBox.Name = "isLoopedCheckBox";
            this.isLoopedCheckBox.Size = new System.Drawing.Size(50, 17);
            this.isLoopedCheckBox.TabIndex = 27;
            this.isLoopedCheckBox.Text = "Loop";
            this.isLoopedCheckBox.UseVisualStyleBackColor = true;
            this.isLoopedCheckBox.CheckedChanged += new System.EventHandler(this.isLoopedCheckBox_CheckedChanged);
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
            this.gainLabel.Location = new System.Drawing.Point(8, 584);
            this.gainLabel.Name = "gainLabel";
            this.gainLabel.Size = new System.Drawing.Size(32, 13);
            this.gainLabel.TabIndex = 28;
            this.gainLabel.Text = "Gain:";
            // 
            // EditorTab
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gainLabel);
            this.Controls.Add(this.isLoopedCheckBox);
            this.Controls.Add(this.deleteSelectedButton);
            this.Controls.Add(this.gainTrackBar);
            this.Controls.Add(this.installButton);
            this.Controls.Add(this.recordButton);
            this.Controls.Add(this.customMediaPlayerLabel);
            this.Controls.Add(this.customMediaPlayer);
            this.Controls.Add(this.originalMediaPlayerLabel);
            this.Controls.Add(this.createPackButton);
            this.Controls.Add(this.packSelect);
            this.Controls.Add(this.originalMediaPlayer);
            this.Controls.Add(this.filesTreeView);
            this.Name = "EditorTab";
            this.Size = new System.Drawing.Size(299, 683);
            ((System.ComponentModel.ISupportInitialize)(this.gainTrackBar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.customMediaPlayer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.originalMediaPlayer)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button deleteSelectedButton;
        private System.Windows.Forms.TrackBar gainTrackBar;
        private System.Windows.Forms.Button installButton;
        private System.Windows.Forms.Button recordButton;
        private System.Windows.Forms.Label customMediaPlayerLabel;
        private AxWMPLib.AxWindowsMediaPlayer customMediaPlayer;
        private System.Windows.Forms.Label originalMediaPlayerLabel;
        private System.Windows.Forms.Button createPackButton;
        private System.Windows.Forms.ComboBox packSelect;
        private AxWMPLib.AxWindowsMediaPlayer originalMediaPlayer;
        private System.Windows.Forms.TreeView filesTreeView;
        private System.Windows.Forms.CheckBox isLoopedCheckBox;
        private System.Windows.Forms.UserControl object_a47f5b7b_0687_4ec4_afdc_ee35129006a8;
        private System.Windows.Forms.Label gainLabel;
    }
}
