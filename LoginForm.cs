using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using WMPLib;
using vinylApp.Repositories;
using vinylApp.Model;

namespace vinylFront
{
    public partial class LoginForm : Form
    {
        private StorageManager storageManager;
        private Form1 form1Ref;

        private WindowsMediaPlayer hoverPlayer;
        private WindowsMediaPlayer clickPlayer;

        // Native placeholder support
        private const int EM_SETCUEBANNER = 0x1501;
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        private void SetPlaceholder(TextBox textBox, string placeholder)
        {
            SendMessage(textBox.Handle, EM_SETCUEBANNER, (IntPtr)1, placeholder);
        }

        public LoginForm(Form1 form1, StorageManager manager)
        {
            InitializeComponent();
            form1Ref = form1;
            storageManager = manager;

            // Enter key triggers login
            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    btnLogin_Click(s, e);
                    e.SuppressKeyPress = true;
                }
            };
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            hoverPlayer = LoadAudio("hover.mp3");
            clickPlayer = LoadAudio("select.mp3");

            SetPlaceholder(txtUsername, "Username");
            SetPlaceholder(txtPassword, "Password");
            txtPassword.UseSystemPasswordChar = true;

            pbExit.Click += (s, ev) =>
            {
                PlayClick();
                form1Ref.ShowMainMenu(); // ✅ go back to main menu
            };
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                lblMessage.Text = "Please enter both username and password.";
                return;
            }

            User user = storageManager.GetUserByUsernameAndPassword(username, password);

            if (user != null)
            {
                lblMessage.Text = $"Login successful! Welcome, {user.Username} ({user.Role})";
                MessageBox.Show($"Welcome {user.Username}, you are logged in as {user.Role}");

                // load next screen after login
                form1Ref.ShowMainMenu(); // reloads main menu inside Form1=
            }
            else
            {
                lblMessage.Text = "Login failed. Invalid credentials.";
            }
        }

        private void PlayHover() { hoverPlayer.controls.stop(); hoverPlayer.controls.play(); }
        private void PlayClick() { clickPlayer.controls.stop(); clickPlayer.controls.play(); }

        private static string ResourcePath(string fileName) =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", fileName);

        private static WindowsMediaPlayer LoadAudio(string fileName, int volume = 100)
        {
            var player = new WindowsMediaPlayer { URL = ResourcePath(fileName) };
            player.settings.volume = volume;
            player.settings.setMode("loop", false);
            return player;
        }
    }
}
