 using DeadlockSoundRecorder.Models;
using DeadlockSoundRecorder.Services.AudioEffects;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeadlockSoundRecorder.Services
{
    public class AudioEffectPresetService
    {
        private static AudioEffectPresetService _instance = null;

        public static AudioEffectPresetService Instance
        {
            get
            {
                if(_instance == null)
                {
                    _instance = new AudioEffectPresetService();
                }

                return _instance;
            }
        }

        public AudioEffectPresetsConfig Config = new AudioEffectPresetsConfig();

        public string CurrentPresetName { get; set; }

        private readonly string _presetsConfigFile;

        public event Action<AudioEffectPreset, string, string, object> EffectControlChanged;

        public event Action<AudioEffectPreset, AudioEffectConfig> EffectAdded;

        public event Action<AudioEffectPreset, AudioEffectConfig> EffectRemoved;

        public AudioEffectPresetService()
        {
            string appDataPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "DeadlockSoundRecorder"
            );

            Directory.CreateDirectory(appDataPath);

            _presetsConfigFile = Path.Combine(appDataPath, "presets.json");

            LoadPresets();
        }

        public void LoadPresets()
        {
            if (!File.Exists(_presetsConfigFile))
            {
                Config = new AudioEffectPresetsConfig();

                Save();
            } else
            {
                string json = File.ReadAllText(_presetsConfigFile);

                Config = JsonConvert.DeserializeObject<AudioEffectPresetsConfig>(json);
            }
        }

        public void CreatePreset(string name, List<AudioEffectConfig> audioEffectConfigs = null)
        {
            if (name == null)
            {
                throw new ArgumentException("Parameter name is missing");
            }

            AudioEffectPreset existingPreset = GetPresetByName(name);

            if (existingPreset != null)
            {
                throw new Exception($"Preset \"{name}\" already exists");
            }

            AudioEffectPreset preset = new AudioEffectPreset()
            {
                Name = name,
            };

            if (audioEffectConfigs != null)
            {
                preset.EffectConfigs = audioEffectConfigs;
            }

            Config.Presets.Add(preset);

            Save();
        }

        public AudioEffectPreset GetPresetByName(string name)
        {
            return Config.Presets.FirstOrDefault(v => v.Name == name);
        }

        public void DeletePreset(string name)
        {
            AudioEffectPreset preset = GetPresetByName(name);

            if (preset == null)
            {
                throw new Exception($"Preset {name} not found");
            }

            Config.Presets.Remove(preset);

            Save();
        }

        public void ApplyPreset(string name)
        {
            AudioEffectPreset preset = GetPresetByName(name);

            if (preset == null)
            {
                throw new Exception($"Preset {name} not found");
            }

            foreach (AudioEffectConfig audioEffectConfig in preset.EffectConfigs)
            {
                Type effectType = AudioEffectService.Instance.GetEffectTypeByName(audioEffectConfig.Name);

                AudioEffect effect = (AudioEffect)Activator.CreateInstance(effectType);

                AudioEffectService.Instance.AppendEffect(effect, audioEffectConfig.ControlConfigs);
            }
        }

        public void AppendEffect(AudioEffect effect, List<AudioEffectControlConfig> controlConfigs = null)
        {
            if (CurrentPresetName == null)
            {
                throw new Exception($"CurrentEffectName is missing");
            }

            var preset = GetPresetByName(CurrentPresetName);

            if (preset == null)
            {
                throw new Exception($"Preset {CurrentPresetName} not found");
            }

            var effectConfig = preset.EffectConfigs
                .FirstOrDefault(v => v.Name == effect.Name);

            if (effectConfig != null)
            {
                return;
            }

            int nextOrder = 0;

            if (preset.EffectConfigs.Count > 0)
            {
                nextOrder = preset.EffectConfigs.Max(v => v.Order) + 1;
            }

            effectConfig = new AudioEffectConfig()
            {
                Name = effect.Name,
                ControlConfigs = new List<AudioEffectControlConfig>(),
                Order = nextOrder
            };

            if (controlConfigs != null)
            {
                effectConfig.ControlConfigs = controlConfigs;
            }

            preset.EffectConfigs.Add(effectConfig);

            EffectAdded?.Invoke(
                preset,
                effectConfig
            );

            Save();
        }

        public void RemoveEffect(AudioEffectConfig effectConfig)
        {
            if (effectConfig == null)
            {
                return;
            }

            if (CurrentPresetName == null)
            {
                throw new Exception($"CurrentEffectName is missing");
            }

            var preset = GetPresetByName(CurrentPresetName);

            if (preset == null)
            {
                throw new Exception($"Preset {CurrentPresetName} not found");
            }

            preset.EffectConfigs.Remove(effectConfig);

            EffectRemoved?.Invoke(
                preset,
                effectConfig
            );

            Save();
        }

        public void UpdateEffectControlValue(
            AudioEffect effect,
            AudioEffectControl control,
            object value)
        {
            if (CurrentPresetName == null)
            {
                throw new Exception($"CurrentEffectName is missing");
            }

            var preset = Config.Presets.Find(v => v.Name == CurrentPresetName);

            if (preset == null)
            {
                throw new Exception($"Preset {CurrentPresetName} not found");
            }

            var effectConfig = preset.EffectConfigs
                .FirstOrDefault(v => v.Name == effect.Name);

            if (effectConfig == null)
            {
                effectConfig = new AudioEffectConfig()
                {
                    Name = effect.Name,
                    ControlConfigs = new List<AudioEffectControlConfig>()
                };

                preset.EffectConfigs.Add(effectConfig);
            }

            var controlConfig = effectConfig.ControlConfigs
                .FirstOrDefault(v => v.Name == control.Name);

            if (controlConfig == null)
            {
                controlConfig = new AudioEffectControlConfig()
                {
                    Name = control.Name
                };

                effectConfig.ControlConfigs.Add(controlConfig);
            }

            controlConfig.Value = value;

            EffectControlChanged?.Invoke(
                preset,
                effect.Name,
                control.Name,
                value
            );

            Save();
        }

        public AudioEffect[][] CreateEffectChainsForPreset(int channels) {
            AudioEffectPreset preset = GetPresetByName(CurrentPresetName);

            var effectConfigs = preset?.EffectConfigs
                ?? new List<AudioEffectConfig>();

            var chains = new AudioEffect[channels][];

            for (int channel = 0; channel < channels; channel++)
            {
                var effects = new List<AudioEffect>();

                foreach (var config in effectConfigs.OrderBy(v => v.Order))
                {
                    AudioEffect effect = AudioEffectService.Instance.CreateEffect(config);

                    if (effect != null)
                        effects.Add(effect);
                }

                chains[channel] = effects.ToArray();
            }

            return chains;
        }

        public void Save()
        {
            string json = JsonConvert.SerializeObject(
                Config,
                Formatting.Indented
            );

            File.WriteAllText(_presetsConfigFile, json);
        }
    }
}
