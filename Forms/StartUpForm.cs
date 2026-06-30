using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GlitchMazeExe.Forms
{
    public partial class StartupForm : Form
    {
        private Timer animTimer;
        private float titleOpacity = 0f;
        private bool fadingIn = true;

        public StartupForm()
        {
            InitializeComponent();
            SetupForm();
            StyleButtons();
            SetupAnimationTimer();
        }

        private void StyleButtons()
        {
            void Style(Button btn, string text)
            {
                btn.Text = text;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderColor = Color.FromArgb(0, 255, 180);
                btn.FlatAppearance.BorderSize = 1;
                btn.BackColor = Color.FromArgb(15, 0, 255, 180);
                btn.ForeColor = Color.FromArgb(0, 255, 180);
                btn.Font = new Font("Courier New", 13, FontStyle.Bold);
                btn.Cursor = Cursors.Hand;
            }
            Style(btnPlay, " > PLAY");
            Style(btnHowToPlay, "? HOW TO PLAY");
            Style(btnQuit, "X QUIT");
        }

        private void SetupForm()
        {
            this.Text = "GlitchMaze";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.Black;
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }

        private void SetupAnimationTimer()
        {
            animTimer = new Timer();
            animTimer.Interval = 30;
            animTimer.Tick += AnimTimer_Tick;
            animTimer.Start();
        }

        private void AnimTimer_Tick(object sender, EventArgs e)
        {
            if (fadingIn)
            {
                titleOpacity += 0.02f;
                if (titleOpacity >= 1f) { titleOpacity = 1f; fadingIn = false; }
            }
            else
            {
                titleOpacity -= 0.02f;
                if (titleOpacity <= 0.4f) { titleOpacity = 0.4f; fadingIn = true; }
            }
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Background — original youwin image with dark overlay
            g.DrawImage(Properties.Resources.MainBackground, 0, 0, this.Width, this.Height);
            g.FillRectangle(new SolidBrush(Color.FromArgb(140, 0, 0, 0)), this.ClientRectangle);

            // Grid overlay
            using (var gridPen = new Pen(Color.FromArgb(20, 0, 255, 180), 1f))
            {
                for (int x = 0; x < this.Width; x += 30)
                    g.DrawLine(gridPen, x, 0, x, this.Height);
                for (int y = 0; y < this.Height; y += 30)
                    g.DrawLine(gridPen, 0, y, this.Width, y);
            }

            // Glow behind title
            g.FillEllipse(new SolidBrush(Color.FromArgb(40, 0, 255, 180)), 150, 100, 500, 140);

            // Game title — pulsing teal
            using (var titleFont = new Font("Courier New", 52, FontStyle.Bold))
            using (var titleBrush = new SolidBrush(Color.FromArgb((int)(titleOpacity * 255), 0, 255, 180)))
            {
                g.DrawString("GLITCH MAZE", titleFont, titleBrush, 80, 120);
            }

            // Subtitle
            using (var subFont = new Font("Courier New", 13, FontStyle.Regular))
            using (var subBrush = new SolidBrush(Color.FromArgb(160, 180, 180, 180)))
            {
                g.DrawString("collect all coins · escape the maze · avoid enemies",
                    subFont, subBrush, 175, 220);
            }
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            animTimer.Stop();

            // Show level select first
            var levelSelect = new LevelSelectForm();
            if (levelSelect.ShowDialog() != DialogResult.OK)
            {
                // Player hit Back — return to menu
                animTimer.Start();
                return;
            }

            int chosenLevel = levelSelect.SelectedLevel;
            this.Hide();

            GameForm gameForm = new GameForm(chosenLevel); // ← pass chosen level
            gameForm.FormClosed += (s, args) =>
            {
                gameForm.Dispose();
                if (!this.IsDisposed)
                {
                    this.Show();
                    animTimer.Start();
                }
            };
            gameForm.Show();
        }

        private void btnHowToPlay_Click(object sender, EventArgs e)
        {
            HowToPlayForm howTo = new HowToPlayForm();
            howTo.ShowDialog();
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }


        private void StartUpForm_Load(object sender, EventArgs e)
        {

        }
    }
}
