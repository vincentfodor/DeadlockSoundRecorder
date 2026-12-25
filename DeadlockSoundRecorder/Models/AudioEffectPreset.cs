using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeadlockSoundRecorder.Models
{
    public class AudioEffectPreset
    {
        public string Name { get; set; }
        public List<AudioEffectConfig> EffectConfigs { get; set; } = new List<AudioEffectConfig>();
    }

    public class AudioEffectPresetsConfig
    {
        public List<AudioEffectPreset> Presets { get; set; } = new List<AudioEffectPreset>();
    }
}
