
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DeadlockSoundRecorder
{
    [DesignerCategory("Code")]
    [DefaultProperty("TabPages")]
    public class CustomTabs : UserControl
    {
        private readonly Panel headerPanel;
        private readonly Panel contentPanel;

        private readonly List<CustomTabPage> tabPages = new List<CustomTabPage>();

        private int selectedIndex = -1;

        public CustomTabs()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true
            );

            BackColor = AppColors.Background;
            ForeColor = AppColors.TextPrimary;

            headerPanel = new BufferedPanel
            {
                Dock = DockStyle.Top,
                Height = 42,
                BackColor = AppColors.Background
            };

            contentPanel = new BufferedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = AppColors.Background
            };

            Controls.Add(contentPanel);
            Controls.Add(headerPanel);
        }

        [Category("Behavior")]
        [Description("The currently selected tab index.")]
        [DefaultValue(-1)]
        public int SelectedIndex
        {
            get => selectedIndex;
            set
            {
                if (value < 0 || value >= tabPages.Count)
                    return;

                SelectTab(value);
            }
        }

        [Category("Appearance")]
        [Description("The height of the tab button area.")]
        [DefaultValue(42)]
        public int HeaderHeight
        {
            get => headerPanel.Height;
            set => headerPanel.Height = Math.Max(1, value);
        }

        [Category("Appearance")]
        [Description("The color of the selected tab.")]
        public Color SelectedTabColor { get; set; }
            = AppColors.Primary;

        [Category("Appearance")]
        [Description("The background color of the tab buttons.")]
        public Color TabBackColor { get; set; }
            = AppColors.Background;

        [Category("Appearance")]
        [Description("The text color of the tab buttons.")]
        public Color TabForeColor { get; set; }
            = AppColors.TextPrimary;

        [Category("Appearance")]
        [Description("The width of each tab button.")]
        [DefaultValue(120)]
        public int TabWidth { get; set; } = 120;

        [Category("Data")]
        [DesignerSerializationVisibility(
            DesignerSerializationVisibility.Content)]
        public List<CustomTabPage> TabPages => tabPages;

        public event EventHandler SelectedIndexChanged;

        public void AddTab(CustomTabPage page)
        {
            if (page == null)
                throw new ArgumentNullException(nameof(page));

            if (tabPages.Contains(page))
                return;

            tabPages.Add(page);

            page.Dock = DockStyle.Fill;
            page.Visible = false;

            contentPanel.Controls.Add(page);

            RefreshTabs();

            if (selectedIndex == -1)
                SelectTab(0);
        }

        public void RemoveTab(int index)
        {
            if (index < 0 || index >= tabPages.Count)
                return;

            CustomTabPage page = tabPages[index];

            contentPanel.Controls.Remove(page);
            tabPages.RemoveAt(index);

            page.Dispose();

            if (tabPages.Count == 0)
                selectedIndex = -1;
            else if (selectedIndex >= tabPages.Count)
                selectedIndex = tabPages.Count - 1;

            RefreshTabs();

            if (selectedIndex >= 0)
                SelectTab(selectedIndex);
        }

        public void SelectTab(int index)
        {
            if (index < 0 || index >= tabPages.Count)
                return;

            if (selectedIndex == index)
                return;

            selectedIndex = index;

            foreach (CustomTabPage page in tabPages)
                page.Visible = false;

            tabPages[index].Visible = true;
            tabPages[index].BringToFront();

            RefreshTabs();

            SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
        }



        private void RefreshTabs()
        {
            headerPanel.SuspendLayout();

            try
            {
                // Only recreate buttons if the number of buttons
                // doesn't match the number of tab pages.
                if (headerPanel.Controls.Count != tabPages.Count)
                {
                    headerPanel.Controls.Clear();

                    for (int i = 0; i < tabPages.Count; i++)
                    {
                        int index = i;

                        TabButton button = new TabButton
                        {
                            Width = TabWidth,
                            Height = headerPanel.Height,
                            Left = i * TabWidth,
                            Top = 0,
                            Font = Font,
                            SelectedColor = SelectedTabColor,
                            InactiveBorderColor = Color.FromArgb(65, 65, 65)
                        };

                        button.Click += (s, e) => SelectTab(index);

                        headerPanel.Controls.Add(button);
                    }
                }

                // Update existing buttons instead of recreating them.
                for (int i = 0; i < tabPages.Count; i++)
                {
                    if (headerPanel.Controls[i] is TabButton button)
                    {
                        button.Text = tabPages[i].Title;
                        button.Width = TabWidth;
                        button.Height = headerPanel.Height;
                        button.Left = i * TabWidth;
                        button.Font = Font;
                        button.IsSelected = i == selectedIndex;
                        button.SelectedColor = SelectedTabColor;
                        button.Invalidate();
                    }
                }
            }
            finally
            {
                headerPanel.ResumeLayout(true);
            }
        }



        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            RefreshTabs();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            RefreshTabs();
        }
    }
}
