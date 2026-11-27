using DeadlockSoundRecorder.Models;
using DeadlockSoundRecorder.Services;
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
        private bool isUpdatingIsLoopedCheckBox = false;

        private String SOURCES_PATH = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sources");
        private String SOUNDPACK_FOLDER_PATH = Path.Combine(ConfigManager.Instance.Config.CSDKFolderPath, "content", "citadel_addons");

        private string currentFilePath = null;
        private Soundpack currentSoundpack = null;

        public BindingList<string> files = new BindingList<string>();
        public BindingList<Soundpack> soundpacks = new BindingList<Soundpack>();
        public BindingList<string> soundpackNames = new BindingList<string>();

        private readonly AudioRecordingService audioRecordingService = new AudioRecordingService();
        private readonly SoundpackService soundpackService = new SoundpackService();
        private readonly FileBrowserService fileBrowserService = new FileBrowserService();
        private readonly InstallationService installationService = new InstallationService();

        public EditorTab()
        {
            InitializeComponent();

            originalMediaPlayer.settings.autoStart = false;
            customMediaPlayer.settings.autoStart = false;

            filesTreeView.AfterSelect += filesTreeView_AfterSelect;
            packSelect.SelectedValueChanged += PackSelect_SelectedValueChanged;
            recordButton.Click += RecordButton_Click;
            filesTreeView.BeforeExpand += filesTreeView_BeforeExpand;
            customMediaPlayer.OpenStateChange += customMediaPlayer_OpenStateChange;
            gainTrackBar.Scroll += gainTrackBar_Scroll;

            gainTrackBar.Value = ConfigManager.Instance.Config.Gain;

            PopulateSoundpacks();
            PopulateFiles();

            UpdateNodeColors();
        }

        private void RecordButton_Click(object sender, EventArgs e)
        {
            string filePath = Path.Combine(
                SOUNDPACK_FOLDER_PATH,
                packSelect.SelectedValue.ToString(),
                $"{currentFilePath}.wav"
            );

            customMediaPlayer.Ctlcontrols.stop();
            customMediaPlayer.URL = null;

            originalMediaPlayer.Ctlcontrols.stop();
            originalMediaPlayer.URL = null;

            audioRecordingService.StartRecording(
                filePath,
                ConfigManager.Instance.Config.MicrophoneDeviceIndex,
                gainTrackBar.Value
            );

            recordButton.Text = "Stop [F5]";

            recordButton.Click -= RecordButton_Click;
            recordButton.Click += RecordButton_ClickStop;
        }

        private async void RecordButton_ClickStop(object sender, EventArgs e)
        {
            recordButton.Click -= RecordButton_ClickStop;
            recordButton.Text = "Stopping...";
            recordButton.Enabled = false;

            try
            {
                await audioRecordingService.StopRecordingAsync();

                currentSoundpack.LoadSoundpackFiles();

                UpdateNodeColors();

                deleteSelectedButton.Enabled = true;

                isUpdatingIsLoopedCheckBox = true;
                isLoopedCheckBox.Enabled = true;
                isUpdatingIsLoopedCheckBox = false;

                customMediaPlayer.URL = Path.Combine(
                    SOUNDPACK_FOLDER_PATH,
                    packSelect.SelectedValue.ToString(),
                    $"{currentFilePath}.wav"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Recording error");
            }
            finally
            {
                recordButton.Text = "Record [F5]";
                recordButton.Enabled = true;
                recordButton.Click += RecordButton_Click;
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

            UpdateNodeColors();
        }

        private void CreatePackButton_Click(object sender, EventArgs e)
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

            string relativePath = path
                .Substring(SOURCES_PATH.Length)
                .TrimStart(Path.DirectorySeparatorChar)
                .Replace(Path.DirectorySeparatorChar, '\\');

            if (File.Exists(path))
            {
                relativePath = Path.ChangeExtension(relativePath, null);

                node.ForeColor = currentSoundpack.Files.Any(soundpackFile =>
                    string.Equals(Path.ChangeExtension(soundpackFile.FilePath, null), relativePath, StringComparison.OrdinalIgnoreCase))
                        ? Color.Green
                        : filesTreeView.ForeColor;

                return;
            }

            if (Directory.Exists(path))
            {
                bool containsSound = currentSoundpack.Files.Any(soundpackFile =>
                    soundpackFile.FilePath.StartsWith(relativePath + "\\", StringComparison.OrdinalIgnoreCase));

                node.ForeColor = containsSound
                    ? Color.Green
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
                        ? Color.Green
                        : filesTreeView.ForeColor;
                }

                parent = parent.Parent;
            }
        }


        private void PopulateSoundpacks()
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

            filesTreeView.BeginUpdate();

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
                filesTreeView.EndUpdate();
            }
        }

        private void PopulateFiles()
        {
            filesTreeView.BeginUpdate();

            try
            {
                filesTreeView.Nodes.Clear();

                // Add only top-level directories.
                foreach (string directory in fileBrowserService.GetDirectories(SOURCES_PATH))
                {
                    AddDirectoryNode(filesTreeView.Nodes, directory);
                }

                // Add MP3 files directly inside the root directory.
                foreach (string file in fileBrowserService.GetFiles(SOURCES_PATH, "*.mp3"))
                {
                    AddFileNode(filesTreeView.Nodes, file);
                }
            }
            finally
            {
                filesTreeView.EndUpdate();
            }
        }

        private void filesTreeView_AfterSelect(object sender, TreeViewEventArgs e)
        {
            TreeNode selectedNode = e.Node;

            currentFilePath = null;
            originalMediaPlayer.URL = null;
            customMediaPlayer.URL = null;

            isLoopedCheckBox.Checked = false;

            recordButton.Enabled = false;
            deleteSelectedButton.Enabled = false;
            isLoopedCheckBox.Enabled = false;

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

                originalMediaPlayer.URL = filePath;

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

                    deleteSelectedButton.Enabled = true;
                    isLoopedCheckBox.Enabled = true;

                    isUpdatingIsLoopedCheckBox = true;
                    isLoopedCheckBox.Checked = soundpackFile.IsLooped;
                    isUpdatingIsLoopedCheckBox = false;

                    customMediaPlayer.URL = customFilePath;
                    customMediaPlayer.Ctlcontrols.play();
                }
                else
                {
                    originalMediaPlayer.Ctlcontrols.play();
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
        
        private void gainTrackBar_Scroll(object sender, EventArgs e)
        {
            ConfigManager.Instance.Config.Gain = gainTrackBar.Value;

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

            filesTreeView.BeginUpdate();

            try
            {
                filesTreeView.Nodes.Clear();
            }
            finally
            {
                filesTreeView.EndUpdate();
            }

            originalMediaPlayer.Ctlcontrols.stop();
            customMediaPlayer.Ctlcontrols.stop();

            originalMediaPlayer.URL = "";
            customMediaPlayer.URL = "";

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
            customMediaPlayer.Ctlcontrols.stop();
            customMediaPlayer.URL = "";

            soundpackService.DeleteSoundpackFile(packSelect.SelectedValue.ToString(), $"{filesTreeView.SelectedNode.FullPath}.wav");

            currentSoundpack.Files.Remove(currentSoundpack.Files.FirstOrDefault(f => string.Equals(f.FilePath, filesTreeView.SelectedNode.FullPath, StringComparison.OrdinalIgnoreCase)));
            UpdateNodeColors();
            UpdateParentColors(filesTreeView.SelectedNode.Parent);
        }

        private void isLoopedCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if(isUpdatingIsLoopedCheckBox)
            {
                return;
            }

            if (filesTreeView.SelectedNode != null)
            {
                SoundpackFile soundpackFile = currentSoundpack.Files.FirstOrDefault(spf =>
                    string.Equals(spf.FilePath, filesTreeView.SelectedNode.FullPath, StringComparison.OrdinalIgnoreCase));

                if (soundpackFile != null)
                {
                    soundpackFile.IsLooped = isLoopedCheckBox.Checked;

                    float duration = audioRecordingService.GetAudioDuration(Path.Combine(currentSoundpack.FolderPath, soundpackFile.FilePath + ".wav"));

                    soundpackService.UpdateLoopedState(currentSoundpack, soundpackFile, packSelect.SelectedValue.ToString(), isLoopedCheckBox.Checked, duration);
                }
            }
        }

        private void customMediaPlayer_OpenStateChange(
            object sender,
            AxWMPLib._WMPOCXEvents_OpenStateChangeEvent e)
        {
            // 13 = Media opened
            if (e.newState == 13)
            {
                double duration = customMediaPlayer.currentMedia.duration;

                float durationFloat = (float)duration;

                // Do something with the duration
            }
        }
    }
}
