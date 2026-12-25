using DeadlockSoundRecorder.Controls;
using DeadlockSoundRecorder.Helpers;
using DeadlockSoundRecorder.Models;
using DeadlockSoundRecorder.Services;
using DeadlockSoundRecorder.Services.AudioEffects;
using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeadlockSoundRecorder.Tabs
{
    public partial class EditorTab : UserControl
    {
        private bool allowClose = false;
        private bool closingInProgress = false;
        private bool isUpdatingIsLoopedSwitch = false;

        private String SOURCES_PATH = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sources");
        private String SOUNDPACK_FOLDER_PATH => Path.Combine(ConfigManager.Instance.Config.CSDKFolderPath, "content", "citadel_addons");

        private string currentFilePath = null;
        private Soundpack currentSoundpack = null;

        public BindingList<string> files = new BindingList<string>();
        public BindingList<Soundpack> soundpacks = new BindingList<Soundpack>();
        public BindingList<string> soundpackNames = new BindingList<string>();

        private readonly AudioRecordingService audioRecordingService = new AudioRecordingService();
        private readonly SoundpackService soundpackService = new SoundpackService();
        private readonly FileBrowserService fileBrowserService = new FileBrowserService();
        private readonly InstallationService installationService = new InstallationService();

        private string[] excludedDirectories = new string[] { "models" };

        public EditorTab()
        {
            InitializeComponent();

            filesTreeViewInfoLabel.ForeColor = AppColors.TextTertiary;

            filesTreeView.BackColor = AppColors.BackgroundCard;
            filesTreeView.ScrollBarTrackColor = AppColors.BackgroundCard;
            filesTreeView.TreeBackColor = AppColors.BackgroundCard;
            filesTreeViewInfoLabel.BackColor = AppColors.BackgroundCard;

            filesTreeView.AfterSelect += filesTreeView_AfterSelect;
            packSelect.SelectedValueChanged += PackSelect_SelectedValueChanged;
            filesTreeView.Tree.BeforeExpand += filesTreeView_BeforeExpand;
            gainSlider.ValueChanged += gainSlider_ValueChanged;
            isLoopedSwitch.CheckedChanged += isLoopedSwitch_CheckedChanged;
            customAudioPlayer.TrimSelectionChanged += CustomAudioPlayer_TrimSelectionChanged;
            customAudioPlayer.AudioEffectPresetService = AudioEffectPresetService.Instance;

            gainSlider.Value = ConfigManager.Instance.Config.Gain;

            PopulateSoundpacks();
            PopulateFiles();

            UpdateNodeColors();
        }

        private void CustomAudioPlayer_TrimSelectionChanged(object sender, EventArgs e)
        {
            string currentFilePathWithExt = Path.ChangeExtension(currentFilePath, ".wav");

            AudioEffectsFileConfig existingAudioEffectsFileConfig = AudioEffectService.Instance.GetFileConfig(currentFilePathWithExt);

            if(existingAudioEffectsFileConfig == null)
            {
                existingAudioEffectsFileConfig = AudioEffectService.Instance.CreateFileConfig(
                    new AudioEffectsFileConfig()
                    {
                        FilePath = currentFilePathWithExt
                    }
                );
            }

            existingAudioEffectsFileConfig.TrimStart = customAudioPlayer.TrimStart;
            existingAudioEffectsFileConfig.TrimEnd = customAudioPlayer.TrimEnd;

            SoundpackFile soundpackFile = currentSoundpack.Files.FirstOrDefault(spf =>
                    string.Equals(spf.FilePath, filesTreeView.SelectedNode.FullPath, StringComparison.OrdinalIgnoreCase));

            if(soundpackFile.IsLooped)
            {
                float duration = audioRecordingService.GetAudioDuration(
                        Path.Combine(currentSoundpack.FolderPath, soundpackFile.FilePath + ".wav"));

                if (existingAudioEffectsFileConfig != null)
                {
                    TimeSpan trimStart = existingAudioEffectsFileConfig.TrimStart != null ? existingAudioEffectsFileConfig.TrimStart : TimeSpan.Zero;
                    TimeSpan trimEnd = existingAudioEffectsFileConfig.TrimEnd != null ? existingAudioEffectsFileConfig.TrimEnd : TimeSpan.Zero;

                    if (trimEnd == TimeSpan.Zero)
                        trimEnd = TimeSpan.FromSeconds(duration);

                    duration = (float)Math.Max(0, (trimEnd - trimStart).TotalSeconds);
                }

                soundpackService.UpdateLoopedState(
                    currentSoundpack,
                    soundpackFile,
                    packSelect.SelectedValue.ToString(),
                    soundpackFile.IsLooped,
                    duration);
            }

            AudioEffectService.Instance.Save();
        }

        private void recordButton_Click(object sender, EventArgs e)
        {
            string filePath = Path.Combine(
                SOUNDPACK_FOLDER_PATH,
                packSelect.SelectedValue.ToString(),
                $"{currentFilePath}.wav"
            );

            customAudioPlayer.StopAndDisposePlayback();
            customAudioPlayer.AudioFilePath = null;

            originalAudioPlayer.StopAndDisposePlayback();

            audioRecordingService.StartRecording(
                filePath,
                ConfigManager.Instance.Config.MicrophoneDeviceIndex,
                gainSlider.Value
            );

            recordButton.Text = "Stop [F5]";

            recordButton.Click -= recordButton_Click;
            recordButton.Click += recordButton_ClickStop;
        }

        private async void recordButton_ClickStop(object sender, EventArgs e)
        {
            recordButton.Click -= recordButton_ClickStop;
            recordButton.Text = "Stopping...";
            recordButton.Enabled = false;

            try
            {
                string customFilePath = Path.Combine(
                    SOUNDPACK_FOLDER_PATH,
                    packSelect.SelectedValue.ToString(),
                    $"{currentFilePath}.wav"
                );

                await audioRecordingService.StopRecordingAsync();

                AudioEffectService.Instance.ResetCurrentTrimSpan();

                currentSoundpack.LoadSoundpackFiles();

                UpdateNodeColors();

                SetCurrentFile(customFilePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Recording error");
            }
            finally
            {
                recordButton.Text = "Record [F5]";
                recordButton.Enabled = true;
                recordButton.Click += recordButton_Click;
            }
        }

        private void PackSelect_SelectedValueChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(packSelect.SelectedValue.ToString()))
            {
                filesTreeView.Enabled = true;
            } else
            {
                filesTreeView.Enabled = false;
            }

            string soundpackPath = Path.Combine(SOUNDPACK_FOLDER_PATH, packSelect.SelectedValue.ToString());

            currentSoundpack = soundpacks.FirstOrDefault(sp => sp.Name == packSelect.SelectedValue.ToString());

            currentSoundpack.LoadEncoding();
            currentSoundpack.LoadSoundpackFiles();

            AudioEffectService.Instance.LoadSoundpack(currentSoundpack);

            UpdateNodeColors();
        }

        private void createPackButton_Click(object sender, EventArgs e)
        {
            string input = PromptDialog.Show(
                "Create new pack",
                "Enter pack name:",
                "New Pack"
            );

            if (soundpacks.Any(sp => sp.Name == input))
            {
                MessageBox.Show("A pack with this name already exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            if (input != null)
            {
                soundpackService.CreateSoundpack(SOUNDPACK_FOLDER_PATH, input);

                soundpacks.Add(new Soundpack(input, new List<SoundpackFile>(), Path.Combine(SOUNDPACK_FOLDER_PATH, input)));
                soundpackNames.Add(input);

                packSelect.SelectedItem = input;
            }
        }

        private void UpdateNodeColors()
        {
            foreach (TreeNode node in filesTreeView.Nodes)
            {
                UpdateNodeColor(node);
            }
        }


        private void UpdateNodeColor(TreeNode node)
        {
            if (node.Text == "Loading...")
            {
                return;
            }

            if (!(node.Tag is string path))
            {
                return;
            }

            if (currentSoundpack == null)
            {
                return;
            }

            string relativePath = path
                .Substring(SOURCES_PATH.Length)
                .TrimStart(Path.DirectorySeparatorChar)
                .Replace(Path.DirectorySeparatorChar, '\\');

            if (File.Exists(path))
            {
                relativePath = Path.ChangeExtension(relativePath, null);

                node.ForeColor = currentSoundpack.Files.Any(soundpackFile =>
                    string.Equals(Path.ChangeExtension(soundpackFile.FilePath, null), relativePath, StringComparison.OrdinalIgnoreCase))
                        ? AppColors.Primary
                        : filesTreeView.ForeColor;

                return;
            }

            if (Directory.Exists(path))
            {
                bool containsSound = currentSoundpack.Files.Any(soundpackFile =>
                    soundpackFile.FilePath.StartsWith(relativePath + "\\", StringComparison.OrdinalIgnoreCase));

                node.ForeColor = containsSound
                    ? AppColors.Primary
                    : filesTreeView.ForeColor;

                foreach (TreeNode child in node.Nodes)
                {
                    UpdateNodeColor(child);
                }
            }
        }

        private void UpdateParentColors(TreeNode node)
        {
            TreeNode parent = node.Parent;

            while (parent != null)
            {
                if (parent.Tag is string path && Directory.Exists(path))
                {
                    string relativePath = path
                        .Substring(SOURCES_PATH.Length)
                        .TrimStart(Path.DirectorySeparatorChar)
                        .Replace(Path.DirectorySeparatorChar, '\\');

                    bool containsSound = currentSoundpack.Files.Any(soundpackFile =>
                        soundpackFile.FilePath.StartsWith(relativePath + "\\",
                            StringComparison.OrdinalIgnoreCase));

                    parent.ForeColor = containsSound
                        ? AppColors.Primary
                        : filesTreeView.ForeColor;
                }

                parent = parent.Parent;
            }
        }


        public void PopulateSoundpacks()
        {
            soundpacks = new BindingList<Soundpack>(soundpackService.GetSoundpacks(SOUNDPACK_FOLDER_PATH));
            soundpackNames = new BindingList<string>(soundpacks.Select(sp => sp.Name).ToList());

            packSelect.DataSource = soundpackNames;
        }

        private void AddDirectoryNode(TreeNodeCollection nodes, string directory)
        {
            TreeNode node = nodes.Add(Path.GetFileName(directory));

            // Store the actual directory path.
            node.Tag = directory;

            // Dummy child makes the folder expandable.
            node.Nodes.Add(new TreeNode("Loading..."));
        }

        private void AddFileNode(TreeNodeCollection nodes, string file)
        {
            string name = Path.GetFileNameWithoutExtension(file);

            TreeNode node = nodes.Add(name);

            // Store the actual file path.
            node.Tag = file;
        }

        private void filesTreeView_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            TreeNode node = e.Node;

            if (!(node.Tag is string path) || !Directory.Exists(path))
                return;

            if (node.Nodes.Count != 1 ||
                node.Nodes[0].Text != "Loading...")
                return;

            filesTreeView.Tree.BeginUpdate();

            try
            {
                node.Nodes.Clear();

                foreach (string directory in fileBrowserService.GetDirectories(path))
                {
                    AddDirectoryNode(node.Nodes, directory);
                }

                foreach (string file in fileBrowserService.GetFiles(path, "*.mp3"))
                {
                    AddFileNode(node.Nodes, file);
                }

                // Highlight parent and all newly loaded children.
                UpdateNodeColor(node);
            }
            finally
            {
                filesTreeView.Tree.EndUpdate();
            }
        }

        public void PopulateFiles()
        {
            filesTreeView.Tree.BeginUpdate();

            List <string> directories = fileBrowserService.GetDirectories(SOURCES_PATH);

            filesTreeViewInfoLabel.Visible = directories.Count == 0;

            try
            {
                filesTreeView.Nodes.Clear();

                // Add only top-level directories.
                foreach (string directory in directories)
                {
                    if (!excludedDirectories.Contains(Path.GetFileName(directory)))
                    {
                        AddDirectoryNode(filesTreeView.Nodes, directory);
                    }
                }

                // Add MP3 files directly inside the root directory.
                foreach (string file in fileBrowserService.GetFiles(SOURCES_PATH, "*.mp3"))
                {
                    AddFileNode(filesTreeView.Nodes, file);
                }

                if(filesTreeView.Nodes.Count == 1 && filesTreeView.Nodes[0].Nodes.Count > 0)
                {
                    filesTreeView.Nodes[0].Expand();
                }
            }
            finally
            {
                filesTreeView.Tree.EndUpdate();
            }
        }

        private void filesTreeView_AfterSelect(object sender, TreeViewEventArgs e)
        {
            TreeNode selectedNode = e.Node;

            currentFilePath = null;
            originalAudioPlayer.AudioFilePath = null;
            customAudioPlayer.AudioFilePath = null;
            originalAudioPlayer.AudioFilePath = null;
            effectsRack.CurrentEffect = null;

            isLoopedSwitch.Checked = false;

            recordButton.Enabled = false;
            deleteSelectedButton.Enabled = false;
            isLoopedSwitch.Enabled = false;
            effectsRack.Enabled = false;
            chooseFileButton.Enabled = false;

            effectsRack.ClearEffects();
            effectsRack.ClearControls();

            AudioEffectService.Instance.CurrentFilePath = null;

            if (selectedNode != null && selectedNode.Nodes.Count == 0)
            {
                currentFilePath = selectedNode.FullPath;
                string filePath = Path.GetFullPath(Path.Combine(SOURCES_PATH, $"{selectedNode.FullPath}.mp3"));

                if (!File.Exists(filePath))
                {
                    MessageBox.Show($"File not found: {filePath}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return;
                }

                recordButton.Enabled = true;
                chooseFileButton.Enabled = true;

                originalAudioPlayer.AudioFilePath = filePath;

                SoundpackFile soundpackFile = currentSoundpack.Files.FirstOrDefault(spf =>
                    string.Equals(spf.FilePath, selectedNode.FullPath, StringComparison.OrdinalIgnoreCase));

                if (soundpackFile != null)
                {
                    string customFilePath = Path.GetFullPath(Path.Combine(SOUNDPACK_FOLDER_PATH, packSelect.SelectedValue.ToString(), $"{selectedNode.FullPath}.wav"));

                    if (!File.Exists(customFilePath))
                    {
                        MessageBox.Show($"Custom file not found: {customFilePath}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    SetCurrentFile(customFilePath);

                    effectsRack.LoadEffects();

                    AudioEffectsFileConfig fileConfig = AudioEffectService.Instance.GetCurrentFileConfig();

                    if (fileConfig != null)
                    {
                        if (fileConfig.TrimStart.Milliseconds > 0 || fileConfig.TrimEnd.Milliseconds > 0)
                        {
                            customAudioPlayer.SetTrimRange(fileConfig.TrimStart, fileConfig.TrimEnd);
                        }
                    }

                    effectsRack.PresetComboBox.SelectedItem = !string.IsNullOrEmpty(fileConfig?.PresetName) ? fileConfig.PresetName : "None";

                    isUpdatingIsLoopedSwitch = true;
                    isLoopedSwitch.Checked = soundpackFile.IsLooped;
                    isUpdatingIsLoopedSwitch = false;

                    customAudioPlayer.AudioFilePath = customFilePath;
                    
                    if(ConfigManager.Instance.Config.AutoPlayAudio)
                    {
                        customAudioPlayer.Play();
                    }
                }
                else
                {
                    if (ConfigManager.Instance.Config.AutoPlayAudio)
                    {
                        originalAudioPlayer.Play();
                    }
                }
            }
        }

        private async void installButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ConfigManager.Instance.Config.GameFolderPath))
            {
                MessageBox.Show("Set game folder first");

                return;
            }

            using (ProcessOutputDialog dialog = new ProcessOutputDialog())
            {
                var closed = new TaskCompletionSource<bool>();

                dialog.FormClosed += (s, args) => closed.TrySetResult(true);

                dialog.Show(this);

                if (await installationService.InstallVPK(packSelect.SelectedValue.ToString(), dialog))
                {
                    dialog.AppendOutput("Installation finished successfully.");
                }
                else
                {
                    dialog.AppendOutput("Installation failed.");
                }

                await closed.Task;
            }
        }
        
        private void gainSlider_ValueChanged(object sender, EventArgs e)
        {
            ConfigManager.Instance.Config.Gain = gainSlider.Value;

            ConfigManager.Instance.Save();
        }

        public void ToggleRecording()
        {
            recordButton.PerformClick();
        }

        public async Task<bool> PrepareForClosingAsync()
        {
            if (!allowClose && audioRecordingService.IsRecording)
            {
                if (!closingInProgress)
                {
                    closingInProgress = true;
                    await CloseAfterRecordingStopsAsync();
                }

                return false;
            }

            filesTreeView.Tree.BeginUpdate();

            try
            {
                filesTreeView.Nodes.Clear();
            }
            finally
            {
                filesTreeView.Tree.EndUpdate();
            }

            originalAudioPlayer.StopAndDisposePlayback();
            customAudioPlayer.StopAndDisposePlayback();

            originalAudioPlayer.AudioFilePath = null;
            customAudioPlayer.AudioFilePath = null;

            return true;
        }

        private async Task CloseAfterRecordingStopsAsync()
        {
            try
            {
                await audioRecordingService.WaitForRecordingToStopAsync();

                allowClose = true;
            }
            finally
            {
                closingInProgress = false;
            }
        }

        private void deleteSelectedButton_Click(object sender, EventArgs e)
        {
            DeleteSelected();
        }

        public void DeleteSelected()
        {
            // Kinda ass but works
            if (!deleteSelectedButton.Enabled)
            {
                return;
            }

            customAudioPlayer.StopAndDisposePlayback();

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this audio file? This action cannot be undone.",
                "Confirm deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
                return;

            customAudioPlayer.AudioFilePath = null;

            soundpackService.DeleteSoundpackFile(packSelect.SelectedValue.ToString(), $"{filesTreeView.SelectedNode.FullPath}.wav");

            currentSoundpack.Files.Remove(currentSoundpack.Files.FirstOrDefault(f => string.Equals(f.FilePath, filesTreeView.SelectedNode.FullPath, StringComparison.OrdinalIgnoreCase)));
            UpdateNodeColors();
            UpdateParentColors(filesTreeView.SelectedNode.Parent);
        }

        private void isLoopedSwitch_CheckedChanged(object sender, EventArgs e)
        {
            if(isUpdatingIsLoopedSwitch)
            {
                return;
            }

            if (filesTreeView.SelectedNode != null)
            {
                SoundpackFile soundpackFile = currentSoundpack.Files.FirstOrDefault(spf =>
                    string.Equals(spf.FilePath, filesTreeView.SelectedNode.FullPath, StringComparison.OrdinalIgnoreCase));

                if (soundpackFile != null)
                {
                    soundpackFile.IsLooped = isLoopedSwitch.Checked;

                    float duration = audioRecordingService.GetAudioDuration(
                        Path.Combine(currentSoundpack.FolderPath, soundpackFile.FilePath + ".wav"));

                    AudioEffectsFileConfig fileConfig = AudioEffectService.Instance.GetCurrentFileConfig();

                    if (fileConfig != null)
                    {
                        TimeSpan trimStart = fileConfig.TrimStart != null ? fileConfig.TrimStart : TimeSpan.Zero;
                        TimeSpan trimEnd = fileConfig.TrimEnd != null ? fileConfig.TrimEnd : TimeSpan.Zero;

                        if (trimEnd == TimeSpan.Zero)
                            trimEnd = TimeSpan.FromSeconds(duration);

                        duration = (float)Math.Max(0, (trimEnd - trimStart).TotalSeconds);
                    }

                    soundpackService.UpdateLoopedState(
                        currentSoundpack,
                        soundpackFile,
                        packSelect.SelectedValue.ToString(),
                        isLoopedSwitch.Checked,
                        duration);
                }
            }
        }

        private void SetCurrentFile(string filePath)
        {
            deleteSelectedButton.Enabled = true;

            isUpdatingIsLoopedSwitch = true;
            isLoopedSwitch.Enabled = true;
            isUpdatingIsLoopedSwitch = false;

            effectsRack.Enabled = true;

            customAudioPlayer.AudioFilePath = filePath;

            AudioEffectService.Instance.CurrentFilePath = filePath;
        }

        private void chooseFileButton_Click(object sender, EventArgs e)
        {
            string filePath = PromptHelper.BrowseForFile(
                null,
                "Audio files (*.mp3;*.wav)|*.mp3;*.wav",
                "Select Audio File"
            );

            if (string.IsNullOrEmpty(filePath))
            {
                return;
            }

            string targetFilePath = Path.Combine(
                currentSoundpack.FolderPath,
                Path.ChangeExtension(currentFilePath, ".wav")
            );

            customAudioPlayer.StopAndDisposePlayback();
            customAudioPlayer.AudioFilePath = null;

            try
            {
                Directory.CreateDirectory(
                    Path.GetDirectoryName(targetFilePath)
                );

                string extension = Path.GetExtension(filePath).ToLowerInvariant();

                switch (extension)
                {
                    case ".wav":
                        File.Copy(filePath, targetFilePath, true);
                        break;

                    case ".mp3":
                        using (var reader = new MediaFoundationReader(filePath))
                        {
                            WaveFileWriter.CreateWaveFile(
                                targetFilePath,
                                reader
                            );
                        }
                        break;

                    default:
                        MessageBox.Show("Unsupported audio format.");
                        return;
                }

                AudioEffectService.Instance.ResetCurrentTrimSpan();

                currentSoundpack.LoadSoundpackFiles();

                UpdateNodeColors();

                SetCurrentFile(targetFilePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to import audio file:\n{ex.Message}",
                    "Import Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
