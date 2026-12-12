
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace DeadlockSoundRecorder.Controls
{
    public class BorderlessComboBox : ComboBox
    {
        private const int WM_NCPAINT = 0x0085;
        private const int WM_PAINT = 0x000F;
        private const int WM_ENABLE = 0x000A;

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
            private static extern int SetWindowTheme(
            IntPtr hWnd,
            string pszSubAppName,
            string pszSubIdList
        );

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            SetWindowTheme(Handle, "", "");
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;

                // Remove the standard window border.
                cp.Style &= ~0x00800000;
                cp.ExStyle &= ~0x00000200;

                return cp;
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_NCPAINT)
            {
                m.Result = IntPtr.Zero;
                return;
            }

            base.WndProc(ref m);

            if (m.Msg == WM_ENABLE)
            {
                Invalidate();
                Update();
            }

            if (m.Msg == WM_PAINT && IsHandleCreated)
            {
                using (Graphics g = Graphics.FromHwnd(Handle))
                using (SolidBrush brush = new SolidBrush(BackColor))
                {
                    // Cover the outermost pixels where Windows
                    // may render the disabled border.
                    int border = 2;

                    g.FillRectangle(brush, 0, 0, Width, border);
                    g.FillRectangle(brush, 0, Height - border, Width, border);
                    g.FillRectangle(brush, 0, 0, border, Height);
                    g.FillRectangle(brush, Width - border, 0, border, Height);
                }
            }
        }
    }
}
