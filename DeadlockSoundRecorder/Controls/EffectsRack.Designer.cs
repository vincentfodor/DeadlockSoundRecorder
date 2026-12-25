namespace DeadlockSoundRecorder.Controls
{
    partial class EffectsRack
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
            this.effectsPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.effectControlsPanel = new System.Windows.Forms.TableLayoutPanel();
            this.effectsLabel = new System.Windows.Forms.Label();
            this.presetComboBox = new DeadlockSoundRecorder.Controls.PresetComboBox();
            this.effectComboBox = new DeadlockSoundRecorder.Controls.EffectComboBox();
            this.SuspendLayout();
            // 
            // presetComboBoxLabel
            // 
            this.presetComboBoxLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.presetComboBoxLabel.AutoSize = true;
            this.presetComboBoxLabel.Location = new System.Drawing.Point(565, 0);
            this.presetComboBoxLabel.Name = "presetComboBoxLabel";
            this.presetComboBoxLabel.Size = new System.Drawing.Size(34, 13);
            this.presetComboBoxLabel.TabIndex = 56;
            this.presetComboBoxLabel.Text = "Voice";
            // 
            // effectsPanel
            // 
            this.effectsPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.effectsPanel.Location = new System.Drawing.Point(0, 53);
            this.effectsPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.effectsPanel.Name = "effectsPanel";
            this.effectsPanel.Size = new System.Drawing.Size(704, 38);
            this.effectsPanel.TabIndex = 54;
            // 
            // effectControlsPanel
            // 
            this.effectControlsPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.effectControlsPanel.ColumnCount = 3;
            this.effectControlsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.effectControlsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.effectControlsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.effectControlsPanel.Location = new System.Drawing.Point(0, 97);
            this.effectControlsPanel.Margin = new System.Windows.Forms.Padding(0);
            this.effectControlsPanel.Name = "effectControlsPanel";
            this.effectControlsPanel.RowCount = 1;
            this.effectControlsPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.effectControlsPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.effectControlsPanel.Size = new System.Drawing.Size(704, 100);
            this.effectControlsPanel.TabIndex = 53;
            // 
            // effectsLabel
            // 
            this.effectsLabel.AutoSize = true;
            this.effectsLabel.Location = new System.Drawing.Point(-3, 0);
            this.effectsLabel.Name = "effectsLabel";
            this.effectsLabel.Size = new System.Drawing.Size(43, 13);
            this.effectsLabel.TabIndex = 51;
            this.effectsLabel.Text = "Effects:";
            // 
            // presetComboBox
            // 
            this.presetComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.presetComboBox.DataSource = null;
            this.presetComboBox.DisplayMember = "";
            this.presetComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.presetComboBox.HasEmptyOption = true;
            this.presetComboBox.Location = new System.Drawing.Point(568, 17);
            this.presetComboBox.Margin = new System.Windows.Forms.Padding(6, 0, 0, 6);
            this.presetComboBox.Name = "presetComboBox";
            this.presetComboBox.PlaceholderText = "";
            this.presetComboBox.SelectedIndex = -1;
            this.presetComboBox.SelectedItem = null;
            this.presetComboBox.SelectedValue = null;
            this.presetComboBox.Size = new System.Drawing.Size(136, 30);
            this.presetComboBox.TabIndex = 55;
            this.presetComboBox.ValueMember = "";
            // 
            // effectComboBox
            // 
            this.effectComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.effectComboBox.DataSource = null;
            this.effectComboBox.DisplayMember = "";
            this.effectComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.effectComboBox.Enabled = false;
            this.effectComboBox.Location = new System.Drawing.Point(0, 17);
            this.effectComboBox.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.effectComboBox.Name = "effectComboBox";
            this.effectComboBox.PlaceholderText = "";
            this.effectComboBox.SelectedIndex = -1;
            this.effectComboBox.SelectedItem = null;
            this.effectComboBox.SelectedValue = null;
            this.effectComboBox.Size = new System.Drawing.Size(562, 30);
            this.effectComboBox.TabIndex = 52;
            this.effectComboBox.ValueMember = "";
            // 
            // EffectsRack
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.presetComboBoxLabel);
            this.Controls.Add(this.presetComboBox);
            this.Controls.Add(this.effectsPanel);
            this.Controls.Add(this.effectControlsPanel);
            this.Controls.Add(this.effectComboBox);
            this.Controls.Add(this.effectsLabel);
            this.Name = "EffectsRack";
            this.Size = new System.Drawing.Size(704, 200);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label presetComboBoxLabel;
        private PresetComboBox presetComboBox;
        private System.Windows.Forms.FlowLayoutPanel effectsPanel;
        private System.Windows.Forms.TableLayoutPanel effectControlsPanel;
        private EffectComboBox effectComboBox;
        private System.Windows.Forms.Label effectsLabel;
    }
}
