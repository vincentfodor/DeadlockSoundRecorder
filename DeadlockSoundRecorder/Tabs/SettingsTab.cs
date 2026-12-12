using DeadlockSoundRecorder.Helpers;
using DeadlockSoundRecorder.Services;
using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeadlockSoundRecorder.Tabs
{
    public partial class SettingsTab : UserControl
    {
        private InstallationService installationService = new InstallationService();

        private string gameInfoFilePath = Path.Combine(ConfigManager.Instance.Config.GameFolderPath, "game", "citadel", "gameinfo.gi");
        private string vpkPath = Path.Combine(ConfigManager.Instance.Config.GameFolderPath, "game", "citadel", "pak01_dir.vpk");

        private MainForm mainForm;

        public SettingsTab(MainForm mainForm)
        {
            InitializeComponent();

            LoadSettings();

            patchGameInfoButton.Enabled = File.Exists(gameInfoFilePath);
            decompileButton.Enabled = File.Exists(vpkPath);
            openGameFolderButton.Enabled = Directory.Exists(gameFolderTextBox.Text);

            microphoneSelect.SelectedValueChanged += MicrophoneSelect_SelectedValueChanged;
            autoPlaySwitch.CheckedChanged += AutoPlaySwitch_CheckedChanged;

            this.mainForm = mainForm;
        }

        private void AutoPlaySwitch_CheckedChanged(object sender, EventArgs e)
        {
            ConfigManager.Instance.Config.AutoPlayAudio = autoPlaySwitch.Checked;
            ConfigManager.Instance.Save();
        }

        private void MicrophoneSelect_SelectedValueChanged(object sender, EventArgs e)
        {
            ConfigManager.Instance.Config.MicrophoneDeviceIndex = microphoneSelect.SelectedIndex;
            ConfigManager.Instance.Save();
        }

        private void gameFolderBrowseButton_Click(object sender, EventArgs e)
        {
            gameFolderTextBox.Text = PromptHelper.BrowseForFolder(gameFolderTextBox.Text);

            ConfigManager.Instance.Config.GameFolderPath = gameFolderTextBox.Text;
            ConfigManager.Instance.Save();

            gameInfoFilePath = Path.Combine(gameFolderTextBox.Text, "game", "citadel", "gameinfo.gi");
            vpkPath = Path.Combine(gameFolderTextBox.Text, "game", "citadel", "pak01_dir.vpk");

            decompileButton.Enabled = File.Exists(vpkPath);
            patchGameInfoButton.Enabled = File.Exists(gameInfoFilePath);
            openGameFolderButton.Enabled = Directory.Exists(gameFolderTextBox.Text);
        }

        private void csdkFolderBrowseButton_Click(object sender, EventArgs e)
        {
            csdkFolderTextBox.Text = PromptHelper.BrowseForFolder(csdkFolderTextBox.Text);

            ConfigManager.Instance.Config.CSDKFolderPath = csdkFolderTextBox.Text;
            ConfigManager.Instance.Save();

            mainForm.editorTab.PopulateSoundpacks();
        }

        private void vpkEditBrowseButton_Click(object sender, EventArgs e)
        {
            vpkEditTextBox.Text = PromptHelper.BrowseForFile(vpkEditTextBox.Text, "Executable files (*.exe)|*.exe", "Select VPK Edit");

            ConfigManager.Instance.Config.VPKEditPath = vpkEditTextBox.Text;
            ConfigManager.Instance.Save();
        }

        private void source2viewerBrowseButton_Click(object sender, EventArgs e)
        {
            source2viewerTextBox.Text = PromptHelper.BrowseForFile(source2viewerTextBox.Text, "Executable files (*.exe)|*.exe", "Select Source 2 Viewer");

            ConfigManager.Instance.Config.Source2ViewerPath = source2viewerTextBox.Text;
            ConfigManager.Instance.Save();
        }

        private void LoadSettings()
        {
            for (int i = 0; i < WaveIn.DeviceCount; i++)
            {
                var device = WaveIn.GetCapabilities(i);

                microphoneSelect.Items.Add(device.ProductName);
            }

            gameFolderTextBox.Text = ConfigManager.Instance.Config.GameFolderPath;
            vpkEditTextBox.Text = ConfigManager.Instance.Config.VPKEditPath;
            source2viewerTextBox.Text = ConfigManager.Instance.Config.Source2ViewerPath;
            csdkFolderTextBox.Text = ConfigManager.Instance.Config.CSDKFolderPath;
            microphoneSelect.SelectedIndex = ConfigManager.Instance.Config.MicrophoneDeviceIndex;
            autoPlaySwitch.Checked = ConfigManager.Instance.Config.AutoPlayAudio;
        }

        private async void decompileButton_Click(object sender, EventArgs e)
        {
            using (ProcessOutputDialog dialog = new ProcessOutputDialog())
            {
                dialog.Show(this);

                if (await installationService.Decompile(dialog))
                {
                    mainForm.editorTab.PopulateFiles();

                    MessageBox.Show("Decompilation completed successfully!");
                }
                else
                {
                    MessageBox.Show("Decompilation failed. Check the output for details.");
                }
            }
        }

        private void patchGameInfoButton_Click(object sender, EventArgs e)
        {
            if (!File.Exists(gameInfoFilePath))
            {
                MessageBox.Show("Game info file not found!");

                return;
            }

            try
            {
                string content = File.ReadAllText(gameInfoFilePath);

                // Check whether the addons path already exists.
                if (content.Contains("Game citadel/addons"))
                {
                    MessageBox.Show("The gameinfo.gi is already patched!");
                    return;
                }

                // Find the SearchPaths section.
                string searchPathsMarker = "SearchPaths";

                int searchPathsIndex = content.IndexOf(
                    searchPathsMarker,
                    StringComparison.OrdinalIgnoreCase
                );

                if (searchPathsIndex == -1)
                {
                    MessageBox.Show("SearchPaths section was not found!");
                    return;
                }

                int openingBrace = content.IndexOf('{', searchPathsIndex);

                if (openingBrace == -1)
                {
                    MessageBox.Show("Invalid SearchPaths configuration!");
                    return;
                }

                if(content.IndexOf("citadel/addons", openingBrace) != -1)
                {
                    MessageBox.Show("The gameinfo.gi is already patched!");
                    return;
                }

                string insertion =
                    "\r\n\t\t\tGame\t\t\tcitadel/addons" +
                    "\r\n\t\t\tMod\t\t\tcitadel" +
                    "\r\n\t\t\tWrite\t\t\tcitadel" +
                    "\r\n\t\t\tMod\t\t\tcore" +
                    "\r\n\t\t\tWrite\t\t\tcore";

                content = content.Insert(openingBrace + 1, insertion);

                // Save the modified file.
                File.WriteAllText(gameInfoFilePath, content);

                MessageBox.Show("gameinfo.gi successfully patched!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to patch gameinfo.gi:\n" + ex.Message
                );
            }
        }

        private void openGameFolderButton_Click(object sender, EventArgs e)
        {
            if (Directory.Exists(gameFolderTextBox.Text))
            {
                System.Diagnostics.Process.Start("explorer.exe", gameFolderTextBox.Text);
            }
            else
            {
                MessageBox.Show("Game folder does not exist!");
            }
        }
    }
}
