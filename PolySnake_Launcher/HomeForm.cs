using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PolySnake_Launcher
{
    /// <summary>
    /// Partial class for the primary main window of the launcher.
    /// Provides options to start level configurations, open system settings, 
    /// display group development credits, or navigate to the GitHub repository.
    /// </summary>
    public partial class HomeForm : Form
    {
        // Dark theme color palette properties
        private readonly Color darkBg     = Color.FromArgb(45, 45, 48);
        private readonly Color accentBtn  = Color.FromArgb(63, 63, 70);   // slightly lighter grey for buttons
        private readonly Color borderCol  = Color.FromArgb(85, 85, 85);   // subtle border

        public HomeForm()
        {
            InitializeComponent();
            
            // Apply global font configurations and themes
            CustomFontManager.ApplyToControl(this);
            ApplyDarkTheme();
            LoadBackgroundImage();
            
            // Wire click event callbacks
            btnStartGame.Click += BtnStartGame_Click;
            btnSettings.Click += BtnSettings_Click;
            btnCredits.Click += BtnCredits_Click;
            btnGitHub.Click += BtnGitHub_Click;

            // Wire hover effect handlers
            SetupHoverEffects(btnStartGame, Color.FromArgb(63, 63, 70), Color.FromArgb(85, 85, 90));
            SetupHoverEffects(btnSettings, Color.FromArgb(45, 45, 48), Color.FromArgb(63, 63, 70));
            SetupHoverEffects(btnCredits, Color.FromArgb(45, 45, 48), Color.FromArgb(63, 63, 70));
            SetupHoverEffects(btnGitHub, Color.FromArgb(45, 45, 48), Color.FromArgb(63, 63, 70));

            // Allow closing the form directly with ESC since we are in borderless mode
            this.KeyPreview = true;
            this.KeyDown   += (s, e) => { if (e.KeyCode == Keys.Escape) this.Close(); };
        }

        private void SetupHoverEffects(Button btn, Color normal, Color hover)
        {
            btn.MouseEnter += (s, e) => { btn.BackColor = hover; };
            btn.MouseLeave += (s, e) => { btn.BackColor = normal; };
        }

        private void LoadBackgroundImage()
        {
            string exeDir = AppDomain.CurrentDomain.BaseDirectory;

            string[] candidates = {
                System.IO.Path.Combine(exeDir, "background.png"),
                System.IO.Path.Combine(exeDir, "background.gif"),
                System.IO.Path.Combine(exeDir, "background.jpg"),
            };

            foreach (string path in candidates)
            {
                if (System.IO.File.Exists(path))
                {
                    Image img = Image.FromFile(path);
                    picBackground.Image    = img;
                    picBackground.SizeMode = PictureBoxSizeMode.StretchImage;

                    // Resize form and picBackground to exactly 1280x720
                    this.ClientSize        = new Size(1280, 720);
                    picBackground.Size     = new Size(1280, 720);
                    picBackground.Location = new Point(0, 0);

                    // Update label bounds to span the full layout
                    lblTitle.Size          = new Size(1280, 70);
                    lblSubtitle.Size       = new Size(1280, 26);
                    lblPlaceholderNote.Visible = false;
                    return;
                }
            }
            // No image found — ensure form dimensions fallback to 1280x720
            this.ClientSize        = new Size(1280, 720);
            picBackground.Size     = new Size(1280, 720);
            lblTitle.Size          = new Size(1280, 70);
            lblSubtitle.Size       = new Size(1280, 26);
        }

        private void ApplyDarkTheme()
        {
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.ForeColor = Color.White;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(45, 45, 48)), this.ClientRectangle);
        }

        private void BtnStartGame_Click(object? sender, EventArgs e)
        {
            var settingsForm = new Form1();
            settingsForm.FormClosed += (s, args) => this.Show();
            settingsForm.Show();
            this.Hide();
        }

        private void BtnSettings_Click(object? sender, EventArgs e)
        {
            var settingsForm = new SettingsForm();
            settingsForm.FormClosed += (s, args) => this.Show();
            settingsForm.Show();
            this.Hide();
        }

        private void BtnCredits_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(
                "PolySnake\n\nDeveloped by the BSCS-1B ITEC-103 Group-6  \n\n Sebastian Kahrd Viriña\n Asher Kalaw\n Jona Lugod\n John Eymard Ricafort\n\nThanks for playing!",
                "Credits",
                MessageBoxButtons.OK,
                MessageBoxIcon.None);
        }

        private void BtnGitHub_Click(object? sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName        = "https://github.com/Airless-KV/PolySnake",
                UseShellExecute = true
            });
        }

        private void lblSubtitle_Click(object sender, EventArgs e)
        {
        }
    }
}
