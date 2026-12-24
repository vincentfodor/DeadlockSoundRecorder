using DeadlockSoundRecorder.Controls;
using DeadlockSoundRecorder.Models;
using DeadlockSoundRecorder.Services;
using NAudio.Gui;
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

namespace DeadlockSoundRecorder.Tabs
{
    public partial class VoicesTab : UserControl
    {
        private AudioEffectPreset _currentPreset;

        private readonly string tempFilePath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "DeadlockSoundRecorder",
                "voice_temp.wav"
            );

        private readonly AudioRecordingService audioRecordingService = new AudioRecordingService();

        private readonly AudioEffectService audioEffectService = new AudioEffectService();

        private readonly AudioEffectPresetService audioEffectPresetService = new AudioEffectPresetService();

        public VoicesTab()
        {
            InitializeComponent();

            voiceComboBox.LoadPresets();

            if (audioEffectPresetService.Config.Presets.Count > 0)
            {
                AudioEffectPreset firstPreset = audioEffectPresetService.Config.Presets[0];

                _currentPreset = firstPreset;

                audioEffectPresetService.CurrentPresetName = firstPreset.Name;

                effectsRack.Enabled = true;
            }

            audioPlayer.AudioFilePath = tempFilePath;
            audioPlayer.AudioEffectService = audioEffectService;
            audioPlayer.AudioEffectPresetService = audioEffectPresetService;

            audioEffectService.CurrentFilePath = tempFilePath;

            effectsRack.AudioEffectService = audioEffectService;
            effectsRack.AudioEffectPresetService = audioEffectPresetService;
            effectsRack.LoadEffects();

            voiceComboBox.PresetChanged += voiceComboBox_PresetChanged;
        }

        private void voiceComboBox_PresetChanged(object sender, EventArgs e)
        {
            AudioEffectPreset preset = ((PresetChangedEventArgs)e).preset;

            effectsRack.ClearControls();
            effectsRack.ClearEffects();

            if (preset == null)
            {
                effectsRack.Enabled = false;

                return;
            }

            effectsRack.Enabled = true;

            effectsRack.LoadEffects();

            _currentPreset = preset;

            audioEffectPresetService.CurrentPresetName = preset.Name;
        }

        private void createVoiceButton_Click(object sender, EventArgs e)
        {
            string input = PromptDialog.Show(
                "Create new voice",
                "Enter voice name:",
                "New Voice"
            );

            AudioEffectPreset existingPreset = audioEffectPresetService.Config.Presets.Find(v => v.Name == input);

            if (existingPreset != null)
            {
                throw new Exception($"Preset ${input} already exists");
            }

            audioEffectPresetService.CreatePreset(input);

            voiceComboBox.LoadPresets();
        }

        private void recordButton_Click(object sender, EventArgs e)
        {
            if (!Directory.Exists(Path.GetDirectoryName(tempFilePath)))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(tempFilePath));
            }

            audioPlayer.StopAndDisposePlayback();

            audioRecordingService.StartRecording(
                tempFilePath,
                ConfigManager.Instance.Config.MicrophoneDeviceIndex,
                ConfigManager.Instance.Config.Gain
            );

            recordButton.Text = "Stop [F5]";

            recordButton.Click -= recordButton_Click;
            recordButton.Click += recordButton_ClickStop;
        }

        private async void recordButton_ClickStop(object sender, EventArgs e)
        {
            recordButton.Click -= recordButton_ClickStop;
            recordButton.Text = "Stopping...";
            recordButton.Enabled = false;

            try
            {
                await audioRecordingService.StopRecordingAsync();

                audioPlayer.Refresh();

                audioPlayer.AudioFilePath = tempFilePath;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Recording error");
            }
            finally
            {
                recordButton.Text = "Record [F5]";
                recordButton.Enabled = true;
                recordButton.Click += recordButton_Click;
            }
        }

        public void ToggleRecording()
        {
            recordButton.PerformClick();
        }

        private void renameButton_Click(object sender, EventArgs e)
        {
            // TODO: also update soundpacks
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            // TODO: also update soundpacks
        }
    }
}
