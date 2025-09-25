using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using WMPLib;
using vinylApp.Repositories;

namespace vinylFront
{
    public partial class Form1 : Form
    {
        private StorageManager storageManager;

        private WindowsMediaPlayer hoverPlayer;
        private WindowsMediaPlayer clickPlayer;

        // === Container panel for swapping screens ===
        private Panel panelMain;

        public Form1()
        {
            InitializeComponent();

            // Set custom app icon (from Resources folder)
            this.Icon = new Icon(ResourcePath("icon.ico"));
            this.Text = "VinylVault";

            string connectionString =
                "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\vgkel\\Downloads\\VK_PROJECT (2)\\VK_PROJECT\\vinylVault\\vinylApp (1)\\vinylVault.mdf\";Integrated Security=True;Connect Timeout=30";

            storageManager = new StorageManager(connectionString);

            // Create main container panel
            panelMain = new Panel
            {
                Dock = DockStyle.Fill
            };
            this.Controls.Add(panelMain);

            // Show the main menu content first
            ShowMainMenu();
        }

        // === Show main menu UI ===
        public void ShowMainMenu()
        {
            panelMain.Controls.Clear();

            // Example: put your main menu UI inside a panel
            var menuPanel = new Panel { Dock = DockStyle.Fill };

            // LOGIN button
            var btnLogin = new Button
            {
                Text = "LOGIN",
                Size = new Size(200, 60),
                Location = new Point(100, 100)
            };
            btnLogin.Click += (s, e) =>
            {
                LoadScreen(new LoginForm(this, storageManager));
            };
            menuPanel.Controls.Add(btnLogin);

            // REGISTER button
            var btnRegister = new Button
            {
                Text = "REGISTER",
                Size = new Size(200, 60),
                Location = new Point(100, 200)
            };
            btnRegister.Click += (s, e) =>
            {
                LoadScreen(new RegisterForm(this, storageManager));
            };
            menuPanel.Controls.Add(btnRegister);

            // EXIT button
            var btnExit = new Button
            {
                Text = "EXIT",
                Size = new Size(200, 60),
                Location = new Point(100, 300)
            };
            btnExit.Click += (s, e) => Application.Exit();
            menuPanel.Controls.Add(btnExit);

            panelMain.Controls.Add(menuPanel);
        }

        // === Swapping logic ===
        public void LoadScreen(Form childForm)
        {
            panelMain.Controls.Clear();
            childForm.TopLevel = false;
            childForm.Dock = DockStyle.Fill;
            childForm.FormBorderStyle = FormBorderStyle.None;
            panelMain.Controls.Add(childForm);
            childForm.Show();
        }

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
