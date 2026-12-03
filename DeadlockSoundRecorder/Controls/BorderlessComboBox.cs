
using System;
using System.Drawing;
using System.Windows.Forms;

namespace DeadlockSoundRecorder.Controls
{
    public class BorderlessComboBox : ComboBox
    {
        private const int WM_PAINT = 0x000F;

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;

                cp.Style &= ~0x00800000;
                cp.ExStyle &= ~0x00000200;

                return cp;
            }
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            if (m.Msg == WM_PAINT && IsHandleCreated)
            {
                using (Graphics g = Graphics.FromHwnd(Handle))
                using (SolidBrush brush = new SolidBrush(BackColor))
                {
                    // Cover the native border
                    g.FillRectangle(brush, 0, 0, Width, 1);
                    g.FillRectangle(brush, 0, Height - 1, Width, 1);
                    g.FillRectangle(brush, 0, 0, 1, Height);
                    g.FillRectangle(brush, Width - 1, 0, 1, Height);
                }
            }
        }
    }
}
