using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeadlockSoundRecorder.Services.AudioEffects
{
    public class AudioEffectControl
    {
        public string Name { get; set; }
        public string DataType { get; set; }
        public string Label { get; set; }
        public object MinValue { get; set; }
        public object MaxValue { get; set; }
        public float Step { get; set; }
    }

    public abstract class AudioEffect
    {
        public virtual List<AudioEffectControl> Controls { get; } = new List<AudioEffectControl>();
        public virtual string Name { get; set; }
        public virtual float Process(float input) {
            return input;
        }
        public abstract void UpdateControl(string name, object value);
    }
}
