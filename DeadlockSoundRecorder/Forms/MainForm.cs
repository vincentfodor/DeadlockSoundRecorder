using DeadlockSoundRecorder.Helpers;
using DeadlockSoundRecorder.Services;
using DeadlockSoundRecorder.Tabs;
using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeadlockSoundRecorder
{
    public partial class MainForm : Form
    {
        private bool allowMainFormClose;

        public EditorTab editorTab;
        public SettingsTab settingsTab;
        public VoicesTab voicesTab;

        public MainForm()
        {
            InitializeComponent();

            BackColor = AppColors.Background;

            CustomTabPage editorTabPage = new CustomTabPage()
            {
                Title = "Editor"
            };

            CustomTabPage voicesTabPage = new CustomTabPage()
            {
                Title = "Voices"
            };

            CustomTabPage settingsTabPage = new CustomTabPage()
            {
                Title = "Settings"
            };

            editorTab = new EditorTab
            {
                Dock = DockStyle.Fill
            };

            voicesTab = new VoicesTab()
            {
                Dock = DockStyle.Fill
            };

            settingsTab = new SettingsTab(this)
            {
                Dock = DockStyle.Fill
            };

            editorTabPage.Controls.Add(editorTab);
            voicesTabPage.Controls.Add(voicesTab);
            settingsTabPage.Controls.Add(settingsTab);

            customTabs.AddTab(editorTabPage);
            customTabs.AddTab(voicesTabPage);
            customTabs.AddTab(settingsTabPage);

            this.KeyPreview = true;
            KeyDown += MainForm_KeyDown;

            FormClosing += MainForm_FormClosing;
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.F5:
                    switch (customTabs.SelectedIndex)
                    {
                        // Editor tab
                        case 0:
                            editorTab.ToggleRecording();
                            e.Handled = true;

                            break;

                        // Voices Tab
                        case 1:
                            voicesTab.ToggleRecording();
                            e.Handled = true;

                            break;
                    }

                    break;

                case Keys.Delete:
                    switch (customTabs.SelectedIndex)
                    {
                        // Editor tab
                        case 0:
                            editorTab.DeleteSelected();
                            e.Handled = true;

                            break;
                    }

                    break;

            }
        }

        private async void MainForm_FormClosing(
            object sender, FormClosingEventArgs e)
        {
            if (allowMainFormClose)
                return;

            e.Cancel = true;

            bool canClose = await editorTab.PrepareForClosingAsync();

            if (canClose)
            {
                allowMainFormClose = true;
                Close();
            }
        }

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(
            IntPtr hwnd,
            int attribute,
            ref int attributeValue,
            int attributeSize
        );

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            int darkMode = 1;

            DwmSetWindowAttribute(
                Handle,
                20, // DWMWA_USE_IMMERSIVE_DARK_MODE
                ref darkMode,
                sizeof(int)
            );
        }
    }
}
