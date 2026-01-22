// Form1.cs
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Tanks_v2
{
    public partial class Form1 : Form
    {
        public const int TILE_SIZE = 32;
        public const int MAP_WIDTH = 13;
        public const int MAP_HEIGHT = 13;
        public const int GAME_WIDTH = MAP_WIDTH * TILE_SIZE;
        public const int GAME_HEIGHT = MAP_HEIGHT * TILE_SIZE;

        private GameEngine engine;
        public Random rnd = new Random();
        private bool wPressed, aPressed, sPressed, dPressed, spacePressed, pPressed;
        private bool isPaused = false;
        private string playerName = "";
        private int currentScore = 0;

        private Label titleLabel;
        private Label authorLabel;
        private Button startButton;
        private Button recordsButton;
        private Label scoreLabel;

        public Form1()
        {
            InitializeComponent();
            SetupMenu();
        }

        private void SetupMenu()
        {
            this.ClientSize = new Size(GAME_WIDTH, GAME_HEIGHT);
            this.Text = "ТАНЧИКИ";
            this.DoubleBuffered = true;
            this.KeyPreview = true;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            this.BackColor = Color.FromArgb(20, 20, 40);

            // Main title with improved styling
            titleLabel = new Label
            {
                Text = "ТАНЧИКИ",
                Font = new Font("Arial Black", 32, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 215, 0),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(GAME_WIDTH, 80),
                Location = new Point(0, 80),
                BackColor = Color.Transparent
            };
            authorLabel = new Label
            {
                Text = "Автор: Чуприна Н. В.",
                Font = new Font("Arial", 14, FontStyle.Italic),
                ForeColor = Color.LightGray,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(GAME_WIDTH, 30),
                Location = new Point(0, 160),
                BackColor = Color.Transparent
            };
            startButton = new Button
            {
                Text = "СТАРТ ИГРЫ",
                Font = new Font("Arial", 18, FontStyle.Bold),
                Size = new Size(200, 60),
                Location = new Point((GAME_WIDTH - 200) / 2, 220),
                BackColor = Color.FromArgb(70, 130, 180), 
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            startButton.FlatAppearance.BorderSize = 2;
            startButton.FlatAppearance.BorderColor = Color.FromArgb(100, 149, 237); 
            startButton.Click += StartButton_Click;

            recordsButton = new Button
            {
                Text = "РЕКОРДЫ",
                Font = new Font("Arial", 18, FontStyle.Bold),
                Size = new Size(200, 60),
                Location = new Point((GAME_WIDTH - 200) / 2, 300),
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            recordsButton.FlatAppearance.BorderSize = 2;
            recordsButton.FlatAppearance.BorderColor = Color.FromArgb(100, 149, 237); 
            recordsButton.Click += RecordsButton_Click;

            this.Controls.Add(titleLabel);
            this.Controls.Add(authorLabel);
            this.Controls.Add(startButton);
            this.Controls.Add(recordsButton);
        }

        private void StartButton_Click(object sender, EventArgs e)
        {
            string name = PromptName();
            if (string.IsNullOrWhiteSpace(name)) return;
            playerName = name;

            this.Controls.Clear();

            if (Properties.Resources.background != null)
            {
                this.BackgroundImage = Properties.Resources.background;
                this.BackgroundImageLayout = ImageLayout.Stretch;
            }
            else
            {
                this.BackColor = Color.FromArgb(30, 30, 30);
            }

            scoreLabel = new Label
            {
                Text = "Счёт: 0",
                Font = new Font("Arial", 12, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Size = new Size(150, 30),
                Location = new Point(GAME_WIDTH - 160, 10)
            };
            this.Controls.Add(scoreLabel);

            engine = new GameEngine(this, playerName);
            engine.Start();

            Timer uiTimer = new Timer { Interval = 30 };
            uiTimer.Tick += (s, ev) => UpdateUI(engine);
            uiTimer.Start();
        }

        private string PromptName()
        {
            using (var form = new Form())
            {
                form.Text = "Введите имя";
                form.Size = new Size(300, 150);
                form.StartPosition = FormStartPosition.CenterParent;
                form.BackColor = Color.FromArgb(40, 40, 40);

                var label = new Label { Text = "Ваше имя:", Location = new Point(20, 20), AutoSize = true, ForeColor = Color.White };
                var textBox = new TextBox { Location = new Point(20, 50), Width = 200, BackColor = Color.FromArgb(60, 60, 60), ForeColor = Color.White };
                var button = new Button { Text = "OK", Location = new Point(100, 80), DialogResult = DialogResult.OK, BackColor = Color.FromArgb(60, 60, 60), ForeColor = Color.White };

                form.Controls.Add(label);
                form.Controls.Add(textBox);
                form.Controls.Add(button);
                form.AcceptButton = button;

                return form.ShowDialog() == DialogResult.OK ? textBox.Text.Trim() : "";
            }
        }

        private void RecordsButton_Click(object sender, EventArgs e)
        {
            ShowRecords();
        }

        private void ShowRecords()
        {
            string recordsPath = "records.txt";
            string message = "РЕКОРДЫ:\n\n";

            if (File.Exists(recordsPath))
            {
                var lines = File.ReadAllLines(recordsPath);
                var records = new List<(string Name, int Score)>();
                foreach (var line in lines)
                {
                    var parts = line.Split('|');
                    if (parts.Length == 2 && int.TryParse(parts[1], out int score))
                        records.Add((parts[0], score));
                }
                var top = records.OrderByDescending(r => r.Score).Take(10);
                foreach (var r in top)
                    message += $"{r.Name}: {r.Score}\n";
            }
            else
            {
                message += "Нет записей.";
            }

            MessageBox.Show(message, "Рекорды", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W) wPressed = true;
            if (e.KeyCode == Keys.A) aPressed = true;
            if (e.KeyCode == Keys.S) sPressed = true;
            if (e.KeyCode == Keys.D) dPressed = true;
            if (e.KeyCode == Keys.Space) spacePressed = true;
            if (e.KeyCode == Keys.P) pPressed = true;
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W) wPressed = false;
            if (e.KeyCode == Keys.A) aPressed = false;
            if (e.KeyCode == Keys.S) sPressed = false;
            if (e.KeyCode == Keys.D) dPressed = false;
            if (e.KeyCode == Keys.Space) spacePressed = false;
            if (e.KeyCode == Keys.P) pPressed = false;
        }

        private void UpdateUI(GameEngine engine)
        {
            if (pPressed && !isPaused)
            {
                isPaused = true;
                engine.Pause();
                pPressed = false;
                var pauseOverlay = new Label
                {
                    Name = "PauseOverlay",
                    Text = "ПАУЗА\nНажмите P для продолжения",
                    Font = new Font("Arial", 16, FontStyle.Bold),
                    ForeColor = Color.White,
                    BackColor = Color.FromArgb(100, 60, 60, 60), 
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock = DockStyle.Fill,
                    Visible = true
                };
                this.Controls.Add(pauseOverlay);
                pauseOverlay.BringToFront();
            }
            else if (pPressed && isPaused)
            {
                var overlay = this.Controls.Find("PauseOverlay", false).FirstOrDefault();
                if (overlay != null)
                {
                    this.Controls.Remove(overlay);
                    overlay.Dispose();
                }
                engine.Resume();
                isPaused = false;
                pPressed = false;
            }

            if (isPaused) return;

            Direction? moveDir = null;
            if (wPressed) moveDir = Direction.Up;
            else if (sPressed) moveDir = Direction.Down;
            else if (aPressed) moveDir = Direction.Left;
            else if (dPressed) moveDir = Direction.Right;

            engine.HandleInput(moveDir, spacePressed);

            if (engine.Score != currentScore)
            {
                currentScore = engine.Score;
                scoreLabel.Text = $"Счёт: {currentScore}";
            }
        }

        public void GameOver(int score)
        {
            SaveRecord(playerName, score);
            MessageBox.Show($"Ваш счёт - {score} очка", "Конец", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Application.Restart();
        }

        private void SaveRecord(string name, int score)
        {
            try
            {
                File.AppendAllText("records.txt", $"{name}|{score}\n");
            }
            catch { }
        }
    }
}