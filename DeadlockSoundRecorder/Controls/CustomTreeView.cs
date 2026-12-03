
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace DeadlockSoundRecorder
{
    public class CustomTreeView : UserControl, IMessageFilter
    {
        private readonly NativeTreeView tree;
        private readonly DarkScrollBar scrollBar;

        public CustomTreeView()
        {
            BackColor = AppColors.BackgroundCard;
            ForeColor = AppColors.TextPrimary;

            tree = new NativeTreeView();
            scrollBar = new DarkScrollBar();

            tree.Dock = DockStyle.Fill;
            tree.BorderStyle = BorderStyle.None;
            tree.BackColor = AppColors.BackgroundCard;
            tree.ForeColor = AppColors.TextPrimary;
            tree.HideSelection = false;
            tree.ScrollbarChanged += UpdateScrollBar;
            Padding = new Padding(4, 4, 4, 4);

            scrollBar.Dock = DockStyle.Right;
            scrollBar.Width = 12;
            scrollBar.BackColor = AppColors.BackgroundCard;

            scrollBar.ScrollRequested += position =>
            {
                tree.ScrollTo(position);
                UpdateScrollBar();
            };

            Controls.Add(tree);
            Controls.Add(scrollBar);

            UpdateScrollBar();
        }

        // Access to the underlying native TreeView.
        [Browsable(false)]
        public TreeView Tree => tree;

        // Convenient access to the node collection.
        [Browsable(false)]
        public TreeNodeCollection Nodes => tree.Nodes;

        [Browsable(false)]
        public TreeNode SelectedNode
        {
            get => tree.SelectedNode;
            set => tree.SelectedNode = value;
        }

        [Category("Appearance")]
        public Color TreeBackColor
        {
            get => tree.BackColor;
            set => tree.BackColor = value;
        }

        [Category("Appearance")]
        public Color TreeForeColor
        {
            get => tree.ForeColor;
            set => tree.ForeColor = value;
        }

        [Category("Appearance")]
        public Color ScrollBarThumbColor
        {
            get => scrollBar.ThumbColor;
            set => scrollBar.ThumbColor = value;
        }

        [Category("Appearance")]
        public Color ScrollBarHoverColor
        {
            get => scrollBar.HoverColor;
            set => scrollBar.HoverColor = value;
        }

        [Category("Appearance")]
        public Color ScrollBarDragColor
        {
            get => scrollBar.DragColor;
            set => scrollBar.DragColor = value;
        }

        [Category("Appearance")]
        public Color ScrollBarTrackColor
        {
            get => scrollBar.BackColor;
            set => scrollBar.BackColor = value;
        }

        [Category("Behavior")]
        public int ScrollBarWidth
        {
            get => scrollBar.Width;
            set => scrollBar.Width = Math.Max(6, value);
        }

        public event TreeViewEventHandler AfterSelect
        {
            add => tree.AfterSelect += value;
            remove => tree.AfterSelect -= value;
        }

        public event TreeViewEventHandler AfterExpand
        {
            add => tree.AfterExpand += value;
            remove => tree.AfterExpand -= value;
        }

        public event TreeViewEventHandler AfterCollapse
        {
            add => tree.AfterCollapse += value;
            remove => tree.AfterCollapse -= value;
        }

        public event TreeNodeMouseClickEventHandler NodeMouseClick
        {
            add => tree.NodeMouseClick += value;
            remove => tree.NodeMouseClick -= value;
        }

        public event TreeNodeMouseClickEventHandler NodeMouseDoubleClick
        {
            add => tree.NodeMouseDoubleClick += value;
            remove => tree.NodeMouseDoubleClick -= value;
        }

        public void ExpandAll() => tree.ExpandAll();

        public void CollapseAll() => tree.CollapseAll();

        private const int WM_MOUSEWHEEL = 0x020A;

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Application.AddMessageFilter(this);
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            Application.RemoveMessageFilter(this);
            base.OnHandleDestroyed(e);
        }

        public bool PreFilterMessage(ref Message m)
        {
            if (m.Msg != WM_MOUSEWHEEL ||
                IsDisposed ||
                !Visible ||
                !tree.IsHandleCreated)
            {
                return false;
            }

            // Only intercept scrolling when the mouse is
            // somewhere over this CustomTreeView.
            Rectangle bounds = RectangleToScreen(ClientRectangle);

            if (!bounds.Contains(Control.MousePosition))
                return false;

            // Extract the signed mouse-wheel delta.
            int delta = unchecked((short)((long)m.WParam >> 16));

            tree.ScrollWheel(delta);

            // Prevent Windows from processing the same
            // mouse-wheel message a second time.
            return true;
        }

        private void UpdateScrollBar()
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            scrollBar.UpdateScrollInfo(tree.Handle);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (tree != null && tree.IsHandleCreated)
                UpdateScrollBar();
        }

        // Native TreeView
        private class NativeTreeView : TreeView
        {
            public event Action ScrollbarChanged;

            private const uint SIF_ALL = 0x17;
            private const uint SIF_POS = 0x04;

            [StructLayout(LayoutKind.Sequential)]
            private struct SCROLLINFO
            {
                public uint cbSize;
                public uint fMask;
                public int nMin;
                public int nMax;
                public uint nPage;
                public int nPos;
                public int nTrackPos;
            }

            [DllImport("user32.dll")]
            private static extern bool GetScrollInfo(
                IntPtr hwnd,
                int nBar,
                ref SCROLLINFO info
            );

            [DllImport("user32.dll")]
            private static extern int SetScrollInfo(
                IntPtr hwnd,
                int nBar,
                ref SCROLLINFO info,
                bool redraw
            );

            private const int TVS_NOHSCROLL = 0x8000;

            protected override CreateParams CreateParams
            {
                get
                {
                    CreateParams cp = base.CreateParams;
                    cp.Style |= TVS_NOHSCROLL;
                    return cp;
                }
            }

            protected override void OnResize(EventArgs e)
            {
                base.OnResize(e);

                HideNativeScrollBar();
                ScrollbarChanged?.Invoke();
            }

            protected override void OnMouseWheel(MouseEventArgs e)
            {
                base.OnMouseWheel(e);

                Debug.WriteLine("Mouse wheel scrolled: " + e.Delta);

                NotifyScrollChange();
            }

            protected override void OnHandleCreated(EventArgs e)
            {
                base.OnHandleCreated(e);

                HideNativeScrollBar();
                NotifyScrollChange();
            }

            private int wheelDeltaRemainder;

            private const int SB_LINEUP = 0;
            private const int SB_LINEDOWN = 1;
            private const int SB_PAGEUP = 2;
            private const int SB_PAGEDOWN = 3;
            private const int SB_HORZ = 0;

            public void ScrollWheel(int delta)
            {
                wheelDeltaRemainder += delta;

                int notches = wheelDeltaRemainder / 120;

                wheelDeltaRemainder %= 120;

                if (notches == 0)
                    return;

                int scrollLines = SystemInformation.MouseWheelScrollLines;

                if (scrollLines == 0)
                    return;

                for (int i = 0; i < Math.Abs(notches); i++)
                {
                    bool scrollUp = notches > 0;

                    if (scrollLines == -1)
                    {
                        // Windows configured for page scrolling.
                        SendMessage(
                            Handle,
                            WM_VSCROLL,
                            (IntPtr)(scrollUp ? SB_PAGEUP : SB_PAGEDOWN),
                            IntPtr.Zero
                        );
                    }
                    else
                    {
                        // Scroll the configured number of lines.
                        for (int j = 0; j < scrollLines; j++)
                        {
                            SendMessage(
                                Handle,
                                WM_VSCROLL,
                                (IntPtr)(scrollUp ? SB_LINEUP : SB_LINEDOWN),
                                IntPtr.Zero
                            );
                        }
                    }
                }

                NotifyScrollChange();
            }

            private void HideNativeScrollBar()
            {
                ShowScrollBar(Handle, SB_VERT, false);
                ShowScrollBar(Handle, SB_HORZ, false);
            }

            private void NotifyScrollChange()
            {
                if (!IsHandleCreated || IsDisposed)
                    return;

                try
                {
                    BeginInvoke((Action)(() =>
                    {
                        if (IsHandleCreated && !IsDisposed)
                        {
                            HideNativeScrollBar();
                            ScrollbarChanged?.Invoke();
                        }
                    }));
                }
                catch (InvalidOperationException)
                {
                    // Handle is being destroyed.
                }
            }

            protected override void WndProc(ref Message m)
            {
                base.WndProc(ref m);

                switch (m.Msg)
                {
                    case WM_VSCROLL:
                    case WM_MOUSEWHEEL:
                    case WM_KEYDOWN:
                    case WM_LBUTTONUP:
                        NotifyScrollChange();
                        break;
                }
            }

            public void ScrollTo(int position)
            {
                SCROLLINFO info = new SCROLLINFO
                {
                    cbSize = (uint)Marshal.SizeOf(typeof(SCROLLINFO)),
                    fMask = SIF_ALL
                };

                GetScrollInfo(Handle, SB_VERT, ref info);

                int maxPosition = info.nMax - (int)info.nPage + 1;

                position = Math.Max(info.nMin,
                    Math.Min(position, maxPosition));

                // Set the actual scrollbar position.
                info.fMask = SIF_POS;
                info.nPos = position;

                SetScrollInfo(
                    Handle,
                    SB_VERT,
                    ref info,
                    true
                );

                // Notify the TreeView to update its contents.
                SendMessage(
                    Handle,
                    WM_VSCROLL,
                    (IntPtr)SB_THUMBPOSITION,
                    IntPtr.Zero
                );

                ScrollbarChanged?.Invoke();
            }


            private const int WM_VSCROLL = 0x0115;
            private const int WM_MOUSEWHEEL = 0x020A;
            private const int WM_KEYDOWN = 0x0100;
            private const int WM_LBUTTONUP = 0x0202;
            private const int WM_LBUTTONDOWN = 0x0201;
            private const int WM_SIZE = 0x0005;
            private const int WM_PAINT = 0x000F;

            private const int SB_VERT = 1;
            private const int SB_THUMBTRACK = 5;
            private const int SB_THUMBPOSITION = 4;
            private const int SB_ENDSCROLL = 8;

            [DllImport("user32.dll")]
            private static extern bool ShowScrollBar(
                IntPtr hWnd, int wBar, bool bShow);

            [DllImport("user32.dll")]
            private static extern IntPtr SendMessage(
                IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
        }

        // Custom scrollbar
        private class DarkScrollBar : Control
        {
            private const int SB_VERT = 1;
            private const uint SIF_ALL = 0x17;

            private const int WM_VSCROLL = 0x0115;
            private const int SB_THUMBTRACK = 5;
            private const int SB_THUMBPOSITION = 4;
            private const int SB_ENDSCROLL = 8;

            [StructLayout(LayoutKind.Sequential)]
            private struct SCROLLINFO
            {
                public uint cbSize;
                public uint fMask;
                public int nMin;
                public int nMax;
                public uint nPage;
                public int nPos;
                public int nTrackPos;
            }

            [DllImport("user32.dll", SetLastError = true)]
            private static extern bool GetScrollInfo(
                IntPtr hwnd,
                int nBar,
                ref SCROLLINFO lpsi
            );

            [DllImport("user32.dll")]
            private static extern IntPtr SendMessage(
                IntPtr hWnd,
                int msg,
                IntPtr wParam,
                IntPtr lParam
            );

            private IntPtr treeHandle;

            private int minimum;
            private int maximum;
            private int pageSize;
            private int position;

            private int thumbTop;
            private int thumbHeight;

            private bool isHovered;
            private bool isDragging;
            private int dragOffset;

            public Color ThumbColor { get; set; }
                = Color.FromArgb(75, 75, 75);

            public Color HoverColor { get; set; }
                = Color.FromArgb(110, 110, 110);

            public Color DragColor { get; set; }
                = AppColors.Primary;

            public event Action<int> ScrollRequested;

            public DarkScrollBar()
            {
                SetStyle(
                    ControlStyles.UserPaint |
                    ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.OptimizedDoubleBuffer |
                    ControlStyles.ResizeRedraw,
                    true
                );

                ThumbColor = Color.FromArgb(75, 75, 75);
            }

            public void UpdateScrollInfo(IntPtr handle)
            {
                treeHandle = handle;

                SCROLLINFO info = new SCROLLINFO
                {
                    cbSize = (uint)Marshal.SizeOf(typeof(SCROLLINFO)),
                    fMask = SIF_ALL
                };

                if (GetScrollInfo(handle, SB_VERT, ref info))
                {
                    minimum = info.nMin;
                    maximum = info.nMax;
                    pageSize = (int)info.nPage;
                    position = info.nPos;
                }

                Invalidate();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);

                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                g.Clear(BackColor);

                int range = maximum - minimum + 1;

                if (range <= pageSize || pageSize <= 0 || Height <= 0)
                    return;

                float ratio = (float)pageSize / range;

                thumbHeight = Math.Max(
                    24,
                    (int)(Height * ratio)
                );

                thumbHeight = Math.Min(Height, thumbHeight);

                int maxScroll = maximum - (int)pageSize + 1;

                float scrollRatio = maxScroll > minimum
                    ? (float)(position - minimum) /
                      (maxScroll - minimum)
                    : 0;

                thumbTop = (int)(
                    scrollRatio * (Height - thumbHeight)
                );

                Color color = isDragging
                    ? DragColor
                    : isHovered
                        ? HoverColor
                        : ThumbColor;

                Rectangle thumbRect = new Rectangle(
                    2,
                    thumbTop,
                    Math.Max(1, Width - 4),
                    thumbHeight
                );

                using (SolidBrush brush = new SolidBrush(color))
                {
                    g.FillRoundedRectangle(
                        brush,
                        thumbRect,
                        4
                    );
                }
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

                if (!isDragging)
                {
                    isHovered = false;
                    Invalidate();
                }
            }

            protected override void OnMouseDown(MouseEventArgs e)
            {
                base.OnMouseDown(e);

                if (e.Button != MouseButtons.Left)
                    return;

                if (e.Y >= thumbTop &&
                    e.Y <= thumbTop + thumbHeight)
                {
                    isDragging = true;
                    dragOffset = e.Y - thumbTop;
                    Capture = true;
                }
                else
                {
                    int direction = e.Y < thumbTop ? -1 : 1;

                    ScrollRequested?.Invoke(
                        position + direction * (int)pageSize
                    );
                }

                Invalidate();
            }

            protected override void OnMouseMove(MouseEventArgs e)
            {
                base.OnMouseMove(e);

                if (!isDragging)
                    return;

                int availableHeight = Height - thumbHeight;

                if (availableHeight <= 0)
                    return;

                float ratio = (float)(e.Y - dragOffset) /
                              availableHeight;

                ratio = Math.Max(0, Math.Min(1, ratio));

                int maxScroll = maximum - (int)pageSize + 1;

                int newPosition = minimum + (int)(
                    ratio * (maxScroll - minimum)
                );

                ScrollRequested?.Invoke(newPosition);
            }

            protected override void OnMouseUp(MouseEventArgs e)
            {
                base.OnMouseUp(e);

                if (isDragging)
                {
                    isDragging = false;
                    Capture = false;
                    Invalidate();
                }
            }
        }
    }

    // Rounded rectangle helper
    internal static class GraphicsExtensions
    {
        public static void FillRoundedRectangle(
            this Graphics graphics,
            Brush brush,
            Rectangle bounds,
            int radius)
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                int diameter = radius * 2;

                path.AddArc(
                    bounds.X, bounds.Y,
                    diameter, diameter, 180, 90);

                path.AddArc(
                    bounds.Right - diameter, bounds.Y,
                    diameter, diameter, 270, 90);

                path.AddArc(
                    bounds.Right - diameter,
                    bounds.Bottom - diameter,
                    diameter, diameter, 0, 90);

                path.AddArc(
                    bounds.X,
                    bounds.Bottom - diameter,
                    diameter, diameter, 90, 90);

                path.CloseFigure();

                graphics.FillPath(brush, path);
            }
        }
    }
}
