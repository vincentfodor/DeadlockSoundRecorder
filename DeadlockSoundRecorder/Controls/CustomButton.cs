using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DeadlockSoundRecorder.Controls
{
    public enum ButtonVariant
    {
        Primary,
        Secondary,
        Destructive
    }

    public class CustomButton : Button
    {
        private ButtonVariant variant = ButtonVariant.Secondary;

        [Category("Appearance")]
        [Description("The visual style of the button.")]
        [DefaultValue(ButtonVariant.Secondary)]
        public ButtonVariant Variant
        {
            get => variant;
            set
            {
                if (variant == value)
                    return;

                variant = value;

                UpdateAppearance();
            }
        }

        public CustomButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;

            Padding = new Padding(4);
            Height = 30;
            Width = 120;

            UseVisualStyleBackColor = false;

            UpdateAppearance();
        }

        private void UpdateAppearance()
        {
            if(!Enabled)
            {
                BackColor = AppColors.BackgroundCardDisabled;
                ForeColor = AppColors.TextTertiary;

                Cursor = Cursors.No;

                return;
            }

            Cursor = Cursors.Hand;

            switch (Variant)
            {
                case ButtonVariant.Primary:
                    BackColor = AppColors.Primary;
                    ForeColor = Color.Black;
                    break;

                case ButtonVariant.Secondary:
                    BackColor = AppColors.BackgroundCard;
                    ForeColor = AppColors.TextPrimary;
                    break;

                case ButtonVariant.Destructive:
                    BackColor = AppColors.Destructive;
                    ForeColor = Color.White;
                    break;
            }

            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);

            UpdateAppearance();

            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (!Enabled)
            {
                TextRenderer.DrawText(
                    e.Graphics,
                    Text,
                    Font,
                    ClientRectangle,
                    AppColors.TextTertiary,
                    TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter |
                    TextFormatFlags.EndEllipsis
                );
            }
        }
    }
}