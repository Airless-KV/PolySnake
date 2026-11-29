using System;
using System.IO;
using System.Diagnostics;
using System.Windows.Forms;
using System.Text.Json;

namespace PolySnake_Launcher
{
    /// <summary>
    /// Partial class representing the Level Selection and Launch window of the game.
    /// Serializes game settings, starts the Unity game executable, and monitors 
    /// dynamic results files (json) to display score reports.
    /// </summary>
    public partial class Form1 : Form
    {
        // Periodic timer to check for game-over results files
        private System.Windows.Forms.Timer resultsTimer;

        public Form1()
        {
            InitializeComponent();
            CustomFontManager.ApplyToControl(this);
            
            // ESC key closes settings and goes back (no title bar since window is borderless)
            this.KeyPreview = true;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) this.Close(); };

            resultsTimer = new System.Windows.Forms.Timer();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Configure default control indexes
            comboMapType.SelectedIndex = 0; // Default to TM1_MainTestScene
            comboGameMode.SelectedIndex = 0; // Default to Time Limit
            comboTimeOfDay.SelectedIndex = 0; // Default to Day
            comboDifficulty.SelectedIndex = 1; // Default to Normal

            // Handle preview updates when configurations change
            comboMapType.SelectedIndexChanged += UpdatePreviewImage;
            comboTimeOfDay.SelectedIndexChanged += UpdatePreviewImage;

            // Trigger initial preview loading
            UpdatePreviewImage(null, EventArgs.Empty);

