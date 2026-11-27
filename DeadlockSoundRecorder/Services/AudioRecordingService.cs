
using NAudio.Lame;
using NAudio.Wave;
using System;
using System.IO;
using System.Threading.Tasks;

namespace DeadlockSoundRecorder.Services
{
    public class AudioRecordingService
    {
        private WaveInEvent waveIn;
        private WaveFileWriter writer;

        private TaskCompletionSource<bool> recordingCompletion;

        private string temporaryFilePath;
        private string outputFilePath;

        private float gain;
        private bool stopRequested;

        public bool IsRecording => waveIn != null && !stopRequested;

        public void StartRecording(
            string filePath,
            int deviceNumber,
            float gain)
        {
            if (IsRecording)
                throw new InvalidOperationException("Already recording.");

            this.gain = gain;
            this.outputFilePath = filePath;
            this.temporaryFilePath = Path.Combine(
                Path.GetDirectoryName(filePath),
                Path.GetFileNameWithoutExtension(filePath) + "_recording.wav"
            );

            string directory = Path.GetDirectoryName(filePath);

            if (!Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            if (File.Exists(temporaryFilePath))
                File.Delete(temporaryFilePath);

            waveIn = new WaveInEvent
            {
                WaveFormat = new WaveFormat(44100, 1),
                DeviceNumber = deviceNumber
            };

            writer = new WaveFileWriter(
                temporaryFilePath,
                waveIn.WaveFormat
            );

            recordingCompletion = new TaskCompletionSource<bool>(
                TaskCreationOptions.RunContinuationsAsynchronously
            );

            stopRequested = false;

            waveIn.DataAvailable += WaveIn_DataAvailable;
            waveIn.RecordingStopped += WaveIn_RecordingStopped;

            waveIn.StartRecording();
        }

        private void WaveIn_DataAvailable(
            object sender,
            WaveInEventArgs e)
        {
            if (writer == null)
                return;

            byte[] buffer = e.Buffer;

            // Convert decibels to linear gain.
            double gainMultiplier = Math.Pow(10.0, gain / 20.0);

            for (int i = 0; i + 1 < e.BytesRecorded; i += 2)
            {
                short sample = (short)(
                    buffer[i] | (buffer[i + 1] << 8)
                );

                int amplified = (int)(sample * gainMultiplier);

                // Prevent clipping.
                amplified = Math.Max(
                    short.MinValue,
                    Math.Min(short.MaxValue, amplified)
                );

                buffer[i] = (byte)(amplified & 0xFF);
                buffer[i + 1] = (byte)((amplified >> 8) & 0xFF);
            }

            writer.Write(buffer, 0, e.BytesRecorded);
        }

        public Task StopRecordingAsync()
        {
            if (waveIn == null)
                return Task.CompletedTask;

            if (stopRequested)
                return recordingCompletion.Task;

            stopRequested = true;

            waveIn.StopRecording();

            return recordingCompletion.Task;
        }

        private async void WaveIn_RecordingStopped(
    object sender,
    StoppedEventArgs e)
        {
            WaveInEvent capture = waveIn;

            try
            {
                capture.DataAvailable -= WaveIn_DataAvailable;
                capture.RecordingStopped -= WaveIn_RecordingStopped;

                writer?.Dispose();
                writer = null;

                capture.Dispose();
                waveIn = null;

                if (e.Exception != null)
                    throw e.Exception;

                if (File.Exists(outputFilePath))
                    File.Delete(outputFilePath);

                File.Move(temporaryFilePath, outputFilePath);

                recordingCompletion.TrySetResult(true);
            }
            catch (Exception ex)
            {
                writer?.Dispose();
                writer = null;

                capture?.Dispose();
                waveIn = null;

                recordingCompletion.TrySetException(ex);
            }
        }

        public Task WaitForRecordingToStopAsync()
        {
            if (recordingCompletion == null)
                return Task.CompletedTask;

            return recordingCompletion.Task;
        }

        public float GetAudioDuration(string filePath)
        {
            using (var reader = new AudioFileReader(filePath))
            {
                return (float)reader.TotalTime.TotalSeconds;
            }
        }
    }
}
