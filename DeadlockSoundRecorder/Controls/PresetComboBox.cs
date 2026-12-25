using DeadlockSoundRecorder.Models;
using DeadlockSoundRecorder.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeadlockSoundRecorder.Controls
{
    public class PresetChangedEventArgs : EventArgs
    {
        public AudioEffectPreset preset;

        public PresetChangedEventArgs(AudioEffectPreset preset)
        {
            this.preset = preset;
        }
    }

    public class PresetComboBox : CustomComboBox
    {
        public bool HasEmptyOption { get; set; } = false;

        public PresetComboBox()
        {
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            SelectedValueChanged += OnSelectedValueChanged;
        }

        public event EventHandler PresetChanged;

        public void OnSelectedValueChanged(object sender, EventArgs e)
        {
            AudioEffectPreset preset = AudioEffectPresetService.Instance.GetPresetByName(SelectedItem.ToString());

            PresetChanged?.Invoke(this, new PresetChangedEventArgs(preset));
        }

        public void LoadPresets()
        {
            AudioEffectPresetService.Instance.LoadPresets();

            List<string> options = AudioEffectPresetService.Instance.Config.Presets.Select(v => v.Name).ToList();

            if (HasEmptyOption)
            {
                options.Insert(0, "None");
            }

            DataSource = options;
        }
    }
}
