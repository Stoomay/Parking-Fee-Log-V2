
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Park_Go
{
    public class FormShadow : Form
    {
        private Form target;

        private const int ShadowSize = 5;

        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOMOVE = 0x0002;
        private const uint SWP_NOACTIVATE = 0x0010;
        private const uint SWP_SHOWWINDOW = 0x0040;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetWindowPos(
            IntPtr hWnd,
            IntPtr hWndInsertAfter,
            int X,
            int Y,
            int cx,
            int cy,
            uint uFlags
        );

        public FormShadow(Form targetForm)
        {
            target = targetForm;

            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;

            BackColor = Color.Black;
            Opacity = 0.28;

            target.LocationChanged += (s, e) => UpdateShadow();
            target.SizeChanged += (s, e) => UpdateShadow();

            target.VisibleChanged += (s, e) =>
            {
                if (target.Visible)
                    ShowBehindTarget();
                else
                    Hide();
            };

            target.FormClosed += (s, e) => Close();
        }

        public void ShowBehindTarget()
        {
            UpdateShadow();

            if (!Visible)
                Show();

            SetWindowPos(
                Handle,
                target.Handle,
                0, 0, 0, 0,
                SWP_NOMOVE |
                SWP_NOSIZE |
                SWP_NOACTIVATE |
                SWP_SHOWWINDOW
            );
        }

        private void UpdateShadow()
        {
            if (target == null || !target.Visible)
                return;

            Location = new Point(
                target.Left - ShadowSize,
                target.Top - ShadowSize
            );

            Size = new Size(
                target.Width + ShadowSize * 2,
                target.Height + ShadowSize * 2
            );

            int radius = 30;
            int d = radius * 2;

            using (System.Drawing.Drawing2D.GraphicsPath path =
                new System.Drawing.Drawing2D.GraphicsPath())
            {
                path.AddArc(0, 0, d, d, 180, 90);
                path.AddArc(Width - d, 0, d, d, 270, 90);
                path.AddArc(Width - d, Height - d, d, d, 0, 90);
                path.AddArc(0, Height - d, d, d, 90, 90);

                path.CloseFigure();
                Region = new Region(path);
            }

            if (Visible)
            {
                SetWindowPos(
                    Handle,
                    target.Handle,
                    0, 0, 0, 0,
                    SWP_NOMOVE |
                    SWP_NOSIZE |
                    SWP_NOACTIVATE |
                    SWP_SHOWWINDOW
                );
            }
        }
    }
}
