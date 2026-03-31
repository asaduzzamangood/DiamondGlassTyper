using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows.Forms;

namespace DiamondGlassTyper
{
    public class TyperForm : Form
    {
        private bool isBangla = false;
        private Button toggleBtn = null!;
        private Panel infoPanel = null!;
        private Label lblInfo = null!;
        private Dictionary<string, string> banglaMap = null!;

        private string typedBuffer = "";

        // Global keyboard hook
        private static IntPtr hookId = IntPtr.Zero;
        private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);
        private LowLevelKeyboardProc proc = null!;

        [DllImport("user32.dll")]
        private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);
        [DllImport("user32.dll")]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);
        [DllImport("user32.dll")]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);
        [DllImport("kernel32.dll")]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        private const int WH_KEYBOARD_LL = 13;
        private const int WM_KEYDOWN = 0x0100;

        public TyperForm()
        {
            LoadBanglaMap();

            // Form properties
            this.FormBorderStyle = FormBorderStyle.None;
            this.TopMost = true;
            this.StartPosition = FormStartPosition.Manual;
            this.Size = new Size(200, 40);
            this.BackColor = Color.LightGray;
            this.Opacity = 0.85;

            // Safe location assignment
            var screen = Screen.PrimaryScreen;
            if (screen != null)
            {
                int x = Math.Max(0, screen.WorkingArea.Width - 220);
                int y = Math.Max(0, screen.WorkingArea.Height - 60);
                this.Location = new Point(x, y);
            }
            else
            {
                this.Location = new Point(0, 0);
            }

            // Toggle Button
            toggleBtn = new Button();
            toggleBtn.Text = "EN/BN";
            toggleBtn.Dock = DockStyle.Fill;
            toggleBtn.FlatStyle = FlatStyle.Flat;
            toggleBtn.FlatAppearance.BorderSize = 0;
            toggleBtn.BackColor = Color.FromArgb(180, Color.LightGray);
            toggleBtn.Click += ToggleBtn_Click;
            this.Controls.Add(toggleBtn);

            // Info Panel
            infoPanel = new Panel();
            infoPanel.Size = new Size(350, 150);
            infoPanel.Location = new Point(-150, -150);
            infoPanel.BackColor = Color.LightGray;
            infoPanel.Visible = false;

            lblInfo = new Label();
            lblInfo.Text =
@"Software Developer: Mohammad Ashadujjaman Shuvo
Address: Shuvo and Saim Villa, Khiyarpara, Rayotisadullapur, Shanerhat, Pirgonj, Rangpur, Bangladesh
Contact: +8801789488115
Website: www.halalkaj.com
Copyright: Ai lekhar copyright ekmatro Mohammad Ashadujjaman Shuvo";
            lblInfo.Dock = DockStyle.Fill;
            lblInfo.Font = new Font("SolaimanLipi", 10F);
            lblInfo.BackColor = Color.LightGray;
            infoPanel.Controls.Add(lblInfo);
            this.Controls.Add(infoPanel);

            // Hotkey
            this.KeyPreview = true;
            this.KeyDown += TyperForm_KeyDown;

            // Setup global keyboard hook
            proc = HookCallback;
            using (var curProcess = System.Diagnostics.Process.GetCurrentProcess())
            using (var curModule = curProcess.MainModule)
            {
                if (curModule != null)
                {
                    hookId = SetWindowsHookEx(WH_KEYBOARD_LL, proc, GetModuleHandle(curModule.ModuleName), 0);
                }
            }

            this.FormClosing += TyperForm_FormClosing;
        }

        private void LoadBanglaMap()
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "wordmapping.json");
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                var map = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
                banglaMap = map ?? new Dictionary<string, string>() { { "ami", "আমি" }, { "tumi", "তুমি" } };
            }
            else
            {
                banglaMap = new Dictionary<string, string>() { { "ami", "আমি" }, { "tumi", "তুমি" } };
            }
        }

        private void ToggleBtn_Click(object? sender, EventArgs e)
        {
            isBangla = !isBangla;
            toggleBtn.Text = isBangla ? "BN" : "EN";
        }

        private void TyperForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up)
            {
                infoPanel.Visible = !infoPanel.Visible;
            }
        }

        private void TyperForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (hookId != IntPtr.Zero)
            {
                UnhookWindowsHookEx(hookId);
            }
        }

        private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && wParam == (IntPtr)WM_KEYDOWN && isBangla)
            {
                int vkCode = Marshal.ReadInt32(lParam);
                char keyChar = (char)vkCode;

                if (char.IsLetterOrDigit(keyChar) || keyChar == ' ')
                {
                    if (keyChar == ' ')
                    {
                        if (!string.IsNullOrEmpty(typedBuffer))
                        {
                            string lowerBuffer = typedBuffer.ToLower();
                            if (banglaMap.ContainsKey(lowerBuffer))
                            {
                                string banglaWord = banglaMap[lowerBuffer];
                                SendKeys.SendWait(new string('\b', typedBuffer.Length));
                                SendKeys.SendWait(banglaWord);
                            }
                        }
                        typedBuffer = "";
                    }
                    else
                    {
                        typedBuffer += keyChar;
                    }
                }
            }
            return CallNextHookEx(hookId, nCode, wParam, lParam);
        }
    }
}