using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeadlockSoundRecorder.Controls
{
    public class EffectChangedEventArgs : EventArgs
    {
        public Type effectType;

        public EffectChangedEventArgs(Type effectType)
        {
            this.effectType = effectType;
        }
    }

    partial class EffectComboBox : CustomComboBox
    {
        public EffectComboBox()
        {
            DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            Items.Add("Reverb");
            Items.Add("Echo");
            Items.Add("Gain");
            Items.Add("Pitch Shift");
            Items.Add("Limiter");
            Items.Add("Compressor");

            SelectedValueChanged += OnSelectedValueChanged;
        }

        public event EventHandler EffectChanged;

        public void OnSelectedValueChanged(object sender, EventArgs e)
        {
            Type effectType;

            switch (SelectedItem)
            {
                case "Reverb":
                    effectType = typeof(Services.AudioEffects.ReverbAudioEffect);
                    break;
                case "Echo":
                    effectType = typeof(Services.AudioEffects.EchoAudioEffect);
                    break;
                case "Gain":
                    effectType = typeof(Services.AudioEffects.GainAudioEffect);
                    break;
                case "Pitch Shift":
                    effectType = typeof(Services.AudioEffects.PitchShiftAudioEffect);
                    break;
                case "Limiter":
                    effectType = typeof(Services.AudioEffects.LimiterAudioEffect);
                    break;
                case "Compressor":
                    effectType = typeof(Services.AudioEffects.CompressorAudioEffect);
                    break;
                default:
                    effectType = null;
                    break;
            }

            EffectChanged?.Invoke(this, new EffectChangedEventArgs(effectType));
        }
    }
}
