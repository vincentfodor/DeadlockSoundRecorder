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
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeadlockSoundRecorder
{
    public partial class MainForm : Form
    {
        private bool allowMainFormClose;

        private EditorTab editorTab;
        private SettingsTab settingsTab;

        public MainForm()
        {
            InitializeComponent();

            editorTab = new EditorTab
            {
                Dock = DockStyle.Fill
            };

            settingsTab = new SettingsTab
            {
                Dock = DockStyle.Fill
            };

            editorTabPage.Controls.Add(editorTab);
            settingsTabPage.Controls.Add(settingsTab);

            this.KeyPreview = true;
            KeyDown += MainForm_KeyDown;

            FormClosing += MainForm_FormClosing;
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                editorTab.ToggleRecording();
                e.Handled = true;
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
    }
}
