
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DeadlockSoundRecorder
{
    public class TabButton : Button
    {
        public bool IsSelected { get; set; }

        public Color SelectedColor { get; set; } = AppColors.Primary;
        public Color InactiveBorderColor { get; set; } = Color.FromArgb(65, 65, 65);

        public TabButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;

            BackColor = AppColors.Background;
            ForeColor = AppColors.TextPrimary;

            UseVisualStyleBackColor = false;
            Cursor = Cursors.Hand;
            TextAlign = ContentAlignment.MiddleCenter;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            g.SmoothingMode = SmoothingMode.None;

            // Background
            using (SolidBrush backgroundBrush =
                new SolidBrush(AppColors.Background))
            {
                g.FillRectangle(backgroundBrush, ClientRectangle);
            }

            // Text
            Color textColor = IsSelected
                ? SelectedColor
                : AppColors.TextPrimary;

            TextRenderer.DrawText(
                g,
                Text,
                Font,
                ClientRectangle,
                textColor,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis
            );

            // Bottom border
            Color borderColor = IsSelected
                ? SelectedColor
                : InactiveBorderColor;

            int borderHeight = IsSelected ? 2 : 1;

            using (Pen borderPen = new Pen(borderColor, borderHeight))
            {
                g.DrawLine(
                    borderPen,
                    0,
                    Height - borderHeight,
                    Width,
                    Height - borderHeight
                );
            }
        }
    }
}
