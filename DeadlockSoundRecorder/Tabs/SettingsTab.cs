using DeadlockSoundRecorder.Helpers;
using DeadlockSoundRecorder.Services;
using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeadlockSoundRecorder.Tabs
{
    public partial class SettingsTab : UserControl
    {
        private InstallationService installationService = new InstallationService();

        public SettingsTab()
        {
            InitializeComponent();

            LoadSettings();
        }

        private void gameFolderBrowseButton_Click(object sender, EventArgs e)
        {
            gameFolderTextBox.Text = PromptHelper.BrowseForFolder(gameFolderTextBox.Text);
        }

        private void csdkFolderBrowseButton_Click(object sender, EventArgs e)
        {
            csdkFolderTextBox.Text = PromptHelper.BrowseForFolder(csdkFolderTextBox.Text);
        }

        private void vpkEditBrowseButton_Click(object sender, EventArgs e)
        {
            vpkEditTextBox.Text = PromptHelper.BrowseForFile(vpkEditTextBox.Text, "Executable files (*.exe)|*.exe", "Select VPK Edit");
        }

        private void source2viewerBrowseButton_Click(object sender, EventArgs e)
        {
            source2viewerTextBox.Text = PromptHelper.BrowseForFile(source2viewerTextBox.Text, "Executable files (*.exe)|*.exe", "Select Source 2 Viewer");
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
        }

        private void settingsSaveButton_Click(object sender, EventArgs e)
        {
            var config = ConfigManager.Instance.Config;

            config.GameFolderPath = gameFolderTextBox.Text;
            config.VPKEditPath = vpkEditTextBox.Text;
            config.Source2ViewerPath = source2viewerTextBox.Text;
            config.CSDKFolderPath = csdkFolderTextBox.Text;
            config.MicrophoneDeviceIndex = microphoneSelect.SelectedIndex;

            ConfigManager.Instance.Save();

            MessageBox.Show("Settings saved!");
        }

        private async void decompileButton_Click(object sender, EventArgs e)
        {
            using (ProcessOutputDialog dialog = new ProcessOutputDialog())
            {
                dialog.Show(this);

                if (await installationService.Decompile(dialog))
                {
                    MessageBox.Show("Decompilation completed successfully!");
                }
                else
                {
                    MessageBox.Show("Decompilation failed. Check the output for details.");
                }
            }
        }
    }
}
