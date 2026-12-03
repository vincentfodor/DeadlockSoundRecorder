
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DeadlockSoundRecorder
{
    [DesignerCategory("Code")]
    public class CustomTabPage : Panel
    {
        private string _title = "New Tab";

        public CustomTabPage()
        {
            BackColor = AppColors.Background;
            Dock = DockStyle.Fill;
        }

        [Category("Appearance")]
        [Description("The text displayed on the tab button.")]
        [Browsable(true)]
        public string Title
        {
            get => _title;
            set
            {
                _title = value;
                Parent?.Invalidate();
            }
        }
    }
}
