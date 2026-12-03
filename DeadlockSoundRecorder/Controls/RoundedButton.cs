
using DeadlockSoundRecorder;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DeadlockSoundRecorder.Controls
{
    public class RoundedButton : CustomButton
    {
        [Category("Appearance")]
        public int BorderRadius { get; set; }

        public RoundedButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = AppColors.Primary;
            ForeColor = Color.White;
            ResizeRedraw = true;
            Cursor = Cursors.Hand;

            BorderRadius = Height / 2;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Image buttonImage = null;

            using (GraphicsPath path = new GraphicsPath())
            {
                int radius = Math.Min(BorderRadius, Math.Min(Width, Height) / 2);
                int diameter = radius * 2;

                path.AddArc(0, 0, diameter, diameter, 180, 90);
                path.AddArc(Width - diameter, 0, diameter, diameter, 270, 90);
                path.AddArc(Width - diameter, Height - diameter,
                    diameter, diameter, 0, 90);
                path.AddArc(0, Height - diameter,
                    diameter, diameter, 90, 90);

                path.CloseFigure();

                Region = new Region(path);

                using (SolidBrush brush = new SolidBrush(BackColor))
                    e.Graphics.FillPath(brush, path);
            }

            if (ImageList != null)
            {
                if (!string.IsNullOrEmpty(ImageKey))
                    buttonImage = ImageList.Images[ImageKey];
                else if (ImageIndex >= 0 && ImageIndex < ImageList.Images.Count)
                    buttonImage = ImageList.Images[ImageIndex];
            }

            if (buttonImage != null)
            {
                int imageX = (Width - buttonImage.Width) / 2;
                int imageY = (Height - buttonImage.Height) / 2;

                e.Graphics.DrawImage(buttonImage, imageX, imageY);
            }

            TextRenderer.DrawText(
                e.Graphics,
                Text,
                Font,
                ClientRectangle,
                ForeColor,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter
            );
        }
    }
}
