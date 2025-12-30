using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace auto_clicker
{
    public partial class Form1 : Form
    {
        // Win32 API imports for mouse clicking
        [DllImport("user32.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.StdCall)]
        public static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint cButtons, uint dwExtraInfo);

        // Win32 API imports for global hotkey
        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        // Mouse event constants
        private const uint MOUSEEVENTF_LEFTDOWN = 0x02;
        private const uint MOUSEEVENTF_LEFTUP = 0x04;
        private const uint MOUSEEVENTF_RIGHTDOWN = 0x08;
        private const uint MOUSEEVENTF_RIGHTUP = 0x10;

        // Hotkey constants
        private const int HOTKEY_ID = 1;
        private const uint VK_F6 = 0x75;
        private const int WM_HOTKEY = 0x0312;

        private Timer clickTimer;
        private bool isRunning = false;
        private ulong clickCount = 0;

        public Form1()
        {
            InitializeComponent();
            SetupTimer();
            SetupHotkey();
            UpdateStatus();
        }

        private void SetupTimer()
        {
            clickTimer = new Timer();
            clickTimer.Tick += ClickTimer_Tick;
        }

        private void SetupHotkey()
        {
            // Register F6 as global hotkey to toggle clicking
            RegisterHotKey(this.Handle, HOTKEY_ID, 0, VK_F6);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_HOTKEY && m.WParam.ToInt32() == HOTKEY_ID)
            {
                ToggleClicking();
            }
            base.WndProc(ref m);
        }

        private void ClickTimer_Tick(object sender, EventArgs e)
        {
            DoClick();
            clickCount++;
            lblClickCount.Text = $"Clicks: {clickCount:N0}";
        }

        private void DoClick()
        {
            if (rbLeftClick.Checked)
            {
                // Left click
                mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, 0);
                mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
            }
            else
            {
                // Right click
                mouse_event(MOUSEEVENTF_RIGHTDOWN, 0, 0, 0, 0);
                mouse_event(MOUSEEVENTF_RIGHTUP, 0, 0, 0, 0);
            }
        }

        private void ToggleClicking()
        {
            if (isRunning)
            {
                StopClicking();
            }
            else
            {
                StartClicking();
            }
        }

        private void StartClicking()
        {
            // Calculate interval in milliseconds
            int hours = (int)numHours.Value;
            int minutes = (int)numMinutes.Value;
            int seconds = (int)numSeconds.Value;
            int milliseconds = (int)numMilliseconds.Value;

            int totalMilliseconds = (hours * 3600000) + (minutes * 60000) + (seconds * 1000) + milliseconds;

            if (totalMilliseconds <= 0)
            {
                MessageBox.Show("Please set an interval greater than 0ms", "Invalid Interval", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            clickTimer.Interval = totalMilliseconds;
            clickTimer.Start();
            isRunning = true;
            UpdateStatus();
        }

        private void StopClicking()
        {
            clickTimer.Stop();
            isRunning = false;
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            if (isRunning)
            {
                lblStatus.Text = "Status: RUNNING";
                lblStatus.ForeColor = System.Drawing.Color.LimeGreen;
                btnStart.Text = "⏹ Stop (F6)";
                btnStart.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            }
            else
            {
                lblStatus.Text = "Status: STOPPED";
                lblStatus.ForeColor = System.Drawing.Color.Red;
                btnStart.Text = "▶ Start (F6)";
                btnStart.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            ToggleClicking();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            clickCount = 0;
            lblClickCount.Text = "Clicks: 0";
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Unregister hotkey when form closes
            UnregisterHotKey(this.Handle, HOTKEY_ID);
            clickTimer?.Stop();
            clickTimer?.Dispose();
            base.OnFormClosing(e);
        }
    }
}
