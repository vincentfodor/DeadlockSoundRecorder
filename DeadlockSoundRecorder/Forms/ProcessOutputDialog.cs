using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeadlockSoundRecorder
{
    public partial class ProcessOutputDialog : Form
    {
        private readonly ConcurrentQueue<string> outputQueue = new ConcurrentQueue<string>();
        private readonly Timer outputTimer;

        private const int MAX_LINES_PER_TICK = 100;
        private const int MAX_TEXT_LENGTH = 100000;

        public ProcessOutputDialog()
        {
            InitializeComponent();

            BackColor = AppColors.Background;
            ForeColor = AppColors.TextPrimary;

            outputTextBox.BackColor = AppColors.Background;
            outputTextBox.ForeColor = AppColors.TextPrimary;

            outputTimer = new Timer();
            outputTimer.Interval = 150;
            outputTimer.Tick += OutputTimer_Tick;
            outputTimer.Start();
        }

        public event EventHandler CancelRequested;

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            CancelRequested?.Invoke(this, EventArgs.Empty);
            base.OnFormClosing(e);
        }

        public void AppendOutput(string text)
        {
            if (IsDisposed || Disposing)
                return;

            outputQueue.Enqueue(text);
        }

        private void OutputTimer_Tick(object sender, EventArgs e)
        {
            if (IsDisposed || Disposing || !IsHandleCreated ||
                outputTextBox == null || outputTextBox.IsDisposed)
            {
                outputTimer.Stop();
                return;
            }

            StringBuilder output = new StringBuilder();

            int count = 0;

            while (count < MAX_LINES_PER_TICK &&
                   outputQueue.TryDequeue(out string line))
            {
                output.AppendLine(line);
                count++;
            }

            if (output.Length == 0)
                return;

            bool wasAtBottom =
                outputTextBox.SelectionStart + outputTextBox.SelectionLength
                >= outputTextBox.TextLength - 2;

            int selectionStart = outputTextBox.SelectionStart;

            outputTextBox.AppendText(output.ToString());

            if (outputTextBox.TextLength > MAX_TEXT_LENGTH)
            {
                outputTextBox.Text = outputTextBox.Text.Substring(
                    outputTextBox.TextLength - MAX_TEXT_LENGTH);
            }

            if (wasAtBottom)
            {
                outputTextBox.SelectionStart = outputTextBox.TextLength;
                outputTextBox.ScrollToCaret();
            }
            else
            {
                outputTextBox.SelectionStart = Math.Min(
                    selectionStart, outputTextBox.TextLength);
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