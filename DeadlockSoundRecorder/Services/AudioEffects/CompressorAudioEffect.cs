
using DeadlockSoundRecorder.Models;
using System;
using System.Collections.Generic;

namespace DeadlockSoundRecorder.Services.AudioEffects
{
    public class CompressorAudioEffect : AudioEffect
    {
        private readonly int sampleRate = 44100;

        private float envelope;
        private float currentGain = 1.0f;

        private volatile float _threshold = -18.0f;
        private volatile float _ratio = 4.0f;
        private volatile float _attack = 10.0f;
        private volatile float _release = 100.0f;
        private volatile float _makeupGain = 0.0f;

        public float Threshold
        {
            get => _threshold;
            set => _threshold = Math.Max(
                -60.0f,
                Math.Min(0.0f, value));
        }

        public float Ratio
        {
            get => _ratio;
            set => _ratio = Math.Max(
                1.0f,
                Math.Min(20.0f, value));
        }

        public float Attack
        {
            get => _attack;
            set => _attack = Math.Max(
                0.1f,
                Math.Min(100.0f, value));
        }

        public float Release
        {
            get => _release;
            set => _release = Math.Max(
                10.0f,
                Math.Min(1000.0f, value));
        }

        public float MakeupGain
        {
            get => _makeupGain;
            set => _makeupGain = Math.Max(
                0.0f,
                Math.Min(24.0f, value));
        }

        public override string Name => "Compressor";

        public override List<AudioEffectControl> Controls { get; }
            = new List<AudioEffectControl>
        {
            new AudioEffectControl
            {
                Name = "Threshold",
                DataType = "float",
                Label = "Threshold",
                MinValue = -60.0f,
                MaxValue = 0.0f,
                Step = 1.0f,
                DefaultValue = -18.0f,
                ValueSuffix = " dB"
            },
            new AudioEffectControl
            {
                Name = "Ratio",
                DataType = "float",
                Label = "Ratio",
                MinValue = 1.0f,
                MaxValue = 20.0f,
                Step = 0.5f,
                DefaultValue = 4.0f,
                ValueSuffix = ":1"
            },
            new AudioEffectControl
            {
                Name = "Attack",
                DataType = "float",
                Label = "Attack",
                MinValue = 0.1f,
                MaxValue = 100.0f,
                Step = 0.5f,
                DefaultValue = 10.0f,
                ValueSuffix = " ms"
            },
            new AudioEffectControl
            {
                Name = "Release",
                DataType = "float",
                Label = "Release",
                MinValue = 10.0f,
                MaxValue = 1000.0f,
                Step = 10.0f,
                DefaultValue = 100.0f,
                ValueSuffix = " ms"
            },
            new AudioEffectControl
            {
                Name = "MakeupGain",
                DataType = "float",
                Label = "Makeup Gain",
                MinValue = 0.0f,
                MaxValue = 24.0f,
                Step = 0.5f,
                DefaultValue = 0.0f,
                ValueSuffix = " dB"
            }
        };

        public override float Process(float input)
        {
            float threshold = _threshold;
            float ratio = _ratio;
            float attack = _attack;
            float release = _release;
            float makeupGain = _makeupGain;

            // Detect input level.
            float inputLevel = Math.Abs(input);

            // Calculate envelope coefficients.
            float attackCoefficient = (float)Math.Exp(
                -1.0 / (attack * 0.001 * sampleRate));

            float releaseCoefficient = (float)Math.Exp(
                -1.0 / (release * 0.001 * sampleRate));

            // Smooth the input envelope.
            if (inputLevel > envelope)
            {
                envelope =
                    attackCoefficient * envelope
                    + (1.0f - attackCoefficient) * inputLevel;
            }
            else
            {
                envelope =
                    releaseCoefficient * envelope
                    + (1.0f - releaseCoefficient) * inputLevel;
            }

            // Convert envelope to dB.
            float envelopeDb = 20.0f *
                (float)Math.Log10(Math.Max(envelope, 0.000001f));

            // Calculate compression.
            float gainReductionDb = 0.0f;

            if (envelopeDb > threshold)
            {
                gainReductionDb =
                    (threshold - envelopeDb) * (1.0f - 1.0f / ratio);
            }

            // Convert gain reduction to linear gain.
            float targetGain = (float)Math.Pow(
                10.0,
                gainReductionDb / 20.0);

            // Smooth gain changes.
            if (targetGain < currentGain)
            {
                currentGain = targetGain;
            }
            else
            {
                currentGain =
                    releaseCoefficient * currentGain
                    + (1.0f - releaseCoefficient) * targetGain;
            }

            // Apply makeup gain.
            float makeupGainLinear = (float)Math.Pow(
                10.0,
                makeupGain / 20.0);

            float output =
                input * currentGain * makeupGainLinear;

            // Prevent clipping.
            return Math.Max(-1.0f, Math.Min(1.0f, output));
        }

        public override void UpdateControl(string name, object value)
        {
            float floatValue = Convert.ToSingle(value);

            switch (name)
            {
                case "Threshold":
                    Threshold = floatValue;
                    break;

                case "Ratio":
                    Ratio = floatValue;
                    break;

                case "Attack":
                    Attack = floatValue;
                    break;

                case "Release":
                    Release = floatValue;
                    break;

                case "MakeupGain":
                    MakeupGain = floatValue;
                    break;
            }
        }

        public override void Reset()
        {
            envelope = 0.0f;
            currentGain = 1.0f;
        }
    }
}
