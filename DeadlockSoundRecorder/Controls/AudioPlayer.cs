
using DeadlockSoundRecorder.Models;
using DeadlockSoundRecorder.Services;
using DeadlockSoundRecorder.Services.AudioEffects;
using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.Remoting.Channels;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeadlockSoundRecorder.Controls
{
    public partial class AudioPlayer : UserControl
    {
        private string _audioFilePath;
        private float[] _waveformSamples = Array.Empty<float>();

        private AudioFileReader _audioReader;
        private WaveOutEvent _waveOut;

        private readonly Timer _playbackTimer =
            new Timer();

        private bool _isPlaying;
        private bool _isDragging;

        private float _progress;

        private float[] _waveformMin = Array.Empty<float>();
        private float[] _waveformMax = Array.Empty<float>();

        private bool _resumeAfterDrag;

        private AudioEffect[][] _effectChains;

        private AudioEffectSampleProvider _effectProvider;

        public string AudioFilePath
        {
            get => _audioFilePath;
            set
            {
                if (_audioFilePath == value)
                    return;

                StopAndDisposePlayback();

                _audioFilePath = value;
                _progress = 0;
                _waveformSamples = Array.Empty<float>();

                waveFormPanel.Invalidate();

                if (!string.IsNullOrEmpty(value))
                {
                    _ = LoadWaveformAsync();
                } else
                {
                    _waveformMin = Array.Empty<float>();
                    _waveformMax = Array.Empty<float>();

                    playButton.Enabled = false;

                    UpdateStatusLabel();
                }
            }
        }

        public AudioPlayer()
        {
            InitializeComponent();

            UpdatePlayButton();

            BackColor = AppColors.BackgroundCard;
            waveFormPanel.BackColor = AppColors.BackgroundCard;

            statusLabel.ForeColor = AppColors.TextTertiary;

            waveFormPanel.Paint += WaveFormPanel_Paint;
            waveFormPanel.Resize += (s, e) =>
            {
                if (_waveformSamples.Length > 0)
                {
                    BuildWaveformCache();
                    waveFormPanel.Invalidate();
                }
            };

            waveFormPanel.MouseDown += WaveFormPanel_MouseDown;
            waveFormPanel.MouseMove += WaveFormPanel_MouseMove;
            waveFormPanel.MouseUp += WaveFormPanel_MouseUp;

            playButton.Click += PlayButton_Click;

            _playbackTimer.Interval = 30;
            _playbackTimer.Tick += PlaybackTimer_Tick;

            AudioEffectService.Instance.EffectControlChanged +=
                AudioEffectService_EffectControlChanged;

            AudioEffectService.Instance.EffectAdded +=
                AudioEffectService_EffectAdded;

            AudioEffectService.Instance.EffectRemoved +=
                AudioEffectService_EffectRemoved;

            Disposed += (s, e) =>
            {
                StopAndDisposePlayback();

                _playbackTimer.Dispose();

                _effectChains = null;
                _effectProvider = null;

                AudioEffectService.Instance.EffectControlChanged -=
                    AudioEffectService_EffectControlChanged;

                AudioEffectService.Instance.EffectAdded -=
                    AudioEffectService_EffectAdded;

                AudioEffectService.Instance.EffectRemoved -=
                    AudioEffectService_EffectRemoved;

                AudioEffectService.Instance.EffectControlChanged -= AudioEffectService_EffectControlChanged;
            };
        }

        private void AudioEffectService_EffectControlChanged(
            string filePath,
            string effectName,
            string controlName,
            object value)
        {
            // Only update the currently playing file.
            if (filePath != AudioFilePath)
                return;

            if (_effectChains == null)
                return;

            // Update every channel's instance of this effect.
            foreach (var chain in _effectChains)
            {
                foreach (var effect in chain)
                {
                    if (effect.Name != effectName)
                        continue;

                    effect.UpdateControl(controlName, value);
                }
            }
        }

        private void AudioEffectService_EffectAdded(string filePath, AudioEffectConfig effectConfig)
        {
            if (filePath != AudioFilePath || effectConfig == null)
                return;

            if (_audioReader == null)
                return;

            RebuildEffectPipeline();
        }

        private void AudioEffectService_EffectRemoved(string filePath, AudioEffectConfig effectConfig)
        {
            if (filePath != AudioFilePath)
                return;

            if (_audioReader == null)
                return;

            RebuildEffectPipeline();
        }

        private void WaveFormPanel_MouseDown(
    object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            _isDragging = true;
            _resumeAfterDrag = _isPlaying;

            waveFormPanel.Capture = true;

            // Temporarily pause audio while seeking.
            if (_resumeAfterDrag)
            {
                _waveOut.Pause();
                _playbackTimer.Stop();
            }

            SeekToPosition(e.X);
        }

        private void WaveFormPanel_MouseMove(
            object sender, MouseEventArgs e)
        {
            if (!_isDragging)
                return;

            SeekToPosition(e.X);
        }

        private void WaveFormPanel_MouseUp(
            object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            _isDragging = false;
            waveFormPanel.Capture = false;

            // Resume playback if it was playing before dragging.
            if (_resumeAfterDrag)
            {
                _waveOut.Play();
                _playbackTimer.Start();
            }

            _resumeAfterDrag = false;
        }

        private void SeekToPosition(int mouseX)
        {
            if (string.IsNullOrEmpty(AudioFilePath) ||
                !File.Exists(AudioFilePath))
                return;

            EnsurePlaybackInitialized();

            int width = waveFormPanel.ClientSize.Width;
            if (width <= 0)
                return;

            float oldProgress = _progress;
            float position = Math.Max(0f, Math.Min(mouseX / (float)width, 1f));

            _audioReader.CurrentTime = TimeSpan.FromSeconds(
                _audioReader.TotalTime.TotalSeconds * position);

            _progress = position;
            InvalidateProgressChange(oldProgress, _progress);
        }

        // Repaint only the part whose waveform color or playhead changed.
        private void InvalidateProgressChange(float oldProgress, float newProgress)
        {
            int width = waveFormPanel.ClientSize.Width;
            int height = waveFormPanel.ClientSize.Height;

            if (width <= 0 || height <= 0)
                return;

            int oldX = (int)Math.Round(oldProgress * width);
            int newX = (int)Math.Round(newProgress * width);

            // Include a little padding for the 2px playhead pen.
            int left = Math.Max(0, Math.Min(oldX, newX) - 2);
            int right = Math.Min(width, Math.Max(oldX, newX) + 3);

            if (right > left)
                waveFormPanel.Invalidate(new Rectangle(left, 0, right - left, height));
        }

        private void RebuildEffectPipeline()
        {
            if (_audioReader == null)
                return;

            // Remember the current playback state.
            bool wasPlaying = _isPlaying;
            TimeSpan currentPosition = _audioReader.CurrentTime;

            // Stop playback and prevent timer updates.
            _playbackTimer.Stop();
            _isPlaying = false;

            // Dispose the old playback output.
            if (_waveOut != null)
            {
                _waveOut.PlaybackStopped -= WaveOut_PlaybackStopped;
                _waveOut.Stop();
                _waveOut.Dispose();
                _waveOut = null;
            }

            // Dispose the old audio reader.
            _effectProvider = null;

            _audioReader.Dispose();
            _audioReader = null;

            // Recreate the entire pipeline using the latest effects.
            EnsurePlaybackInitialized();

            // Restore the playback position.
            if (currentPosition > _audioReader.TotalTime)
                currentPosition = _audioReader.TotalTime;

            _audioReader.CurrentTime = currentPosition;

            // Resume playback if it was playing before.
            if (wasPlaying)
            {
                _waveOut.Play();
                _isPlaying = true;
                _playbackTimer.Start();
            }

            UpdatePlayButton();
        }


        private void EnsurePlaybackInitialized()
        {
            if (_audioReader != null && _waveOut != null)
                return;

            _audioReader = new AudioFileReader(AudioFilePath);

            _effectChains = AudioEffectService.Instance.CreateEffectChainsForFile(
                AudioFilePath,
                _audioReader.WaveFormat.Channels
             );

            _effectProvider = new AudioEffectSampleProvider(
                _audioReader,
                _effectChains
            );

            _waveOut = new WaveOutEvent();

            // Initialize with processed audio instead of raw audio.
            _waveOut.Init(_effectProvider);

            _waveOut.PlaybackStopped += WaveOut_PlaybackStopped;
        }


        private void UpdatePlayButton()
        {
            // Index 0 = play, index 1 = pause.
            playButton.Image = _isPlaying ? Properties.Resources.pauseSolidBlack : Properties.Resources.playSolidBlack;

            playButton.Invalidate();
        }

        private void UpdateStatusLabel()
        {
            if (_waveformSamples.Length > 0)
            {
                statusLabel.Visible = false;
            } else
            {
                statusLabel.Visible = true;
            }
        }

        private void PlaybackTimer_Tick(object sender, EventArgs e)
        {
            if (_isDragging || _audioReader == null)
                return;

            float oldProgress = _progress;

            if (_audioReader.TotalTime.TotalSeconds > 0)
            {
                _progress = (float)(
                    _audioReader.CurrentTime.TotalSeconds /
                    _audioReader.TotalTime.TotalSeconds);

                _progress = Math.Max(0f, Math.Min(_progress, 1f));
            }

            if (Math.Abs(_progress - oldProgress) > 0.000001f)
                InvalidateProgressChange(oldProgress, _progress);
        }

        private void WaveOut_PlaybackStopped(object sender, StoppedEventArgs e)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            BeginInvoke(new Action(() =>
            {
                _isPlaying = false;
                _playbackTimer.Stop();

                if (_audioReader != null)
                {
                    _audioReader.CurrentTime = TimeSpan.Zero;
                    _progress = 0;
                }

                UpdatePlayButton();
                waveFormPanel.Invalidate();
            }));
        }

        private void BuildWaveformCache()
        {
            if (_waveformSamples == null || _waveformSamples.Length == 0)
            {
                _waveformMin = Array.Empty<float>();
                _waveformMax = Array.Empty<float>();
                return;
            }

            int width = waveFormPanel.ClientSize.Width;

            if (width <= 0)
                return;

            _waveformMin = new float[width];
            _waveformMax = new float[width];

            int sampleCount = _waveformSamples.Length;

            for (int x = 0; x < width; x++)
            {
                int start = (int)((long)x * sampleCount / width);
                int end = (int)((long)(x + 1) * sampleCount / width);

                if (end <= start)
                    end = start + 1;

                end = Math.Min(end, sampleCount);

                float min = 1f;
                float max = -1f;

                for (int i = start; i < end; i++)
                {
                    float sample = _waveformSamples[i];

                    min = Math.Min(min, sample);
                    max = Math.Max(max, sample);
                }

                const float minVisualRange = 0.04f;

                if (max - min < minVisualRange)
                {
                    float middle = (max + min) / 2f;

                    min = middle - minVisualRange / 2f;
                    max = middle + minVisualRange / 2f;
                }

                _waveformMin[x] = min;
                _waveformMax[x] = max;
            }
        }

        private async Task LoadWaveformAsync()
        {
            playButton.Enabled = false;

            if (string.IsNullOrEmpty(AudioFilePath) ||
                !File.Exists(AudioFilePath))
                return;

            string filePath = AudioFilePath;

            try
            {
                float[] samples = await Task.Run(() =>
                {
                    using (var reader = new AudioFileReader(filePath))
                    {
                        int channels = reader.WaveFormat.Channels;

                        float[] buffer = new float[4096 * channels];
                        var result = new List<float>();

                        int read;

                        while ((read = reader.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            int frames = read / channels;

                            for (int i = 0; i < frames; i++)
                            {
                                float strongestSample = 0f;
                                float strongestMagnitude = -1f;
                                int frameOffset = i * channels;

                                for (int c = 0; c < channels; c++)
                                {
                                    float sample = buffer[frameOffset + c];
                                    float magnitude = Math.Abs(sample);

                                    if (magnitude > strongestMagnitude)
                                    {
                                        strongestMagnitude = magnitude;
                                        strongestSample = sample;
                                    }
                                }

                                result.Add(strongestSample);
                            }
                        }

                        return result.ToArray();
                    }
                });

                // Ignore outdated loading operations
                if (AudioFilePath != filePath)
                    return;

                _waveformSamples = samples;

                UpdateStatusLabel();

                if (waveFormPanel.Width > 0)
                {
                    BuildWaveformCache();
                }

                playButton.Enabled = true;

                waveFormPanel.Invalidate();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
            }
        }

        private void WaveFormPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle clip = Rectangle.Intersect(
                e.ClipRectangle, waveFormPanel.ClientRectangle);

            int width = Math.Min(
                waveFormPanel.ClientSize.Width,
                _waveformMin.Length);
            int height = waveFormPanel.ClientSize.Height;

            if (width <= 0 || height <= 0 || clip.Width <= 0 || clip.Height <= 0)
                return;

            // Clear only the invalidated area. Graphics.Clear() clears the whole surface.
            using (var backgroundBrush = new SolidBrush(waveFormPanel.BackColor))
                g.FillRectangle(backgroundBrush, clip);

            float centerY = height / 2f;
            float halfHeight = height * 0.45f;
            float progressX = _progress * width;

            int firstX = Math.Max(0, clip.Left);
            int lastX = Math.Min(width - 1, clip.Right - 1);

            using (Pen playedPen = new Pen(AppColors.Primary, 1f))
            using (Pen remainingPen = new Pen(AppColors.BackgroundTertiary, 1f))
            using (Pen markerPen = new Pen(AppColors.Primary, 2f))
            {
                // Draw only waveform columns inside the invalidated clip.
                for (int x = firstX; x <= lastX; x++)
                {
                    float top = centerY - _waveformMax[x] * halfHeight;
                    float bottom = centerY - _waveformMin[x] * halfHeight;
                    Pen pen = x < progressX ? playedPen : remainingPen;
                    g.DrawLine(pen, x, top, x, bottom);
                }

                // Draw the playhead only when it intersects this paint region.
                if (progressX >= clip.Left - 1 && progressX <= clip.Right + 1)
                {
                    g.DrawLine(markerPen, progressX, 0, progressX, height);
                }
            }
        }

        private void PlayButton_Click(object sender, EventArgs e)
        {
            Play();
        }

        public void Play()
        {
            if (string.IsNullOrEmpty(AudioFilePath) ||
                !File.Exists(AudioFilePath))
                return;

            if (_isPlaying)
            {
                _waveOut.Pause();
                _isPlaying = false;
                _playbackTimer.Stop();
            }
            else
            {
                EnsurePlaybackInitialized();

                // Restart if playback reached the end.
                if (_audioReader.CurrentTime >= _audioReader.TotalTime)
                    _audioReader.CurrentTime = TimeSpan.Zero;

                _waveOut.Play();
                _isPlaying = true;
                _playbackTimer.Start();
            }

            UpdatePlayButton();
        }

        public void StopAndDisposePlayback()
        {
            _playbackTimer.Stop();

            _isPlaying = false;

            _effectProvider = null;

            if (_waveOut != null)
            {
                _waveOut.PlaybackStopped -= WaveOut_PlaybackStopped;
                _waveOut.Stop();
                _waveOut.Dispose();
                _waveOut = null;
            }

            if (_audioReader != null)
            {
                _audioReader.Dispose();
                _audioReader = null;
            }

            UpdatePlayButton();
        }
    }
}
