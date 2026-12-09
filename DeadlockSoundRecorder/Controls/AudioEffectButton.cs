using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace DeadlockSoundRecorder.Controls
{
    public class AudioEffectButton : CustomButton
    {
        private readonly int _iconSize = 16;
        private float _leftIconOpacity = 0.3f;
        private float _rightIconOpacity = 0.3f;

        public EventHandler OnDelete;

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            DrawIcon(e.Graphics, Properties.Resources.gripVerticalSolidWhite, GetIconBounds(true), _leftIconOpacity);
            DrawIcon(e.Graphics, Properties.Resources.xmarkSolidWhite, GetIconBounds(false), _rightIconOpacity);
        }

        private void DrawIcon(Graphics g, Bitmap image, Rectangle bounds, float opacity)
        {
            using (ImageAttributes attributes = new ImageAttributes())
            {
                ColorMatrix matrix = new ColorMatrix
                {
                    Matrix33 = opacity
                };

                attributes.SetColorMatrix(matrix);

                g.DrawImage(
                    image,
                    bounds,
                    0, 0,
                    image.Width,
                    image.Height,
                    GraphicsUnit.Pixel,
                    attributes
                );
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && GetIconBounds(false).Contains(e.Location))
            {
                OnDelete?.Invoke(this, EventArgs.Empty);

                return;
            }

            base.OnMouseClick(e);
        }
        
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseEnter(e);

            _leftIconOpacity = GetIconBounds(true).Contains(e.Location) ? 0.7f : 0.3f;
            _rightIconOpacity = GetIconBounds(false).Contains(e.Location) ? 0.7f : 0.3f;
        }

        private Rectangle GetIconBounds(bool isLeftIcon)
        {
            int x = isLeftIcon ? 10 : ClientSize.Width - _iconSize - 10;
            int y = (ClientSize.Height - _iconSize) / 2;

            return new Rectangle(x, y, _iconSize, _iconSize);
        }
    }
}
