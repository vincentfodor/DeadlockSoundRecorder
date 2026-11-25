using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;

namespace DeadlockSoundRecorder
{
    partial class MainForm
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
            if (disposing)
            {
                components?.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.tabControl = new System.Windows.Forms.TabControl();
            this.editorTabPage = new System.Windows.Forms.TabPage();
            this.settingsTabPage = new System.Windows.Forms.TabPage();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.csdkFolderPanel = new System.Windows.Forms.Panel();
            this.csdkFolderBrowseButton = new System.Windows.Forms.Button();
            this.csdkFolderTextBox = new System.Windows.Forms.TextBox();
            this.csdkFolderLabel = new System.Windows.Forms.Label();
            this.gameFolderPanel = new System.Windows.Forms.Panel();
            this.gameFolderBrowseButton = new System.Windows.Forms.Button();
            this.gameFolderTextBox = new System.Windows.Forms.TextBox();
            this.gameFolderLabel = new System.Windows.Forms.Label();
            this.vsteditPanel = new System.Windows.Forms.Panel();
            this.vpkEditBrowseButton = new System.Windows.Forms.Button();
            this.vpkEditTextBox = new System.Windows.Forms.TextBox();
            this.vpkEditLabel = new System.Windows.Forms.Label();
            this.settingsSaveButton = new System.Windows.Forms.Button();
            this.reloadSoundpacksButton = new System.Windows.Forms.Button();
            this.source2viewerPanel = new System.Windows.Forms.Panel();
            this.source2viewerBrowseButton = new System.Windows.Forms.Button();
            this.source2viewerTextBox = new System.Windows.Forms.TextBox();
            this.source2viewerLabel = new System.Windows.Forms.Label();
            this.decompileButton = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.microphoneLabel = new System.Windows.Forms.Label();
            this.microphoneSelect = new System.Windows.Forms.ComboBox();
            this.tabControl.SuspendLayout();
            this.mainPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl.Controls.Add(this.editorTabPage);
            this.tabControl.Controls.Add(this.settingsTabPage);
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Margin = new System.Windows.Forms.Padding(0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(308, 666);
            this.tabControl.TabIndex = 5;
            // 
            // editorTabPage
            // 
            this.editorTabPage.Location = new System.Drawing.Point(4, 22);
            this.editorTabPage.Name = "editorTabPage";
            this.editorTabPage.Size = new System.Drawing.Size(300, 640);
            this.editorTabPage.TabIndex = 0;
            this.editorTabPage.Text = "Editor";
            this.editorTabPage.UseVisualStyleBackColor = true;
            // 
            // settingsTabPage
            // 
            this.settingsTabPage.Location = new System.Drawing.Point(4, 22);
            this.settingsTabPage.Name = "settingsTabPage";
            this.settingsTabPage.Size = new System.Drawing.Size(300, 640);
            this.settingsTabPage.TabIndex = 1;
            this.settingsTabPage.Text = "Settings";
            this.settingsTabPage.UseVisualStyleBackColor = true;
            // 
            // mainPanel
            // 
            this.mainPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.mainPanel.Controls.Add(this.tabControl);
            this.mainPanel.Location = new System.Drawing.Point(9, 7);
            this.mainPanel.Margin = new System.Windows.Forms.Padding(0);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(308, 666);
            this.mainPanel.TabIndex = 14;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.AutoSize = true;
            this.tableLayoutPanel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.tableLayoutPanel1.RowCount = 9;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.Size = new System.Drawing.Size(294, 4);
            this.tableLayoutPanel1.TabIndex = 13;
            // 
            // csdkFolderPanel
            // 
            this.csdkFolderPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.csdkFolderPanel.AutoSize = true;
            this.csdkFolderPanel.Location = new System.Drawing.Point(0, 76);
            this.csdkFolderPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.csdkFolderPanel.Name = "csdkFolderPanel";
            this.csdkFolderPanel.Size = new System.Drawing.Size(294, 43);
            this.csdkFolderPanel.TabIndex = 16;
            // 
            // csdkFolderBrowseButton
            // 
            this.csdkFolderBrowseButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.csdkFolderBrowseButton.Location = new System.Drawing.Point(219, 17);
            this.csdkFolderBrowseButton.Name = "csdkFolderBrowseButton";
            this.csdkFolderBrowseButton.Size = new System.Drawing.Size(75, 23);
            this.csdkFolderBrowseButton.TabIndex = 8;
            this.csdkFolderBrowseButton.Text = "Browse";
            this.csdkFolderBrowseButton.UseVisualStyleBackColor = true;
            // 
            // csdkFolderTextBox
            // 
            this.csdkFolderTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.csdkFolderTextBox.Location = new System.Drawing.Point(1, 17);
            this.csdkFolderTextBox.Name = "csdkFolderTextBox";
            this.csdkFolderTextBox.Size = new System.Drawing.Size(210, 20);
            this.csdkFolderTextBox.TabIndex = 7;
            // 
            // csdkFolderLabel
            // 
            this.csdkFolderLabel.AutoSize = true;
            this.csdkFolderLabel.Location = new System.Drawing.Point(-3, 0);
            this.csdkFolderLabel.Name = "csdkFolderLabel";
            this.csdkFolderLabel.Size = new System.Drawing.Size(65, 13);
            this.csdkFolderLabel.TabIndex = 6;
            // 
            // gameFolderPanel
            // 
            this.gameFolderPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gameFolderPanel.AutoSize = true;
            this.gameFolderPanel.Location = new System.Drawing.Point(0, 4);
            this.gameFolderPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.gameFolderPanel.Name = "gameFolderPanel";
            this.gameFolderPanel.Size = new System.Drawing.Size(294, 43);
            this.gameFolderPanel.TabIndex = 14;
            // 
            // gameFolderBrowseButton
            // 
            this.gameFolderBrowseButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.gameFolderBrowseButton.Location = new System.Drawing.Point(217, 17);
            this.gameFolderBrowseButton.Name = "gameFolderBrowseButton";
            this.gameFolderBrowseButton.Size = new System.Drawing.Size(75, 23);
            this.gameFolderBrowseButton.TabIndex = 2;
            this.gameFolderBrowseButton.Text = "Browse";
            this.gameFolderBrowseButton.UseVisualStyleBackColor = true;
            // 
            // gameFolderTextBox
            // 
            this.gameFolderTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gameFolderTextBox.Location = new System.Drawing.Point(1, 17);
            this.gameFolderTextBox.Name = "gameFolderTextBox";
            this.gameFolderTextBox.Size = new System.Drawing.Size(210, 20);
            this.gameFolderTextBox.TabIndex = 1;
            // 
            // gameFolderLabel
            // 
            this.gameFolderLabel.AutoSize = true;
            this.gameFolderLabel.Location = new System.Drawing.Point(-3, 0);
            this.gameFolderLabel.Name = "gameFolderLabel";
            this.gameFolderLabel.Size = new System.Drawing.Size(67, 13);
            this.gameFolderLabel.TabIndex = 0;
            // 
            // vsteditPanel
            // 
            this.vsteditPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.vsteditPanel.AutoSize = true;
            this.vsteditPanel.Location = new System.Drawing.Point(0, 148);
            this.vsteditPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.vsteditPanel.Name = "vsteditPanel";
            this.vsteditPanel.Size = new System.Drawing.Size(294, 43);
            this.vsteditPanel.TabIndex = 18;
            // 
            // vpkEditBrowseButton
            // 
            this.vpkEditBrowseButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.vpkEditBrowseButton.Location = new System.Drawing.Point(219, 17);
            this.vpkEditBrowseButton.Name = "vpkEditBrowseButton";
            this.vpkEditBrowseButton.Size = new System.Drawing.Size(75, 23);
            this.vpkEditBrowseButton.TabIndex = 12;
            this.vpkEditBrowseButton.Text = "Browse";
            this.vpkEditBrowseButton.UseVisualStyleBackColor = true;
            // 
            // vpkEditTextBox
            // 
            this.vpkEditTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.vpkEditTextBox.Location = new System.Drawing.Point(1, 17);
            this.vpkEditTextBox.Name = "vpkEditTextBox";
            this.vpkEditTextBox.Size = new System.Drawing.Size(210, 20);
            this.vpkEditTextBox.TabIndex = 11;
            // 
            // vpkEditLabel
            // 
            this.vpkEditLabel.AutoSize = true;
            this.vpkEditLabel.Location = new System.Drawing.Point(-3, 0);
            this.vpkEditLabel.Name = "vpkEditLabel";
            this.vpkEditLabel.Size = new System.Drawing.Size(68, 13);
            this.vpkEditLabel.TabIndex = 10;
            // 
            // settingsSaveButton
            // 
            this.settingsSaveButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.settingsSaveButton.Location = new System.Drawing.Point(0, 286);
            this.settingsSaveButton.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.settingsSaveButton.Name = "settingsSaveButton";
            this.settingsSaveButton.Size = new System.Drawing.Size(294, 23);
            this.settingsSaveButton.TabIndex = 9;
            this.settingsSaveButton.Text = "Save";
            this.settingsSaveButton.UseVisualStyleBackColor = true;
            // 
            // reloadSoundpacksButton
            // 
            this.reloadSoundpacksButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.reloadSoundpacksButton.Location = new System.Drawing.Point(0, 121);
            this.reloadSoundpacksButton.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.reloadSoundpacksButton.Name = "reloadSoundpacksButton";
            this.reloadSoundpacksButton.Size = new System.Drawing.Size(294, 23);
            this.reloadSoundpacksButton.TabIndex = 14;
            this.reloadSoundpacksButton.Text = "Reload soundpacks";
            this.reloadSoundpacksButton.UseVisualStyleBackColor = true;
            // 
            // source2viewerPanel
            // 
            this.source2viewerPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.source2viewerPanel.AutoSize = true;
            this.source2viewerPanel.Location = new System.Drawing.Point(0, 195);
            this.source2viewerPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.source2viewerPanel.Name = "source2viewerPanel";
            this.source2viewerPanel.Size = new System.Drawing.Size(294, 43);
            this.source2viewerPanel.TabIndex = 19;
            // 
            // source2viewerBrowseButton
            // 
            this.source2viewerBrowseButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.source2viewerBrowseButton.Location = new System.Drawing.Point(219, 17);
            this.source2viewerBrowseButton.Name = "source2viewerBrowseButton";
            this.source2viewerBrowseButton.Size = new System.Drawing.Size(75, 23);
            this.source2viewerBrowseButton.TabIndex = 12;
            this.source2viewerBrowseButton.Text = "Browse";
            this.source2viewerBrowseButton.UseVisualStyleBackColor = true;
            // 
            // source2viewerTextBox
            // 
            this.source2viewerTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.source2viewerTextBox.Location = new System.Drawing.Point(1, 17);
            this.source2viewerTextBox.Name = "source2viewerTextBox";
            this.source2viewerTextBox.Size = new System.Drawing.Size(210, 20);
            this.source2viewerTextBox.TabIndex = 11;
            // 
            // source2viewerLabel
            // 
            this.source2viewerLabel.AutoSize = true;
            this.source2viewerLabel.Location = new System.Drawing.Point(-3, 0);
            this.source2viewerLabel.Name = "source2viewerLabel";
            this.source2viewerLabel.Size = new System.Drawing.Size(101, 13);
            this.source2viewerLabel.TabIndex = 10;
            // 
            // decompileButton
            // 
            this.decompileButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.decompileButton.Location = new System.Drawing.Point(0, 49);
            this.decompileButton.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.decompileButton.Name = "decompileButton";
            this.decompileButton.Size = new System.Drawing.Size(294, 23);
            this.decompileButton.TabIndex = 20;
            this.decompileButton.Text = "Decompile sources";
            this.decompileButton.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.AutoSize = true;
            this.panel1.Location = new System.Drawing.Point(0, 242);
            this.panel1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(294, 40);
            this.panel1.TabIndex = 21;
            // 
            // microphoneLabel
            // 
            this.microphoneLabel.AutoSize = true;
            this.microphoneLabel.Location = new System.Drawing.Point(-3, 0);
            this.microphoneLabel.Name = "microphoneLabel";
            this.microphoneLabel.Size = new System.Drawing.Size(66, 13);
            this.microphoneLabel.TabIndex = 10;
            // 
            // microphoneSelect
            // 
            this.microphoneSelect.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.microphoneSelect.FormattingEnabled = true;
            this.microphoneSelect.Location = new System.Drawing.Point(0, 16);
            this.microphoneSelect.Name = "microphoneSelect";
            this.microphoneSelect.Size = new System.Drawing.Size(294, 21);
            this.microphoneSelect.TabIndex = 14;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(326, 685);
            this.Controls.Add(this.mainPanel);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.Text = "Deadlock Sound Recorder";
            this.tabControl.ResumeLayout(false);
            this.mainPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.Panel mainPanel;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel csdkFolderPanel;
        private Button csdkFolderBrowseButton;
        private TextBox csdkFolderTextBox;
        private Label csdkFolderLabel;
        private Panel gameFolderPanel;
        private Button gameFolderBrowseButton;
        private TextBox gameFolderTextBox;
        private Label gameFolderLabel;
        private Panel vsteditPanel;
        private Button vpkEditBrowseButton;
        private TextBox vpkEditTextBox;
        private Label vpkEditLabel;
        private Button settingsSaveButton;
        private Button reloadSoundpacksButton;
        private Panel source2viewerPanel;
        private Button source2viewerBrowseButton;
        private TextBox source2viewerTextBox;
        private Label source2viewerLabel;
        private Button decompileButton;
        private Panel panel1;
        private Label microphoneLabel;
        private ComboBox microphoneSelect;
        private TabPage editorTabPage;
        private TabPage settingsTabPage;
    }
}

