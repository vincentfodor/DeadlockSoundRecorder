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
    public class AudioEffectService
    {
        public static AudioEffectService Instance { get; } = new AudioEffectService();

        public static Soundpack CurrentPack { get; set; }

        public string CurrentFilePath { get; set; }

        public AudioEffectsConfig CurrentConfig { get; private set; }

        private string _effectsConfigPath;

        public event Action<string, string, string, object> EffectControlChanged;

        public void LoadSoundpack(Soundpack soundpack)
        {
            CurrentPack = soundpack;

            _effectsConfigPath = Path.Combine(CurrentPack.FolderPath, "effects.json");

            if (!File.Exists(_effectsConfigPath))
            {
                File.Create(_effectsConfigPath).Dispose();
            }

            Load();
        }


        public void ApplyEffect(
            AudioEffect effect,
            AudioEffectControl control,
            object value)
        {
            var fileConfig = CurrentConfig.files
                .FirstOrDefault(v => v.FilePath == CurrentFilePath);

            if (fileConfig == null)
            {
                fileConfig = new AudioEffectsFileConfig()
                {
                    FilePath = CurrentFilePath,
                    Effects = new List<AudioEffectConfig>()
                };

                CurrentConfig.files.Add(fileConfig);
            }

            var effectConfig = fileConfig.Effects
                .FirstOrDefault(v => v.Name == effect.Name);

            if (effectConfig == null)
            {
                effectConfig = new AudioEffectConfig()
                {
                    Name = effect.Name,
                    ControlConfigs = new List<AudioEffectControlConfig>()
                };

                fileConfig.Effects.Add(effectConfig);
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
                CurrentFilePath,
                effect.Name,
                control.Name,
                value
            );

            Save();
        }

        public AudioEffect[][] CreateEffectChainsForFile(
            string filePath,
            int channels)
        {
            var fileConfig = CurrentConfig?.files?
                .FirstOrDefault(v => v.FilePath == filePath);

            var effectConfigs = fileConfig?.Effects
                ?? new List<AudioEffectConfig>();

            var chains = new AudioEffect[channels][];

            for (int channel = 0; channel < channels; channel++)
            {
                var effects = new List<AudioEffect>();

                foreach (var config in effectConfigs)
                {
                    AudioEffect effect = CreateEffect(config);

                    if (effect != null)
                        effects.Add(effect);
                }

                chains[channel] = effects.ToArray();
            }

            return chains;
        }

        private AudioEffect CreateEffect(AudioEffectConfig config)
        {
            AudioEffect effect = null;

            switch (config.Name)
            {
                case "Reverb":
                    effect = new ReverbAudioEffect();
                    break;
            }

            if (effect == null)
                return null;

            foreach (var controlConfig in config.ControlConfigs)
            {
                switch (effect)
                {
                    case ReverbAudioEffect reverb:
                        switch (controlConfig.Name)
                        {
                            case "Wet":
                                reverb.Wet = Convert.ToSingle(
                                    controlConfig.Value);
                                break;

                            case "Dry":
                                reverb.Dry = Convert.ToSingle(
                                    controlConfig.Value);
                                break;
                        }
                        break;
                }
            }

            return effect;
        }


        public void Load()
        {
            if (File.Exists(_effectsConfigPath))
            {
                string json = File.ReadAllText(_effectsConfigPath);

                CurrentConfig = JsonConvert.DeserializeObject<AudioEffectsConfig>(json) ?? new AudioEffectsConfig();
            }
            else
            {
                CurrentConfig = new AudioEffectsConfig();

                Save();
            }
        }

        public void Save()
        {
            string json = JsonConvert.SerializeObject(
                CurrentConfig,
                Formatting.Indented
            );

            File.WriteAllText(_effectsConfigPath, json);
        }
    }
}
