using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeadlockSoundRecorder.Controls
{
    public class EffectItem
    {
        public string Name { get; set; }
        public string Value { get; set; }
    }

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

            DataSource = new List<EffectItem>
            {
                new EffectItem
                {
                    Name = "Reverb",
                    Value = "Reverb"
                }
            };

            DisplayMember = "Name";
            ValueMember = "Value";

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
                default:
                    effectType = null;
                    break;
            }

            EffectChanged?.Invoke(this, new EffectChangedEventArgs(effectType));
        }
    }
}
