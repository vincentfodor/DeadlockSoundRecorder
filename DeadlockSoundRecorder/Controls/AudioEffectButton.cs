using DeadlockSoundRecorder.Models;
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
        private float _leftIconOpacity = 0.4f;
        private float _rightIconOpacity = 0.4f;
        private Point _dragStartPoint;
        private bool _dragging;

        public AudioEffectConfig EffectConfig { get; set; }

        public EventHandler OnDelete;
        public EventHandler OnClick;

        public AudioEffectButton(AudioEffectConfig effectConfig)
        {
            EffectConfig = effectConfig;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Padding = new Padding(32, 4, 32, 4);
            Margin = new Padding(0);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Bitmap gripVerticalSolid = Properties.Resources.gripVerticalSolidWhite;
            Bitmap xmarkSolid = Properties.Resources.xmarkSolidWhite;

            if(Variant == ButtonVariant.Primary)
            {
                gripVerticalSolid = Properties.Resources.gripVerticalSolidBlack;
                xmarkSolid = Properties.Resources.xmarkSolidBlack;
            }

            DrawIcon(e.Graphics, gripVerticalSolid, GetIconBounds(true), _leftIconOpacity);
            DrawIcon(e.Graphics, xmarkSolid, GetIconBounds(false), _rightIconOpacity);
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


        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (e.Button == MouseButtons.Left &&
                GetIconBounds(true).Contains(e.Location))
            {
                _dragStartPoint = e.Location;
                _dragging = true;
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            _leftIconOpacity = GetIconBounds(true).Contains(e.Location) ? 0.7f : 0.3f;
            _rightIconOpacity = GetIconBounds(false).Contains(e.Location) ? 0.7f : 0.3f;

            Invalidate();

            if (!_dragging || e.Button != MouseButtons.Left)
                return;

            Size dragSize = SystemInformation.DragSize;

            Rectangle dragRectangle = new Rectangle(
                _dragStartPoint.X - dragSize.Width / 2,
                _dragStartPoint.Y - dragSize.Height / 2,
                dragSize.Width,
                dragSize.Height
            );

            if (dragRectangle.Contains(e.Location))
                return;

            _dragging = false;

            DoDragDrop(this, DragDropEffects.Move);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _dragging = false;
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            if (GetIconBounds(true).Contains(e.Location))
                return;

            if (e.Button == MouseButtons.Left &&
                GetIconBounds(false).Contains(e.Location))
            {
                OnDelete?.Invoke(this, EventArgs.Empty);
                return;
            }

            OnClick?.Invoke(this, EventArgs.Empty);

            base.OnMouseClick(e);
        }


        private Rectangle GetIconBounds(bool isLeftIcon)
        {
            int x = isLeftIcon ? 10 : ClientSize.Width - _iconSize - 10;
            int y = (ClientSize.Height - _iconSize) / 2;

            return new Rectangle(x, y, _iconSize, _iconSize);
        }
    }
}
