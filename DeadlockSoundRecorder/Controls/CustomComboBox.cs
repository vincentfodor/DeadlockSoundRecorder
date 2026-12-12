using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeadlockSoundRecorder.Controls
{
    public partial class CustomComboBox : UserControl
    {
        public override string Text { get => comboBox.Text; set => comboBox.Text = value; }

        public object DataSource { get => comboBox.DataSource; set => comboBox.DataSource = value; }

        public object SelectedItem { get => comboBox.SelectedItem; set => comboBox.SelectedItem = value; }

        public object SelectedValue
        {
            get => comboBox.SelectedValue;
            set
            {
                if (value == null)
                {
                    comboBox.SelectedIndex = -1;
                    return;
                }

                comboBox.SelectedValue = value;
            }
        }

        public int SelectedIndex { get => comboBox.SelectedIndex; set => comboBox.SelectedIndex = value; }

        public ComboBoxStyle DropDownStyle { get => comboBox.DropDownStyle; set => comboBox.DropDownStyle = value; }

        public string DisplayMember { get => comboBox.DisplayMember; set => comboBox.DisplayMember = value; }

        public string ValueMember { get => comboBox.ValueMember; set => comboBox.ValueMember = value; }

        [Category("Appearance")]
        [Description("The text to display when no item is selected.")]
        public string PlaceholderText { get => placeholderLabel.Text; set => placeholderLabel.Text = value; }

        public ComboBox.ObjectCollection Items { get => comboBox.Items; }

        public event EventHandler SelectedValueChanged { 
            add => comboBox.SelectedValueChanged += value;
            remove => comboBox.SelectedValueChanged -= value; 
        }

        private DropDownButton dropDownButton;

        public CustomComboBox()
        {
            InitializeComponent();

            panel.BackColor = AppColors.BackgroundCard;

            comboBox.BackColor = AppColors.BackgroundCard;
            comboBox.ForeColor = AppColors.TextPrimary;
            comboBox.FlatStyle = FlatStyle.Flat;

            placeholderLabel.ForeColor = AppColors.TextSecondary;

            Height = 30;
            Width = 120;

            dropDownButton = new DropDownButton
            {
                Width = 22,
                BackColor = AppColors.BackgroundCard,
                ForeColor = AppColors.TextPrimary,
                Dock = DockStyle.Right
            };

            dropDownButton.Click += (s, e) =>
            {
                comboBox.DroppedDown = true;
            };

            comboBox.Parent.Controls.Add(dropDownButton);
            dropDownButton.BringToFront();

            comboBox.SelectedIndexChanged += (s, e) => UpdatePlaceholderTextVisibility();

            comboBox.EnabledChanged += ComboBox_EnabledChanged;
        }

        private void ComboBox_EnabledChanged(object sender, EventArgs e)
        {
            comboBox.Visible = Enabled;

            // Fixes weird native border from drawing, just keep this
            comboBox.Refresh();
        }

        private void UpdatePlaceholderTextVisibility()
        {
            placeholderLabel.Visible = string.IsNullOrEmpty(comboBox.Text);
        }

        private class DropDownButton : Control
        {
            private bool isHovered;

            public DropDownButton()
            {
                SetStyle(
                    ControlStyles.UserPaint |
                    ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.OptimizedDoubleBuffer,
                    true
                );

                Cursor = Cursors.Hand;
            }

            protected override void OnMouseEnter(EventArgs e)
            {
                base.OnMouseEnter(e);
                isHovered = true;
                Invalidate();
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

                using (SolidBrush brush = new SolidBrush(
                    isHovered
                        ? Color.FromArgb(55, 55, 55)
                        : BackColor))
                {
                    e.Graphics.FillRectangle(brush, ClientRectangle);
                }

                int centerX = Width / 2;
                int centerY = Height / 2;

                Point[] arrow = {
                    new Point(centerX - 4, centerY - 2),
                    new Point(centerX, centerY + 2),
                    new Point(centerX + 4, centerY - 2)
                };

                using (Pen pen = new Pen(ForeColor, 1.8f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;

                    e.Graphics.DrawLines(pen, arrow);
                }
            }
        }
    }
}
