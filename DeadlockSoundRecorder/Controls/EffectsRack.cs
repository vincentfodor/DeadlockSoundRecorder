using DeadlockSoundRecorder.Helpers;
using DeadlockSoundRecorder.Models;
using DeadlockSoundRecorder.Services;
using DeadlockSoundRecorder.Services.AudioEffects;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeadlockSoundRecorder.Controls
{
    public partial class EffectsRack : UserControl
    {
        public AudioEffect CurrentEffect = null;

        public AudioEffectService AudioEffectService = AudioEffectService.Instance;

        public AudioEffectPresetService AudioEffectPresetService;

        private bool _voiceEnabled = true;

        [Category("Appearance")]
        public new bool Enabled { 
            get => effectComboBox.Enabled;
            set
            {
                effectComboBox.Enabled = value;
                presetComboBox.Enabled = value;
            }
        }

        [Category("Appearance")]
        [DefaultValue(true)]
        public bool VoiceEnabled { 
            get => _voiceEnabled;
            set
            {
                _voiceEnabled = value;

                UpdatePresetComboBoxVisibility();
            }
        }

        public PresetComboBox PresetComboBox { get => presetComboBox; }

        public EffectsRack()
        {
            InitializeComponent();

            InitializeEffectDragAndDrop();

            UpdatePresetComboBoxVisibility();

            effectComboBox.EffectChanged += EffectComboBox_EffectChanged;
            presetComboBox.PresetChanged += PresetComboBox_PresetChanged;

            presetComboBox.LoadPresets();
        }

        private void UpdatePresetComboBoxVisibility()
        {
            if (!_voiceEnabled)
            {
                presetComboBox.Visible = false;
                presetComboBoxLabel.Visible = false;

                effectComboBox.Width = Width;
            }
            else
            {
                presetComboBox.Visible = true;
                presetComboBoxLabel.Visible = true;
            }
        }

        private void InitializeEffectDragAndDrop()
        {
            effectsPanel.AllowDrop = true;

            effectsPanel.DragEnter += Effects_DragEnter;
            effectsPanel.DragOver += Effects_DragOver;
            effectsPanel.DragDrop += Effects_DragDrop;
        }

        private void RegisterEffectButtonDragDrop(AudioEffectButton button)
        {
            button.AllowDrop = true;

            button.DragEnter += Effects_DragEnter;
            button.DragOver += Effects_DragOver;
            button.DragDrop += Effects_DragDrop;
        }

        private void Effects_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = e.Data.GetDataPresent(typeof(AudioEffectButton))
                ? DragDropEffects.Move
                : DragDropEffects.None;
        }

        private void Effects_DragOver(object sender, DragEventArgs e)
        {
            e.Effect = e.Data.GetDataPresent(typeof(AudioEffectButton))
                ? DragDropEffects.Move
                : DragDropEffects.None;
        }

        private void Effects_DragDrop(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(typeof(AudioEffectButton)))
                return;

            AudioEffectButton draggedButton =
                e.Data.GetData(typeof(AudioEffectButton)) as AudioEffectButton;

            if (draggedButton == null ||
                !effectsPanel.Controls.Contains(draggedButton))
                return;

            // Convert mouse position to effectsPanel coordinates.
            Point dropPoint = effectsPanel.PointToClient(
                new Point(e.X, e.Y)
            );

            // Get all buttons except the dragged one.
            var buttons = effectsPanel.Controls
                .Cast<Control>()
                .OfType<AudioEffectButton>()
                .Where(button => button != draggedButton)
                .ToList();

            // Find the insertion index.
            int insertIndex = buttons.Count;

            for (int i = 0; i < buttons.Count; i++)
            {
                Rectangle bounds = effectsPanel.RectangleToClient(
                    buttons[i].Parent.RectangleToScreen(buttons[i].Bounds)
                );

                int center = bounds.Left + bounds.Width / 2;

                if (dropPoint.X < center)
                {
                    insertIndex = i;
                    break;
                }
            }

            // Reorder the controls.
            effectsPanel.Controls.SetChildIndex(
                draggedButton,
                insertIndex
            );

            // Update and persist the effect order.
            var orderedEffects = effectsPanel.Controls
                .Cast<Control>()
                .OfType<AudioEffectButton>()
                .Select(button => button.EffectConfig)
                .ToList();

            AudioEffectService.UpdateEffectOrder(orderedEffects);

            effectsPanel.PerformLayout();
        }

        public void ClearEffects()
        {
            effectsPanel.Controls.Clear();
        }

        public void ClearControls()
        {
            effectControlsPanel.Controls.Clear();
        }

        public void LoadEffects()
        {
            ClearEffects();

            List<AudioEffectConfig> effects = new List<AudioEffectConfig>();

            if (AudioEffectPresetService != null)
            {
                AudioEffectPreset preset = AudioEffectPresetService.GetPresetByName(AudioEffectPresetService.CurrentPresetName);

                if (preset == null)
                {
                    return;
                }

                effects = preset.EffectConfigs;
            } else
            {
                AudioEffectsFileConfig fileConfig = AudioEffectService.GetCurrentFileConfig();

                if (fileConfig == null)
                {
                    return;
                }

                effects = fileConfig.Effects;
            }

            effects.Sort(SortHelper.SortAudioEffects);

            foreach (AudioEffectConfig effect in effects)
            {
                AudioEffectButton effectButton = new AudioEffectButton(effect)
                {
                    Text = effect.Name,
                    Margin = new Padding(0, 0, 4, 0),
                    Variant = CurrentEffect?.Name == effect.Name ? ButtonVariant.Primary : ButtonVariant.Secondary
                };

                effectButton.OnClick += (s, e) => OnEffectButtonClick(s, e, effect);
                effectButton.OnDelete += (s, e) => OnEffectButtonDelete(s, e, effect);

                RegisterEffectButtonDragDrop(effectButton);

                effectsPanel.Controls.Add(effectButton);
            }
        }

        private void OnEffectButtonClick(object sender, EventArgs e, AudioEffectConfig effectConfig)
        {
            SelectEffect(effectConfig.Name, effectConfig);
        }

        private void OnEffectButtonDelete(object sender, EventArgs e, AudioEffectConfig effectConfig)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to remove this audio effect? This action cannot be undone.",
                "Confirm deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
            {
                return;
            }

            if (CurrentEffect?.Name == effectConfig.Name)
            {
                ClearControls();

                CurrentEffect = null;
            }

            if (AudioEffectPresetService != null)
            {
                AudioEffectPresetService.RemoveEffect(effectConfig);
            } else
            {
                AudioEffectService.RemoveEffect(effectConfig);
            }

            LoadEffects();
        }

        private void SelectEffect(string Name, AudioEffectConfig effectConfig = null)
        {
            Type effectType = AudioEffectService.GetEffectTypeByName(Name);

            AppendEffectControls(effectType, effectConfig);

            foreach (AudioEffectButton button in effectsPanel.Controls)
            {
                if (button.EffectConfig.Name == Name)
                {
                    button.Variant = ButtonVariant.Primary;
                }
                else
                {
                    button.Variant = ButtonVariant.Secondary;
                }
            }
        }

        private void PresetComboBox_PresetChanged(object sender, EventArgs e)
        {
            AudioEffectPreset preset = ((PresetChangedEventArgs)e).preset;

            AudioEffectService.ApplyPreset(preset);
        }

        private void EffectComboBox_EffectChanged(object sender, EventArgs e)
        {
            effectComboBox.SelectedIndex = -1;

            this.ActiveControl = null;

            Type effectType = ((EffectChangedEventArgs)e).effectType;

            if (effectType == null)
            {
                return;
            }

            AudioEffect effect = (AudioEffect)Activator.CreateInstance(effectType);

            if (AudioEffectPresetService != null)
            {
                AudioEffectPresetService.AppendEffect(effect);
            } else
            {
                AudioEffectService.AppendEffect(effect);
            }

            LoadEffects();

            SelectEffect(effect.Name);
        }

        private void AppendEffectControls(Type effectType, AudioEffectConfig effectConfig = null)
        {
            ClearControls();

            if (effectType == null)
            {

                CurrentEffect = null;

                return;
            }

            var effect = (AudioEffect)
                Activator.CreateInstance(effectType);

            CurrentEffect = effect;

            if (effect.Controls.Count > 0)
            {
                foreach (var control in effect.Controls)
                {
                    AudioEffectControlConfig controlConfig = null;

                    if (effectConfig != null)
                    {
                        controlConfig = effectConfig.ControlConfigs
                            .FirstOrDefault(v => v.Name == control.Name);
                    }

                    AppendEffectControl(control, controlConfig);
                }
            }
        }


        private void AppendEffectControl(
            AudioEffectControl control,
            AudioEffectControlConfig controlConfig = null)
        {
            if (control == null)
            {
                throw new Exception("Control can't be null");
            }

            Control controlInput = null;

            switch (control.DataType)
            {
                case "float":
                    controlInput = new CustomSlider
                    {
                        Step = control.Step,
                        Minimum = Convert.ToSingle(control.MinValue),
                        Maximum = Convert.ToSingle(control.MaxValue),
                        Value = controlConfig != null
                            ? (float)Convert.ToDouble(controlConfig.Value)
                            : Convert.ToSingle(
                                control.DefaultValue ?? control.MinValue),
                        Dock = DockStyle.Fill,
                        Margin = new Padding(0, 0, 4, 0),
                        ValueSuffix = control.ValueSuffix,
                        TrackEndSubtract = 23
                    };

                    ((CustomSlider)controlInput).ValueChanged +=
                        (v, e) => OnEffectControlValueChanged(v, e, control);

                    break;

                case "audio":
                    var audioPanel = new Panel
                    {
                        Dock = DockStyle.Fill,
                        Height = 32,
                        Margin = new Padding(0, 0, 4, 0)
                    };

                    string selectedFile = controlConfig?.Value?.ToString()
                        ?? control.DefaultValue?.ToString()
                        ?? string.Empty;

                    var fileTextBox = new CustomTextbox
                    {
                        Text = selectedFile,
                        Enabled = false,
                        Dock = DockStyle.Fill,
                        BackColor = AppColors.Background,
                        ForeColor = AppColors.TextPrimary,
                        BorderStyle = BorderStyle.FixedSingle
                    };

                    var browseButton = new CustomButton
                    {
                        Text = "Browse",
                        Dock = DockStyle.Right,
                        Width = 75,
                    };

                    browseButton.FlatAppearance.BorderSize = 0;

                    browseButton.Click += (sender, e) =>
                    {
                        using (var dialog = new OpenFileDialog())
                        {
                            dialog.Title = "Select Carrier Audio";
                            dialog.Filter =
                                "Audio Files (*.wav;*.mp3)|*.wav;*.mp3|" +
                                "WAV Files (*.wav)|*.wav|" +
                                "MP3 Files (*.mp3)|*.mp3|" +
                                "All Files (*.*)|*.*";

                            dialog.CheckFileExists = true;
                            dialog.Multiselect = false;

                            if (File.Exists(fileTextBox.Text))
                            {
                                dialog.InitialDirectory =
                                    Path.GetDirectoryName(fileTextBox.Text);

                                dialog.FileName =
                                    Path.GetFileName(fileTextBox.Text);
                            }

                            if (dialog.ShowDialog() == DialogResult.OK)
                            {
                                fileTextBox.Text = dialog.FileName;

                                OnEffectControlValueChanged(
                                    dialog.FileName,
                                    EventArgs.Empty,
                                    control);
                            }
                        }
                    };

                    audioPanel.Controls.Add(fileTextBox);
                    audioPanel.Controls.Add(browseButton);

                    controlInput = audioPanel;

                    break;

                default:
                    throw new Exception(
                        $"Unsupported control data type: {control.DataType}");
            }

            var controlLabel = new Label
            {
                Text = control.Label,
                AutoSize = true,
                ForeColor = AppColors.TextPrimary
            };

            var controlPanel = new TableLayoutPanel
            {
                ColumnCount = 1,
                RowCount = 2,
                Dock = DockStyle.Top,
                Margin = new Padding(4),
            };

            controlPanel.RowStyles.Add(
                new RowStyle(SizeType.AutoSize)
            );

            controlPanel.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F)
            );

            controlInput.Dock = DockStyle.Top;

            controlPanel.Controls.Add(controlLabel, 0, 0);
            controlPanel.Controls.Add(controlInput, 0, 1);

            effectControlsPanel.Controls.Add(controlPanel);
        }


        private void OnEffectControlValueChanged(
            object sender,
            EventArgs e,
            AudioEffectControl control)
        {
            object value = null;

            if (sender is CustomSlider slider)
            {
                value = slider.Value;
            }
            else if (sender is string filePath)
            {
                value = filePath;
            }

            if (value == null)
                return;

            if (AudioEffectPresetService != null)
            {
                AudioEffectPresetService.UpdateEffectControlValue(
                    CurrentEffect, control, value);
            }
            else
            {
                AudioEffectService.UpdateEffectControlValue(
                    CurrentEffect, control, value);
            }
        }
    }
}
