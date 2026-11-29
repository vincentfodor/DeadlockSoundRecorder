namespace DeadlockSoundRecorder.Tabs
{
    partial class SettingsTab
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
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.patchGameInfoButton = new System.Windows.Forms.Button();
            this.microphonePanel = new System.Windows.Forms.Panel();
            this.microphoneSelect = new System.Windows.Forms.ComboBox();
            this.microphoneLabel = new System.Windows.Forms.Label();
            this.decompileButton = new System.Windows.Forms.Button();
            this.source2viewerPanel = new System.Windows.Forms.Panel();
            this.source2viewerLabel = new System.Windows.Forms.Label();
            this.source2viewerTextBox = new System.Windows.Forms.TextBox();
            this.source2viewerBrowseButton = new System.Windows.Forms.Button();
            this.settingsSaveButton = new System.Windows.Forms.Button();
            this.vpkEditPanel = new System.Windows.Forms.Panel();
            this.vpkEditLabel = new System.Windows.Forms.Label();
            this.vpkEditTextBox = new System.Windows.Forms.TextBox();
            this.vpkEditBrowseButton = new System.Windows.Forms.Button();
            this.gameFolderPanel = new System.Windows.Forms.Panel();
            this.gameFolderLabel = new System.Windows.Forms.Label();
            this.gameFolderTextBox = new System.Windows.Forms.TextBox();
            this.gameFolderBrowseButton = new System.Windows.Forms.Button();
            this.csdkFolderPanel = new System.Windows.Forms.Panel();
            this.csdkFolderLabel = new System.Windows.Forms.Label();
            this.csdkFolderTextBox = new System.Windows.Forms.TextBox();
            this.csdkFolderBrowseButton = new System.Windows.Forms.Button();
            this.settingsPanel = new System.Windows.Forms.Panel();
            this.tableLayoutPanel2.SuspendLayout();
            this.microphonePanel.SuspendLayout();
            this.source2viewerPanel.SuspendLayout();
            this.vpkEditPanel.SuspendLayout();
            this.gameFolderPanel.SuspendLayout();
            this.csdkFolderPanel.SuspendLayout();
            this.settingsPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.AutoSize = true;
            this.tableLayoutPanel2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.patchGameInfoButton, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.microphonePanel, 0, 5);
            this.tableLayoutPanel2.Controls.Add(this.decompileButton, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.source2viewerPanel, 0, 5);
            this.tableLayoutPanel2.Controls.Add(this.settingsSaveButton, 0, 6);
            this.tableLayoutPanel2.Controls.Add(this.vpkEditPanel, 0, 4);
            this.tableLayoutPanel2.Controls.Add(this.gameFolderPanel, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.csdkFolderPanel, 0, 3);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(8, 8);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 9;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.Size = new System.Drawing.Size(261, 309);
            this.tableLayoutPanel2.TabIndex = 14;
            // 
            // patchGameInfoButton
            // 
            this.patchGameInfoButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.patchGameInfoButton.Enabled = false;
            this.patchGameInfoButton.Location = new System.Drawing.Point(0, 72);
            this.patchGameInfoButton.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.patchGameInfoButton.Name = "patchGameInfoButton";
            this.patchGameInfoButton.Size = new System.Drawing.Size(261, 23);
            this.patchGameInfoButton.TabIndex = 22;
            this.patchGameInfoButton.Text = "Patch gameinfo.gi";
            this.patchGameInfoButton.UseVisualStyleBackColor = true;
            this.patchGameInfoButton.Click += new System.EventHandler(this.patchGameInfoButton_Click);
            // 
            // microphonePanel
            // 
            this.microphonePanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.microphonePanel.AutoSize = true;
            this.microphonePanel.Controls.Add(this.microphoneSelect);
            this.microphonePanel.Controls.Add(this.microphoneLabel);
            this.microphonePanel.Location = new System.Drawing.Point(0, 191);
            this.microphonePanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.microphonePanel.Name = "microphonePanel";
            this.microphonePanel.Size = new System.Drawing.Size(261, 40);
            this.microphonePanel.TabIndex = 21;
            // 
            // microphoneSelect
            // 
            this.microphoneSelect.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.microphoneSelect.FormattingEnabled = true;
            this.microphoneSelect.Location = new System.Drawing.Point(0, 16);
            this.microphoneSelect.Name = "microphoneSelect";
            this.microphoneSelect.Size = new System.Drawing.Size(261, 21);
            this.microphoneSelect.TabIndex = 14;
            // 
            // microphoneLabel
            // 
            this.microphoneLabel.AutoSize = true;
            this.microphoneLabel.Location = new System.Drawing.Point(-3, 0);
            this.microphoneLabel.Name = "microphoneLabel";
            this.microphoneLabel.Size = new System.Drawing.Size(66, 13);
            this.microphoneLabel.TabIndex = 10;
            this.microphoneLabel.Text = "Microphone:";
            // 
            // decompileButton
            // 
            this.decompileButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.decompileButton.Location = new System.Drawing.Point(0, 45);
            this.decompileButton.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.decompileButton.Name = "decompileButton";
            this.decompileButton.Size = new System.Drawing.Size(261, 23);
            this.decompileButton.TabIndex = 20;
            this.decompileButton.Text = "Decompile sources";
            this.decompileButton.UseVisualStyleBackColor = true;
            this.decompileButton.Click += new System.EventHandler(this.decompileButton_Click);
            // 
            // source2viewerPanel
            // 
            this.source2viewerPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.source2viewerPanel.AutoSize = true;
            this.source2viewerPanel.Controls.Add(this.source2viewerLabel);
            this.source2viewerPanel.Controls.Add(this.source2viewerTextBox);
            this.source2viewerPanel.Controls.Add(this.source2viewerBrowseButton);
            this.source2viewerPanel.Location = new System.Drawing.Point(0, 235);
            this.source2viewerPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.source2viewerPanel.Name = "source2viewerPanel";
            this.source2viewerPanel.Size = new System.Drawing.Size(261, 43);
            this.source2viewerPanel.TabIndex = 19;
            // 
            // source2viewerLabel
            // 
            this.source2viewerLabel.AutoSize = true;
            this.source2viewerLabel.Location = new System.Drawing.Point(-3, 0);
            this.source2viewerLabel.Name = "source2viewerLabel";
            this.source2viewerLabel.Size = new System.Drawing.Size(101, 13);
            this.source2viewerLabel.TabIndex = 10;
            this.source2viewerLabel.Text = "Source2Viewer CLI:";
            // 
            // source2viewerTextBox
            // 
            this.source2viewerTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.source2viewerTextBox.Location = new System.Drawing.Point(1, 17);
            this.source2viewerTextBox.Name = "source2viewerTextBox";
            this.source2viewerTextBox.Size = new System.Drawing.Size(177, 20);
            this.source2viewerTextBox.TabIndex = 11;
            // 
            // source2viewerBrowseButton
            // 
            this.source2viewerBrowseButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.source2viewerBrowseButton.Location = new System.Drawing.Point(186, 17);
            this.source2viewerBrowseButton.Name = "source2viewerBrowseButton";
            this.source2viewerBrowseButton.Size = new System.Drawing.Size(75, 23);
            this.source2viewerBrowseButton.TabIndex = 12;
            this.source2viewerBrowseButton.Text = "Browse";
            this.source2viewerBrowseButton.UseVisualStyleBackColor = true;
            this.source2viewerBrowseButton.Click += new System.EventHandler(this.source2viewerBrowseButton_Click);
            // 
            // settingsSaveButton
            // 
            this.settingsSaveButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.settingsSaveButton.Location = new System.Drawing.Point(0, 282);
            this.settingsSaveButton.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.settingsSaveButton.Name = "settingsSaveButton";
            this.settingsSaveButton.Size = new System.Drawing.Size(261, 23);
            this.settingsSaveButton.TabIndex = 9;
            this.settingsSaveButton.Text = "Save";
            this.settingsSaveButton.UseVisualStyleBackColor = true;
            this.settingsSaveButton.Click += new System.EventHandler(this.settingsSaveButton_Click);
            // 
            // vpkEditPanel
            // 
            this.vpkEditPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.vpkEditPanel.AutoSize = true;
            this.vpkEditPanel.Controls.Add(this.vpkEditLabel);
            this.vpkEditPanel.Controls.Add(this.vpkEditTextBox);
            this.vpkEditPanel.Controls.Add(this.vpkEditBrowseButton);
            this.vpkEditPanel.Location = new System.Drawing.Point(0, 144);
            this.vpkEditPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.vpkEditPanel.Name = "vpkEditPanel";
            this.vpkEditPanel.Size = new System.Drawing.Size(261, 43);
            this.vpkEditPanel.TabIndex = 18;
            // 
            // vpkEditLabel
            // 
            this.vpkEditLabel.AutoSize = true;
            this.vpkEditLabel.Location = new System.Drawing.Point(-3, 0);
            this.vpkEditLabel.Name = "vpkEditLabel";
            this.vpkEditLabel.Size = new System.Drawing.Size(68, 13);
            this.vpkEditLabel.TabIndex = 10;
            this.vpkEditLabel.Text = "VPKEdit CLI:";
            // 
            // vpkEditTextBox
            // 
            this.vpkEditTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.vpkEditTextBox.Location = new System.Drawing.Point(1, 17);
            this.vpkEditTextBox.Name = "vpkEditTextBox";
            this.vpkEditTextBox.Size = new System.Drawing.Size(177, 20);
            this.vpkEditTextBox.TabIndex = 11;
            // 
            // vpkEditBrowseButton
            // 
            this.vpkEditBrowseButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.vpkEditBrowseButton.Location = new System.Drawing.Point(186, 17);
            this.vpkEditBrowseButton.Name = "vpkEditBrowseButton";
            this.vpkEditBrowseButton.Size = new System.Drawing.Size(75, 23);
            this.vpkEditBrowseButton.TabIndex = 12;
            this.vpkEditBrowseButton.Text = "Browse";
            this.vpkEditBrowseButton.UseVisualStyleBackColor = true;
            this.vpkEditBrowseButton.Click += new System.EventHandler(this.vpkEditBrowseButton_Click);
            // 
            // gameFolderPanel
            // 
            this.gameFolderPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gameFolderPanel.AutoSize = true;
            this.gameFolderPanel.Controls.Add(this.gameFolderLabel);
            this.gameFolderPanel.Controls.Add(this.gameFolderTextBox);
            this.gameFolderPanel.Controls.Add(this.gameFolderBrowseButton);
            this.gameFolderPanel.Location = new System.Drawing.Point(0, 0);
            this.gameFolderPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.gameFolderPanel.Name = "gameFolderPanel";
            this.gameFolderPanel.Size = new System.Drawing.Size(261, 43);
            this.gameFolderPanel.TabIndex = 14;
            // 
            // gameFolderLabel
            // 
            this.gameFolderLabel.AutoSize = true;
            this.gameFolderLabel.Location = new System.Drawing.Point(-3, 0);
            this.gameFolderLabel.Name = "gameFolderLabel";
            this.gameFolderLabel.Size = new System.Drawing.Size(67, 13);
            this.gameFolderLabel.TabIndex = 0;
            this.gameFolderLabel.Text = "Game folder:";
            // 
            // gameFolderTextBox
            // 
            this.gameFolderTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gameFolderTextBox.Location = new System.Drawing.Point(1, 17);
            this.gameFolderTextBox.Name = "gameFolderTextBox";
            this.gameFolderTextBox.Size = new System.Drawing.Size(177, 20);
            this.gameFolderTextBox.TabIndex = 1;
            // 
            // gameFolderBrowseButton
            // 
            this.gameFolderBrowseButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.gameFolderBrowseButton.Location = new System.Drawing.Point(184, 17);
            this.gameFolderBrowseButton.Name = "gameFolderBrowseButton";
            this.gameFolderBrowseButton.Size = new System.Drawing.Size(75, 23);
            this.gameFolderBrowseButton.TabIndex = 2;
            this.gameFolderBrowseButton.Text = "Browse";
            this.gameFolderBrowseButton.UseVisualStyleBackColor = true;
            this.gameFolderBrowseButton.Click += new System.EventHandler(this.gameFolderBrowseButton_Click);
            // 
            // csdkFolderPanel
            // 
            this.csdkFolderPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.csdkFolderPanel.AutoSize = true;
            this.csdkFolderPanel.Controls.Add(this.csdkFolderLabel);
            this.csdkFolderPanel.Controls.Add(this.csdkFolderTextBox);
            this.csdkFolderPanel.Controls.Add(this.csdkFolderBrowseButton);
            this.csdkFolderPanel.Location = new System.Drawing.Point(0, 99);
            this.csdkFolderPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.csdkFolderPanel.Name = "csdkFolderPanel";
            this.csdkFolderPanel.Size = new System.Drawing.Size(261, 43);
            this.csdkFolderPanel.TabIndex = 16;
            // 
            // csdkFolderLabel
            // 
            this.csdkFolderLabel.AutoSize = true;
            this.csdkFolderLabel.Location = new System.Drawing.Point(-3, 0);
            this.csdkFolderLabel.Name = "csdkFolderLabel";
            this.csdkFolderLabel.Size = new System.Drawing.Size(65, 13);
            this.csdkFolderLabel.TabIndex = 6;
            this.csdkFolderLabel.Text = "CSDK folder";
            // 
            // csdkFolderTextBox
            // 
            this.csdkFolderTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.csdkFolderTextBox.Location = new System.Drawing.Point(1, 17);
            this.csdkFolderTextBox.Name = "csdkFolderTextBox";
            this.csdkFolderTextBox.Size = new System.Drawing.Size(177, 20);
            this.csdkFolderTextBox.TabIndex = 7;
            // 
            // csdkFolderBrowseButton
            // 
            this.csdkFolderBrowseButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.csdkFolderBrowseButton.Location = new System.Drawing.Point(186, 17);
            this.csdkFolderBrowseButton.Name = "csdkFolderBrowseButton";
            this.csdkFolderBrowseButton.Size = new System.Drawing.Size(75, 23);
            this.csdkFolderBrowseButton.TabIndex = 8;
            this.csdkFolderBrowseButton.Text = "Browse";
            this.csdkFolderBrowseButton.UseVisualStyleBackColor = true;
            this.csdkFolderBrowseButton.Click += new System.EventHandler(this.csdkFolderBrowseButton_Click);
            // 
            // settingsPanel
            // 
            this.settingsPanel.Controls.Add(this.tableLayoutPanel2);
            this.settingsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.settingsPanel.Location = new System.Drawing.Point(0, 0);
            this.settingsPanel.Name = "settingsPanel";
            this.settingsPanel.Padding = new System.Windows.Forms.Padding(8);
            this.settingsPanel.Size = new System.Drawing.Size(277, 396);
            this.settingsPanel.TabIndex = 15;
            // 
            // SettingsTab
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.settingsPanel);
            this.Name = "SettingsTab";
            this.Size = new System.Drawing.Size(277, 396);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.microphonePanel.ResumeLayout(false);
            this.microphonePanel.PerformLayout();
            this.source2viewerPanel.ResumeLayout(false);
            this.source2viewerPanel.PerformLayout();
            this.vpkEditPanel.ResumeLayout(false);
            this.vpkEditPanel.PerformLayout();
            this.gameFolderPanel.ResumeLayout(false);
            this.gameFolderPanel.PerformLayout();
            this.csdkFolderPanel.ResumeLayout(false);
            this.csdkFolderPanel.PerformLayout();
            this.settingsPanel.ResumeLayout(false);
            this.settingsPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Panel microphonePanel;
        private System.Windows.Forms.ComboBox microphoneSelect;
        private System.Windows.Forms.Label microphoneLabel;
        private System.Windows.Forms.Button decompileButton;
        private System.Windows.Forms.Panel source2viewerPanel;
        private System.Windows.Forms.Label source2viewerLabel;
        private System.Windows.Forms.TextBox source2viewerTextBox;
        private System.Windows.Forms.Button source2viewerBrowseButton;
        private System.Windows.Forms.Button settingsSaveButton;
        private System.Windows.Forms.Panel vpkEditPanel;
        private System.Windows.Forms.Label vpkEditLabel;
        private System.Windows.Forms.TextBox vpkEditTextBox;
        private System.Windows.Forms.Button vpkEditBrowseButton;
        private System.Windows.Forms.Panel gameFolderPanel;
        private System.Windows.Forms.Label gameFolderLabel;
        private System.Windows.Forms.TextBox gameFolderTextBox;
        private System.Windows.Forms.Button gameFolderBrowseButton;
        private System.Windows.Forms.Panel csdkFolderPanel;
        private System.Windows.Forms.Label csdkFolderLabel;
        private System.Windows.Forms.TextBox csdkFolderTextBox;
        private System.Windows.Forms.Button csdkFolderBrowseButton;
        private System.Windows.Forms.Button patchGameInfoButton;
        private System.Windows.Forms.Panel settingsPanel;
    }
}
