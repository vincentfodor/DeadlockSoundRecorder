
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
        private int borderRadius;

        [Category("Appearance")]
        public int BorderRadius
        {
            get => borderRadius;
            set
            {
                borderRadius = Math.Max(0, value);
                UpdateRegion();
                Invalidate();
            }
        }

        [Category("Appearance")]
        public Size ImageSize { get; set; } = new Size(16, 16);

        public RoundedButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;

            BackColor = AppColors.Primary;
            ForeColor = Color.White;

            ResizeRedraw = true;
            Cursor = Cursors.Hand;

            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true
            );

            borderRadius = Height / 2;
            UpdateRegion();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateRegion();
        }

        private void UpdateRegion()
        {
            if (Width <= 0 || Height <= 0)
                return;

            int radius = Math.Min(
                borderRadius,
                Math.Min(Width, Height) / 2
            );

            using (GraphicsPath path = CreateRoundPath(radius))
            {
                Region oldRegion = Region;

                Region = new Region(path);

                oldRegion?.Dispose();
            }
        }

        private GraphicsPath CreateRoundPath(int radius)
        {
            GraphicsPath path = new GraphicsPath();

            if (radius <= 0)
            {
                path.AddRectangle(new Rectangle(
                    0, 0, Width, Height
                ));

                return path;
            }

            int diameter = radius * 2;

            path.AddArc(
                0, 0, diameter, diameter,
                180, 90
            );

            path.AddArc(
                Width - diameter, 0,
                diameter, diameter,
                270, 90
            );

            path.AddArc(
                Width - diameter,
                Height - diameter,
                diameter, diameter,
                0, 90
            );

            path.AddArc(
                0, Height - diameter,
                diameter, diameter,
                90, 90
            );

            path.CloseFigure();

            return path;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // Background is handled in OnPaint.
        }


        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.CompositingMode = CompositingMode.SourceOver;
            g.CompositingQuality = CompositingQuality.HighQuality;

            using (SolidBrush brush = new SolidBrush(BackColor))
            {
                g.FillRectangle(brush, ClientRectangle);
            }

            int radius = Math.Min(
                borderRadius,
                Math.Min(Width, Height) / 2
            );

            using (GraphicsPath path = CreateRoundPath(radius))
            using (SolidBrush brush = new SolidBrush(BackColor))
            {
                g.FillPath(brush, path);
            }

            if (Image != null)
            {
                int imageX = (Width - ImageSize.Width) / 2;
                int imageY = (Height - ImageSize.Height) / 2;

                g.DrawImage(
                    Image,
                    new Rectangle(
                        imageX,
                        imageY,
                        ImageSize.Width,
                        ImageSize.Height
                    )
                );
            }

            TextRenderer.DrawText(
                g,
                Text,
                Font,
                ClientRectangle,
                ForeColor,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine
            );
        }
    }
}
