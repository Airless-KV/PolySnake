namespace PolySnake_Launcher
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label sep1;
        private System.Windows.Forms.Label sep2;
        private System.Windows.Forms.Label sep3;
        private System.Windows.Forms.PictureBox picPreview;
        private System.Windows.Forms.Label lblTitle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblDifficulty = new Label();
            comboDifficulty = new ComboBox();
            lblPlayerSpeed = new Label();
            trackPlayerSpeed = new TrackBar();
            lblMapType = new Label();
            comboMapType = new ComboBox();
            lblMapSize = new Label();
            trackMapSize = new TrackBar();
            lblTimeOfDay = new Label();
            comboTimeOfDay = new ComboBox();
            lblGameMode = new Label();
            comboGameMode = new ComboBox();
            lblTimeLimit = new Label();
            txtTimeLimit = new TextBox();
            lblTargetSize = new Label();
            txtTargetSize = new TextBox();
            btnLaunchGame = new Button();
            sep1 = new Label();
            sep2 = new Label();
            sep3 = new Label();
            btnBack = new Button();
            picPreview = new PictureBox();
            lblTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)trackPlayerSpeed).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackMapSize).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picPreview).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(400, 600);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(800, 60);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "POLYSNAKE";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblDifficulty
            // 
            lblDifficulty.AutoSize = true;
            lblDifficulty.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDifficulty.ForeColor = Color.White;
            lblDifficulty.Location = new Point(34, 60);
            lblDifficulty.Name = "lblDifficulty";
            lblDifficulty.Size = new Size(100, 25);
            lblDifficulty.TabIndex = 1;
            lblDifficulty.Text = "Difficulty:";
            // 
            // comboDifficulty
            // 
            comboDifficulty.DropDownStyle = ComboBoxStyle.DropDownList;
            comboDifficulty.Font = new Font("Segoe UI", 10F);
            comboDifficulty.FormattingEnabled = true;
            comboDifficulty.Items.AddRange(new object[] { "Easy", "Normal", "Hard", "Custom" });
            comboDifficulty.Location = new Point(220, 58);
            comboDifficulty.Name = "comboDifficulty";
            comboDifficulty.Size = new Size(140, 31);
            comboDifficulty.TabIndex = 2;
            comboDifficulty.SelectedIndexChanged += comboDifficulty_SelectedIndexChanged;
            // 
            // lblPlayerSpeed
            // 
            lblPlayerSpeed.AutoSize = true;
            lblPlayerSpeed.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPlayerSpeed.ForeColor = Color.White;
            lblPlayerSpeed.Location = new Point(34, 120);
            lblPlayerSpeed.Name = "lblPlayerSpeed";
            lblPlayerSpeed.Size = new Size(130, 25);
            lblPlayerSpeed.TabIndex = 3;
            lblPlayerSpeed.Text = "Player Speed: 20";
            // 
            // trackPlayerSpeed
            // 
            trackPlayerSpeed.Location = new Point(220, 118);
            trackPlayerSpeed.Maximum = 50;
            trackPlayerSpeed.Minimum = 5;
            trackPlayerSpeed.Name = "trackPlayerSpeed";
            trackPlayerSpeed.Size = new Size(140, 56);
            trackPlayerSpeed.TabIndex = 4;
            trackPlayerSpeed.TickStyle = TickStyle.None;
            trackPlayerSpeed.Value = 20;
            trackPlayerSpeed.Scroll += trackPlayerSpeed_Scroll;
            // 
            // sep1
            // 
            sep1.BackColor = Color.FromArgb(85, 85, 85);
            sep1.Location = new Point(34, 180);
            sep1.Name = "sep1";
            sep1.Size = new Size(326, 2);
            sep1.TabIndex = 5;
            // 
            // lblMapType
            // 
            lblMapType.AutoSize = true;
            lblMapType.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblMapType.ForeColor = Color.White;
            lblMapType.Location = new Point(34, 210);
            lblMapType.Name = "lblMapType";
            lblMapType.Size = new Size(105, 25);
            lblMapType.TabIndex = 6;
            lblMapType.Text = "Map Type:";
            // 
            // comboMapType
            // 
            comboMapType.DropDownStyle = ComboBoxStyle.DropDownList;
            comboMapType.Font = new Font("Segoe UI", 10F);
            comboMapType.FormattingEnabled = true;
            comboMapType.Items.AddRange(new object[] { "Sphere", "Cube", "Capsule", "TM1_MainTestScene" });
            comboMapType.Location = new Point(220, 208);
            comboMapType.Name = "comboMapType";
            comboMapType.Size = new Size(140, 31);
            comboMapType.TabIndex = 7;
            // 
            // lblMapSize
            // 
            lblMapSize.AutoSize = true;
            lblMapSize.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblMapSize.ForeColor = Color.White;
            lblMapSize.Location = new Point(34, 270);
            lblMapSize.Name = "lblMapSize";
            lblMapSize.Size = new Size(100, 25);
            lblMapSize.TabIndex = 8;
            lblMapSize.Text = "Map Size: 25";
            // 
            // trackMapSize
            // 
            trackMapSize.Location = new Point(220, 268);
            trackMapSize.Maximum = 50;
            trackMapSize.Minimum = 5;
            trackMapSize.Name = "trackMapSize";
            trackMapSize.Size = new Size(140, 56);
            trackMapSize.TabIndex = 9;
            trackMapSize.TickStyle = TickStyle.None;
            trackMapSize.Value = 25;
            trackMapSize.Scroll += trackMapSize_Scroll;
            // 
            // lblTimeOfDay
            // 
            lblTimeOfDay.AutoSize = true;
            lblTimeOfDay.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTimeOfDay.ForeColor = Color.White;
            lblTimeOfDay.Location = new Point(34, 330);
            lblTimeOfDay.Name = "lblTimeOfDay";
            lblTimeOfDay.Size = new Size(125, 25);
            lblTimeOfDay.TabIndex = 10;
            lblTimeOfDay.Text = "Time of Day:";
            // 
            // comboTimeOfDay
            // 
            comboTimeOfDay.DropDownStyle = ComboBoxStyle.DropDownList;
            comboTimeOfDay.Font = new Font("Segoe UI", 10F);
            comboTimeOfDay.FormattingEnabled = true;
            comboTimeOfDay.Items.AddRange(new object[] { "Day", "Night" });
            comboTimeOfDay.Location = new Point(220, 328);
            comboTimeOfDay.Name = "comboTimeOfDay";
            comboTimeOfDay.Size = new Size(140, 31);
            comboTimeOfDay.TabIndex = 11;
            // 
            // sep2
            // 
            sep2.BackColor = Color.FromArgb(85, 85, 85);
            sep2.Location = new Point(34, 390);
            sep2.Name = "sep2";
            sep2.Size = new Size(326, 2);
            sep2.TabIndex = 12;
            // 
            // lblGameMode
            // 
            lblGameMode.AutoSize = true;
            lblGameMode.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblGameMode.ForeColor = Color.White;
            lblGameMode.Location = new Point(34, 420);
            lblGameMode.Name = "lblGameMode";
            lblGameMode.Size = new Size(125, 25);
            lblGameMode.TabIndex = 13;
            lblGameMode.Text = "Game Mode:";
            // 
            // comboGameMode
            // 
            comboGameMode.DropDownStyle = ComboBoxStyle.DropDownList;
            comboGameMode.Font = new Font("Segoe UI", 10F);
            comboGameMode.FormattingEnabled = true;
            comboGameMode.Items.AddRange(new object[] { "Survival", "Time Trial", "Goal Size" });
            comboGameMode.Location = new Point(220, 418);
            comboGameMode.Name = "comboGameMode";
            comboGameMode.Size = new Size(140, 31);
            comboGameMode.TabIndex = 14;
            comboGameMode.SelectedIndexChanged += comboGameMode_SelectedIndexChanged;
            // 
            // lblTimeLimit
            // 
            lblTimeLimit.AutoSize = true;
            lblTimeLimit.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTimeLimit.ForeColor = Color.White;
            lblTimeLimit.Location = new Point(34, 480);
            lblTimeLimit.Name = "lblTimeLimit";
            lblTimeLimit.Size = new Size(110, 25);
            lblTimeLimit.TabIndex = 15;
            lblTimeLimit.Text = "Time Limit:";
            // 
            // txtTimeLimit
            // 
            txtTimeLimit.BackColor = Color.FromArgb(53, 53, 56);
            txtTimeLimit.BorderStyle = BorderStyle.FixedSingle;
            txtTimeLimit.Font = new Font("Segoe UI", 10F);
            txtTimeLimit.ForeColor = Color.White;
            txtTimeLimit.Location = new Point(220, 478);
            txtTimeLimit.MaxLength = 4;
            txtTimeLimit.Name = "txtTimeLimit";
            txtTimeLimit.Size = new Size(140, 30);
            txtTimeLimit.TabIndex = 16;
            txtTimeLimit.Text = "120";
            // 
            // lblTargetSize
            // 
            lblTargetSize.AutoSize = true;
            lblTargetSize.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTargetSize.ForeColor = Color.White;
            lblTargetSize.Location = new Point(34, 480);
            lblTargetSize.Name = "lblTargetSize";
            lblTargetSize.Size = new Size(115, 25);
            lblTargetSize.TabIndex = 17;
            lblTargetSize.Text = "Target Size:";
            // 
            // txtTargetSize
            // 
            txtTargetSize.BackColor = Color.FromArgb(53, 53, 56);
            txtTargetSize.BorderStyle = BorderStyle.FixedSingle;
            txtTargetSize.Font = new Font("Segoe UI", 10F);
            txtTargetSize.ForeColor = Color.White;
            txtTargetSize.Location = new Point(220, 478);
            txtTargetSize.MaxLength = 3;
            txtTargetSize.Name = "txtTargetSize";
            txtTargetSize.Size = new Size(140, 30);
            txtTargetSize.TabIndex = 18;
            txtTargetSize.Text = "50";
            // 
            // sep3
            // 
            sep3.BackColor = Color.FromArgb(85, 85, 85);
            sep3.Location = new Point(34, 540);
            sep3.Name = "sep3";
            sep3.Size = new Size(326, 2);
            sep3.TabIndex = 19;
            // 
            // btnLaunchGame
            // 
            btnLaunchGame.BackColor = Color.FromArgb(63, 63, 70);
            btnLaunchGame.FlatAppearance.BorderColor = Color.FromArgb(85, 85, 85);
            btnLaunchGame.FlatStyle = FlatStyle.Flat;
            btnLaunchGame.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnLaunchGame.ForeColor = Color.White;
            btnLaunchGame.Location = new Point(34, 570);
            btnLaunchGame.Name = "btnLaunchGame";
            btnLaunchGame.Size = new Size(326, 50);
            btnLaunchGame.TabIndex = 20;
            btnLaunchGame.Text = "LAUNCH GAME";
            btnLaunchGame.UseVisualStyleBackColor = false;
            btnLaunchGame.Click += btnLaunchGame_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(45, 45, 48);
            btnBack.FlatAppearance.BorderColor = Color.FromArgb(85, 85, 85);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10F);
            btnBack.ForeColor = Color.FromArgb(200, 200, 200);
            btnBack.Location = new Point(12, 12);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 32);
            btnBack.TabIndex = 21;
            btnBack.Text = "◀ Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += button1_Click;
            // 
            // picPreview
            // 
            picPreview.BackColor = Color.FromArgb(30, 30, 32);
            picPreview.BorderStyle = BorderStyle.FixedSingle;
            picPreview.Location = new Point(400, 60);
            picPreview.Name = "picPreview";
            picPreview.Size = new Size(800, 500);
            picPreview.SizeMode = PictureBoxSizeMode.Zoom;
            picPreview.TabIndex = 22;
            picPreview.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(45, 45, 48);
            ClientSize = new Size(1280, 720);
            Controls.Add(picPreview);
            Controls.Add(btnBack);
            Controls.Add(btnLaunchGame);
            Controls.Add(sep3);
            Controls.Add(txtTargetSize);
            Controls.Add(lblTargetSize);
            Controls.Add(txtTimeLimit);
            Controls.Add(lblTimeLimit);
            Controls.Add(comboGameMode);
            Controls.Add(lblGameMode);
            Controls.Add(sep2);
            Controls.Add(comboTimeOfDay);
            Controls.Add(lblTimeOfDay);
            Controls.Add(trackMapSize);
            Controls.Add(lblMapSize);
            Controls.Add(comboMapType);
            Controls.Add(lblMapType);
            Controls.Add(sep1);
            Controls.Add(trackPlayerSpeed);
            Controls.Add(lblPlayerSpeed);
            Controls.Add(comboDifficulty);
            Controls.Add(lblDifficulty);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PolySnake Launcher";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)trackPlayerSpeed).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackMapSize).EndInit();
            ((System.ComponentModel.ISupportInitialize)picPreview).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblMapType;
        private System.Windows.Forms.ComboBox comboMapType;
        private System.Windows.Forms.Label lblMapSize;
        private System.Windows.Forms.TrackBar trackMapSize;
        private System.Windows.Forms.Label lblGameMode;
        private System.Windows.Forms.ComboBox comboGameMode;
        private System.Windows.Forms.Label lblTimeLimit;
        private System.Windows.Forms.TextBox txtTimeLimit;
        private System.Windows.Forms.Label lblTargetSize;
        private System.Windows.Forms.TextBox txtTargetSize;
        private System.Windows.Forms.Label lblTimeOfDay;
        private System.Windows.Forms.ComboBox comboTimeOfDay;
        private System.Windows.Forms.Label lblDifficulty;
        private System.Windows.Forms.ComboBox comboDifficulty;
        private System.Windows.Forms.Label lblPlayerSpeed;
        private System.Windows.Forms.TrackBar trackPlayerSpeed;

        private System.Windows.Forms.Button btnLaunchGame;
        private Button btnBack;
    }
}
