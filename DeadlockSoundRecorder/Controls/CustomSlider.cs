
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DeadlockSoundRecorder.Controls
{
    [DefaultEvent("ValueChanged")]
    public class CustomSlider : Control
    {
        private float minimum = 0;
        private float maximum = 100;
        private float value = 50;
        private float step = 1;

        private bool isDragging;
        private bool isHovered;

        private readonly ToolTip valueToolTip = new ToolTip
        {
            ShowAlways = true,
            InitialDelay = 0,
            ReshowDelay = 0,
            AutoPopDelay = 30000
        };

        private Point lastMousePosition;

        public CustomSlider()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.Selectable,
                true
            );

            DoubleBuffered = true;

            Size = new Size(220, 32);
            ForeColor = AppColors.TextPrimary;
            Cursor = Cursors.Hand;
            TabStop = true;
        }

        // Minimum value
        [Category("Behavior")]
        [DefaultValue(0)]
        public float Minimum
        {
            get => minimum;
            set
            {
                if (value >= maximum)
                    throw new ArgumentOutOfRangeException(nameof(value));

                minimum = value;
                Value = this.value;
                Invalidate();
            }
        }

        // Maximum value
        [Category("Behavior")]
        [DefaultValue(100)]
        public float Maximum
        {
            get => maximum;
            set
            {
                if (value <= minimum)
                    throw new ArgumentOutOfRangeException(nameof(value));

                maximum = value;
                Value = this.value;
                Invalidate();
            }
        }

        [Category("Behavior")]
        [DefaultValue(50)]
        public float Value
        {
            get => value;
            set
            {
                float newValue = minimum +
                    (float)Math.Round(
                        (value - minimum) / step,
                        MidpointRounding.AwayFromZero
                    ) * step;

                newValue = Math.Max(
                    minimum,
                    Math.Min(maximum, newValue)
                );

                if (this.value == newValue)
                    return;

                this.value = newValue;

                Invalidate();

                if ((isHovered || isDragging) && IsHandleCreated)
                    UpdateValueToolTip();

                ValueChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        [Category("Behavior")]
        [DefaultValue(1f)]
        public float Step
        {
            get => step;
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(value));

                step = value;

                Value = this.value;

                Invalidate();
            }
        }

        // Text appended to the displayed value
        [Category("Appearance")]
        [DefaultValue("")]
        public string ValueSuffix { get; set; } = "";

        // Colors
        [Category("Appearance")]
        public Color TrackColor { get; set; }
            = AppColors.BackgroundSecondary;

        [Category("Appearance")]
        public Color ProgressColor { get; set; }
            = AppColors.Primary;

        [Category("Appearance")]
        public Color ThumbColor { get; set; }
            = Color.White;

        [Category("Appearance")]
        public Color HoverColor { get; set; }
            = AppColors.Primary;

        public int TrackEndSubtract { get; set; } = 7;

        public event EventHandler ValueChanged;

        private int TrackStart => 0;

        private int TrackEnd => Width - TrackEndSubtract;

        private float ThumbRadius => 7f;

        private float TrackY => Height / 2f;

        private float GetThumbPosition()
        {
            float ratio = (float)(value - minimum) /
                          (maximum - minimum);

            return TrackStart + ThumbRadius +
                   ratio * (TrackEnd - TrackStart -
                   ThumbRadius * 2);
        }

        private void UpdateValueToolTip()
        {
            string text = value.ToString() + ValueSuffix;

            valueToolTip.Show(
                text,
                this,
                lastMousePosition.X + 12,
                lastMousePosition.Y + 18,
                30000
            );
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float centerY = TrackY;
            float radius = ThumbRadius;

            float start = TrackStart + radius;
            float end = TrackEnd - radius;

            float thumbX = GetThumbPosition();

            // Track background
            using (Pen pen = new Pen(TrackColor, 4))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;

                g.DrawLine(
                    pen,
                    start,
                    centerY,
                    end,
                    centerY
                );
            }

            // Progress
            using (Pen pen = new Pen(ProgressColor, 4))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;

                g.DrawLine(
                    pen,
                    start,
                    centerY,
                    thumbX,
                    centerY
                );
            }

            // Thumb
            Color thumbColor = Enabled
                ? (isHovered || isDragging
                    ? HoverColor
                    : ThumbColor)
                : AppColors.TextTertiary;

            using (SolidBrush brush = new SolidBrush(thumbColor))
            {
                g.FillEllipse(
                    brush,
                    thumbX - radius,
                    centerY - radius,
                    radius * 2,
                    radius * 2
                );
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (!Enabled || e.Button != MouseButtons.Left)
                return;

            Focus();

            isDragging = true;
            Capture = true;

            lastMousePosition = e.Location;

            UpdateValueFromMouse(e.X);
            UpdateValueToolTip();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            lastMousePosition = e.Location;

            if (isDragging && Enabled)
                UpdateValueFromMouse(e.X);

            if (isHovered || isDragging)
                UpdateValueToolTip();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);

            if (e.Button == MouseButtons.Left)
            {
                isDragging = false;
                Capture = false;

                if (!ClientRectangle.Contains(e.Location))
                {
                    isHovered = false;
                    valueToolTip.Hide(this);
                }

                Invalidate();
            }
        }

        private void UpdateValueFromMouse(int mouseX)
        {
            float start = TrackStart + ThumbRadius;
            float end = TrackEnd - ThumbRadius;

            float ratio = (mouseX - start) / (end - start);

            ratio = Math.Max(0f, Math.Min(1f, ratio));

            Value = minimum + ratio * (maximum - minimum);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);

            isHovered = true;
            lastMousePosition = PointToClient(Cursor.Position);

            UpdateValueToolTip();
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);

            isHovered = false;

            if (!isDragging)
                valueToolTip.Hide(this);

            Invalidate();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (!Enabled)
                return;

            switch (e.KeyCode)
            {
                case Keys.Right:
                case Keys.Up:
                    Value += Step;
                    e.Handled = true;
                    break;

                case Keys.Left:
                case Keys.Down:
                    Value -= Step;
                    e.Handled = true;
                    break;

                case Keys.Home:
                    Value = Minimum;
                    e.Handled = true;
                    break;

                case Keys.End:
                    Value = Maximum;
                    e.Handled = true;
                    break;
            }
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);

            if (!Enabled)
                return;

            Value += e.Delta > 0 ? Step : -Step;

            lastMousePosition = PointToClient(Cursor.Position);

            if (isHovered)
                UpdateValueToolTip();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);

            if (!Enabled)
                valueToolTip.Hide(this);

            Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                valueToolTip.Dispose();

            base.Dispose(disposing);
        }
    }
}
