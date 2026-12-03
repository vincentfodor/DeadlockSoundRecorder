
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DeadlockSoundRecorder.Controls
{
    [DefaultEvent("CheckedChanged")]
    public class CustomSwitch : Control
    {
        private bool isChecked;
        private bool isHovered;

        private float knobPosition;

        private readonly Timer animationTimer;

        public CustomSwitch()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true
            );

            DoubleBuffered = true;

            Size = new Size(160, 26);
            Cursor = Cursors.Hand;
            BackColor = Color.Transparent;

            knobPosition = 0;

            animationTimer = new Timer
            {
                Interval = 10
            };

            animationTimer.Tick += AnimationTimer_Tick;
        }

        [Category("Behavior")]
        [Description("Gets or sets whether the switch is checked.")]
        [DefaultValue(false)]
        public bool Checked
        {
            get => isChecked;
            set
            {
                if (isChecked == value)
                    return;

                isChecked = value;

                animationTimer.Start();

                OnCheckedChanged(EventArgs.Empty);
            }
        }

        [Category("Appearance")]
        public Color OnColor { get; set; } = AppColors.Primary;

        [Category("Appearance")]
        public Color OffColor { get; set; } = AppColors.BackgroundSecondary;

        [Category("Appearance")]
        public Color KnobColor { get; set; } = Color.White;

        [Category("Appearance")]
        public Color HoverColor { get; set; } = AppColors.BackgroundTertiary;

        private string text = string.Empty;

        [Category("Appearance")]
        [Description("The text displayed next to the switch.")]
        [DefaultValue("")]
        public override string Text
        {
            get => text;
            set
            {
                if (text == value)
                    return;

                text = value;
                Invalidate();
            }
        }

        public event EventHandler CheckedChanged;

        protected virtual void OnCheckedChanged(EventArgs e)
        {
            CheckedChanged?.Invoke(this, e);
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            float target = isChecked ? 1f : 0f;

            if (Math.Abs(knobPosition - target) < 0.05f)
            {
                knobPosition = target;
                animationTimer.Stop();
            }
            else
            {
                knobPosition += (target - knobPosition) * 0.25f;
            }

            Invalidate();
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);

            if (Enabled && e.Button == MouseButtons.Left)
                Checked = !Checked;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);

            if (Enabled)
            {
                isHovered = true;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);

            isHovered = false;
            Invalidate();
        }


        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int trackHeight = Math.Min(Height - 4, 22);
            int trackWidth = Math.Min(Width - 4, 42);

            int trackX = 2;
            int trackY = (Height - trackHeight) / 2;

            Rectangle trackRect = new Rectangle(
                trackX,
                trackY,
                trackWidth,
                trackHeight
            );

            Color trackColor = isChecked ? OnColor : OffColor;

            if (!Enabled)
                trackColor = Color.FromArgb(65, trackColor);
            else if (isHovered && !isChecked)
                trackColor = HoverColor;

            Color knobColor = Enabled
                ? KnobColor
                : AppColors.TextTertiary;

            using (GraphicsPath path = CreateRoundedRectangle(
                trackRect, trackHeight / 2))
            using (SolidBrush brush = new SolidBrush(trackColor))
            {
                e.Graphics.FillPath(brush, path);
            }

            // Draw knob
            int knobSize = trackHeight - 4;

            float minX = trackX + 2;
            float maxX = trackX + trackWidth - knobSize - 2;

            float knobX = minX + (maxX - minX) * knobPosition;
            float knobY = trackY + 2;

            RectangleF knobRect = new RectangleF(
                knobX,
                knobY,
                knobSize,
                knobSize
            );

            using (SolidBrush brush = new SolidBrush(knobColor))
            {
                e.Graphics.FillEllipse(brush, knobRect);
            }

            // Draw label
            if (!string.IsNullOrEmpty(Text))
            {
                Color textColor = Enabled
                    ? ForeColor
                    : AppColors.TextTertiary;

                using (SolidBrush brush = new SolidBrush(textColor))
                {
                    Rectangle textRect = new Rectangle(
                        trackWidth + 12,
                        0,
                        Width - trackWidth - 12,
                        Height
                    );

                    TextRenderer.DrawText(
                        e.Graphics,
                        Text,
                        Font,
                        textRect,
                        textColor,
                        TextFormatFlags.VerticalCenter |
                        TextFormatFlags.Left |
                        TextFormatFlags.EndEllipsis
                    );
                }
            }
        }

        private GraphicsPath CreateRoundedRectangle(
            Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90);
            path.AddArc(
                rect.Right - radius * 2,
                rect.Y,
                radius * 2,
                radius * 2,
                270,
                90
            );

            path.AddArc(
                rect.Right - radius * 2,
                rect.Bottom - radius * 2,
                radius * 2,
                radius * 2,
                0,
                90
            );

            path.AddArc(
                rect.X,
                rect.Bottom - radius * 2,
                radius * 2,
                radius * 2,
                90,
                90
            );

            path.CloseFigure();

            return path;
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);

            isHovered = false;
            Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                animationTimer.Dispose();

            base.Dispose(disposing);
        }
    }
}
