using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeadlockSoundRecorder.Controls
{
    public partial class CustomTextbox : UserControl
    {
        public override string Text { get => textBox.Text; set => textBox.Text = value; }

        public CustomTextbox()
        {
            InitializeComponent();

            panel.BackColor = AppColors.BackgroundCard;
            textBox.BackColor = AppColors.BackgroundCard;
            textBox.ForeColor = AppColors.TextPrimary;
            textBox.BorderStyle = BorderStyle.None;
        }
    }
}
