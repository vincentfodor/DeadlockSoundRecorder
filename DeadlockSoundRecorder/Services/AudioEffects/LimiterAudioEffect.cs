
using DeadlockSoundRecorder.Models;
using System;
using System.Collections.Generic;

namespace DeadlockSoundRecorder.Services.AudioEffects
{
    public class LimiterAudioEffect : AudioEffect
    {
        private readonly int sampleRate = 44100;

        private readonly float[] buffer;
        private int writePosition;

        private int lookAheadSamples;

        private float envelope;
        private float currentGain = 1.0f;

        private volatile float _threshold = -1.0f;
        private volatile float _release = 100.0f;
        private volatile float _outputGain = 0.0f;

        private const float MinThreshold = -24.0f;
        private const float MaxThreshold = 0.0f;

        public float Threshold
        {
            get => _threshold;
            set => _threshold = Math.Max(
                MinThreshold,
                Math.Min(MaxThreshold, value));
        }

        public float Release
        {
            get => _release;
            set => _release = Math.Max(
                10.0f,
                Math.Min(500.0f, value));
        }

        public float OutputGain
        {
            get => _outputGain;
            set => _outputGain = Math.Max(
                -12.0f,
                Math.Min(12.0f, value));
        }

        public override string Name => "Limiter";

        public override List<AudioEffectControl> Controls { get; }
            = new List<AudioEffectControl>
        {
            new AudioEffectControl
            {
                Name = "Threshold",
                DataType = "float",
                Label = "Threshold",
                MinValue = -24.0f,
                MaxValue = 0.0f,
                Step = 0.5f,
                DefaultValue = -1.0f,
                ValueSuffix = " dB"
            },
            new AudioEffectControl
            {
                Name = "Release",
                DataType = "float",
                Label = "Release",
                MinValue = 10.0f,
                MaxValue = 500.0f,
                Step = 10.0f,
                DefaultValue = 100.0f,
                ValueSuffix = " ms"
            },
            new AudioEffectControl
            {
                Name = "OutputGain",
                DataType = "float",
                Label = "Output Gain",
                MinValue = -12.0f,
                MaxValue = 12.0f,
                Step = 0.5f,
                DefaultValue = 0.0f,
                ValueSuffix = " dB"
            }
        };

        public LimiterAudioEffect()
        {
            // 5 ms look-ahead buffer.
            lookAheadSamples = (int)(sampleRate * 0.005f);

            buffer = new float[lookAheadSamples + 1];
        }

        public override float Process(float input)
        {
            float threshold = _threshold;
            float release = _release;
            float outputGain = _outputGain;

            // Convert threshold from dB to linear amplitude.
            float thresholdLinear =
                (float)Math.Pow(10.0, threshold / 20.0);

            // Convert output gain from dB to linear amplitude.
            float outputGainLinear =
                (float)Math.Pow(10.0, outputGain / 20.0);

            // Store incoming sample.
            buffer[writePosition] = input;

            // Read delayed sample.
            int readPosition =
                (writePosition + 1) % buffer.Length;

            float delayedSample = buffer[readPosition];

            // Detect input peak.
            float peak = Math.Abs(input);

            // Calculate required gain reduction.
            float targetGain = 1.0f;

            if (peak > thresholdLinear)
            {
                targetGain = thresholdLinear / peak;
            }

            // Attack is immediate.
            if (targetGain < currentGain)
            {
                currentGain = targetGain;
            }
            else
            {
                // Smooth release.
                float releaseCoefficient =
                    (float)Math.Exp(
                        -1.0 / (release * 0.001 * sampleRate));

                currentGain =
                    releaseCoefficient * currentGain
                    + (1.0f - releaseCoefficient) * targetGain;
            }

            // Advance circular buffer.
            writePosition++;

            if (writePosition >= buffer.Length)
                writePosition = 0;

            // Apply gain reduction and output gain.
            float output =
                delayedSample * currentGain * outputGainLinear;

            // Final safety clamp.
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

                case "Release":
                    Release = floatValue;
                    break;

                case "OutputGain":
                    OutputGain = floatValue;
                    break;
            }
        }

        public override void Reset()
        {
            Array.Clear(buffer, 0, buffer.Length);

            writePosition = 0;
            currentGain = 1.0f;
            envelope = 0.0f;
        }
    }
}
