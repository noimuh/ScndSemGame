using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GlitchMazeExe.Forms
{
    public partial class LoseForm : Form
    {
        private int _finalScore;
        private Timer _animTimer;
        private float _flicker = 1f;
        private bool _flickerDown = true;
        private float _scanY = 0f;

        public LoseForm(int finalScore)
        {
            InitializeComponent();
            _finalScore = finalScore;
            SetupForm();
            SetupButtons();
            StartFlicker();
        }

        private void SetupForm()
        {
            this.Text = "Game Over — GlitchMaze";
            this.Size = new Size(600, 420);
            this.BackColor = Color.Black;
            this.DoubleBuffered = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
        }

        private void StartFlicker()
        {
            _animTimer = new Timer { Interval = 40 };
            _animTimer.Tick += (s, e) =>
            {
                _flicker += _flickerDown ? -0.04f : 0.04f;
                if (_flicker <= 0.45f) _flickerDown = false;
                if (_flicker >= 1f) _flickerDown = true;
                _scanY = (_scanY + 3f) % this.Height;
                this.Invalidate();
            };
            _animTimer.Start();
        }

        private void SetupButtons()
        {
            void MakeButton(string text, int x, EventHandler handler)
            {
                var btn = new Button
                {
                    Text = text,
                    Size = new Size(160, 46),
                    Location = new Point(x, 316),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(20, 255, 0, 200),
                    ForeColor = Color.FromArgb(255, 0, 200),
                    Font = new Font("Courier New", 10, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderColor = Color.FromArgb(255, 0, 200);
                btn.Click += handler;
                this.Controls.Add(btn);
            }

            MakeButton("> TRY AGAIN", 50, (s, e) => { _animTimer.Stop(); this.DialogResult = DialogResult.Retry; this.Close(); });
            MakeButton("^ MAIN MENU", 225, (s, e) => { _animTimer.Stop(); this.DialogResult = DialogResult.Cancel; this.Close(); });
            MakeButton("X QUIT", 400, (s, e) => Application.Exit());
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Background
            g.DrawImage(Properties.Resources.lose, 0, 0, this.Width, this.Height);
            g.FillRectangle(new SolidBrush(Color.FromArgb(175, 0, 0, 0)), this.ClientRectangle);

            // Scanline
            using (var sb = new SolidBrush(Color.FromArgb(18, 255, 0, 0)))
                g.FillRectangle(sb, 0, (int)_scanY, this.Width, 5);

            // Red danger glow
            g.FillEllipse(new SolidBrush(Color.FromArgb(70, 180, 0, 180)), 50, 25, 500, 200);

            // GAME OVER
            int alpha = (int)(_flicker * 255);
            using (var f = new Font("Courier New", 48, FontStyle.Bold))
            {
                g.DrawString("GAME OVER", f, new SolidBrush(Color.FromArgb(Math.Max(0, alpha - 60), 100, 0, 100)), 63, 68);
                g.DrawString("GAME OVER", f, new SolidBrush(Color.FromArgb(alpha, 255, 0, 220)), 60, 65);
            }

            // Score
            using (var f = new Font("Courier New", 20))
                g.DrawString($"Final Score:  {_finalScore:D6}", f, new SolidBrush(Color.White), 145, 188);

            // Subtitle
            using (var f = new Font("Courier New", 11))
                g.DrawString("all lives lost  ·  better luck next time", f,
                    new SolidBrush(Color.FromArgb(100, 200, 200, 200)), 130, 250);

            // Separator line
            g.DrawLine(new Pen(Color.FromArgb(20, 255, 0, 220), 1f), 40, 300, 560, 300);
        }

        private void LoseForm_Load(object sender, EventArgs e)
        {

        }
    }
}