            // Start listening for game results!
            resultsTimer.Interval = 1000; // Check every 1 second
            resultsTimer.Tick += ResultsTimer_Tick;
            resultsTimer.Start();
        }

        private void UpdatePreviewImage(object? sender, EventArgs e)
        {
            try
            {
                string? mapType = comboMapType.SelectedItem?.ToString();
                string? timeOfDay = comboTimeOfDay.SelectedItem?.ToString() ?? "Day";

                if (string.IsNullOrEmpty(mapType)) return;

                // Determine filename by map properties
                string fileName;
                if (mapType == "TM1_MainTestScene")
                {
                    fileName = "TM1.png";
                }
                else
                {
                    fileName = $"{timeOfDay}{mapType}.png";
                }
                string assetsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", fileName);

                if (File.Exists(assetsPath))
                {
                    // Dispose of old bitmap images to clear system memory locks
                    if (picPreview.Image != null)
                    {
                        var oldImage = picPreview.Image;
                        picPreview.Image = null;
                        oldImage.Dispose();
                    }

                    // Open file stream read-only to avoid locking the physical file on disk
                    using (FileStream fs = new FileStream(assetsPath, FileMode.Open, FileAccess.Read))
                    {
                        using (Image tempImg = Image.FromStream(fs))
                        {
                            picPreview.Image = new Bitmap(tempImg);
                        }
                    }
                }
                else
                {
                    picPreview.Image = null;
                }
            }
            catch
            {
                picPreview.Image = null;
            }
        }

        private void ResultsTimer_Tick(object? sender, EventArgs e)
        {
            string docsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string resultsPath = Path.Combine(docsPath, "SnakeGameResults.json");

            if (File.Exists(resultsPath))
            {
                resultsTimer.Stop(); // Pause timer while we process

                try
                {
                    string json = File.ReadAllText(resultsPath);
                    var result = JsonSerializer.Deserialize<GameResults>(json);

                    // Delete the temporary file
                    File.Delete(resultsPath);

                    // Force the Launcher to the front of the screen to alert the player
                    this.TopMost = true;
                    MessageBox.Show($"Game Finished!\n\nReason: {result.Reason}\nFinal Score: {result.FinalScore}", "Score Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.TopMost = false;
                }
                catch { }

                resultsTimer.Start(); // Resume listening for the next game
            }
        }

        public class GameResults
        {
            public int FinalScore { get; set; }
            public string? Reason { get; set; }
        }

        private void comboGameMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Hide everything first
            lblTimeLimit.Visible = false;
            txtTimeLimit.Visible = false;
            lblTargetSize.Visible = false;
            txtTargetSize.Visible = false;

            string? selectedMode = comboGameMode.SelectedItem?.ToString();

            // Show only controls relevant for the selected game mode
            if (selectedMode == "Time Trial")
            {
                lblTimeLimit.Visible = true;
                txtTimeLimit.Visible = true;
            }
            else if (selectedMode == "Goal Size")
            {
                lblTargetSize.Visible = true;
                txtTargetSize.Visible = true;
            }
        }

        private void trackMapSize_Scroll(object sender, EventArgs e)
        {
            lblMapSize.Text = "Map Size: " + trackMapSize.Value;
        }

        private void comboDifficulty_SelectedIndexChanged(object sender, EventArgs e)
        {
            string? diff = comboDifficulty.SelectedItem?.ToString();
            
            // Assign predefined speed settings matching standard difficulty presets
            if (diff == "Easy")
            {
                trackPlayerSpeed.Value = 5;
                trackPlayerSpeed.Enabled = false;
            }
            else if (diff == "Normal")
            {
                trackPlayerSpeed.Value = 10;
                trackPlayerSpeed.Enabled = false;
            }
            else if (diff == "Hard")
            {
                trackPlayerSpeed.Value = 20;
                trackPlayerSpeed.Enabled = false;
            }
            else if (diff == "Custom")
            {
                trackPlayerSpeed.Enabled = true;
            }

            lblPlayerSpeed.Text = "Player Speed: " + trackPlayerSpeed.Value;
        }

        private void trackPlayerSpeed_Scroll(object sender, EventArgs e)
        {
            lblPlayerSpeed.Text = "Player Speed: " + trackPlayerSpeed.Value;
        }

        public class GameSettings
        {
            public string MapMode { get; set; } = "Sphere";
            public float MapSize { get; set; }
            public string GameMode { get; set; } = "Survival";
            public float TimeLimitSeconds { get; set; }
            public int TargetSize { get; set; }
            public bool IsEndurance { get; set; }
            public string TimeOfDay { get; set; } = "Day";
            public float PlayerSpeed { get; set; } = 20f;
            public string Difficulty { get; set; } = "Normal";
        }

        private void btnLaunchGame_Click(object sender, EventArgs e)
        {
            try
            {
                float parsedMapSize = trackMapSize.Value;

                string selectedMode = comboGameMode.SelectedItem?.ToString() ?? "Survival";
                string mappedMode = selectedMode;
                if (selectedMode == "Time Trial")
                    mappedMode = "Time Limit";
                else if (selectedMode == "Goal Size")
                    mappedMode = "Target Size";

                // Initialize configurations structure
                GameSettings settings = new GameSettings
                {
                    MapMode = comboMapType.SelectedItem?.ToString() ?? "Sphere",
                    MapSize = parsedMapSize,
                    GameMode = mappedMode,
                    TimeLimitSeconds = Math.Clamp(float.TryParse(txtTimeLimit.Text, out float timeLimit) ? timeLimit : 120f, 0.1f, 5940f),
                    TargetSize = Math.Clamp(int.TryParse(txtTargetSize.Text, out int targetSize) ? targetSize : 50, 1, 999),
                    IsEndurance = (selectedMode == "Survival"),
                    TimeOfDay = comboTimeOfDay.SelectedItem?.ToString() ?? "Day",
                    PlayerSpeed = trackPlayerSpeed.Value,
                    Difficulty = comboDifficulty.SelectedItem?.ToString() ?? "Normal"
                };

                // Write options payload to My Documents directory
                string jsonString = JsonSerializer.Serialize(settings);
                string docsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                string filePath = Path.Combine(docsPath, "SnakeGameSettings.json");
                File.WriteAllText(filePath, jsonString);

                // Run Unity game binary resolved relative to launcher or repository root
                string? gamePath = PathResolver.FindExistingFile(
                    "PolySnake.exe",
                    Path.Combine("PolySnake_Build", "PolySnake.exe"),
                    Path.Combine("PolySnake_Game", "PolySnake_Build", "PolySnake.exe"));
                if (gamePath != null)
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = gamePath,
                        WorkingDirectory = Path.GetDirectoryName(gamePath) ?? AppDomain.CurrentDomain.BaseDirectory,
                        UseShellExecute = true
                    });
                }
                else
                {
                    MessageBox.Show("Settings saved successfully to My Documents!\n\nCould not find PolySnake.exe. Build the Unity project into PolySnake_Game\\PolySnake_Build\\PolySnake.exe or place the launcher beside PolySnake.exe.", "Success");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
