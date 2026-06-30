using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GlitchMazeExe.Forms
{
    public partial class WinForm : Form
    {
        private int _finalScore;
        private Timer _animTimer;
        private float _glowPulse = 0f;
        private bool _pulseUp = true;
        private float _scanY = 0f;

        public WinForm(int finalScore)
        {
            InitializeComponent();
            _finalScore = finalScore;
            SetupForm();
            SetupButtons();
            StartPulse();
        }

        private void SetupForm()
        {
            this.Text = "You Win! — GlitchMaze";
            this.Size = new Size(600, 420);
            this.BackColor = Color.Black;
            this.DoubleBuffered = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
        }

        private void StartPulse()
        {
            _animTimer = new Timer { Interval = 30 };
            _animTimer.Tick += (s, e) =>
            {
                _glowPulse += _pulseUp ? 0.03f : -0.03f;
                if (_glowPulse >= 1f) _pulseUp = false;
                if (_glowPulse <= 0f) _pulseUp = true;
                _scanY = (_scanY + 2f) % this.Height;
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
                    BackColor = Color.FromArgb(20, 0, 255, 180),
                    ForeColor = Color.FromArgb(0, 255, 180),
                    Font = new Font("Courier New", 10, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderColor = Color.FromArgb(0, 255, 180);
                btn.Click += handler;
                this.Controls.Add(btn);
            }

            MakeButton("> PLAY AGAIN", 50, (s, e) => { _animTimer.Stop(); this.DialogResult = DialogResult.Retry; this.Close(); });
            MakeButton("^ MAIN MENU", 225, (s, e) => { _animTimer.Stop(); this.DialogResult = DialogResult.Cancel; this.Close(); });
            MakeButton("X QUIT", 400, (s, e) => Application.Exit());
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Background using youwin image
            g.DrawImage(Properties.Resources.win, 0, 0, this.Width, this.Height);
            g.FillRectangle(new SolidBrush(Color.FromArgb(175, 0, 0, 0)), this.ClientRectangle);

            // Grid overlay
            using (var gp = new Pen(Color.FromArgb(12, 0, 255, 180), 1f))
            {
                for (int x = 0; x < this.Width; x += 30) g.DrawLine(gp, x, 0, x, this.Height);
                for (int y = 0; y < this.Height; y += 30) g.DrawLine(gp, 0, y, this.Width, y);
            }

            // Scanline
            using (var sb = new SolidBrush(Color.FromArgb(15, 0, 255, 180)))
                g.FillRectangle(sb, 0, (int)_scanY, this.Width, 5);

            // Glow ellipse — pulsing
            int glowAlpha = (int)(40 + _glowPulse * 70);
            g.FillEllipse(new SolidBrush(Color.FromArgb(glowAlpha, 0, 255, 180)), 60, 30, 480, 180);

            // YOU WIN!
            using (var f = new Font("Courier New", 52, FontStyle.Bold))
            {
                // Shadow
                g.DrawString("YOU WIN!", f, new SolidBrush(Color.FromArgb(60, 120, 255, 200)), 68, 68);
                // Main
                g.DrawString("YOU WIN!", f, new SolidBrush(Color.FromArgb(0, 255, 180)), 65, 65);
            }

            // Score
            using (var f = new Font("Courier New", 20))
                g.DrawString($"Final Score:  {_finalScore:D6}", f, new SolidBrush(Color.FromArgb(255, 220, 0)), 140, 190);

            // Subtitle
            using (var f = new Font("Courier New", 11))
                g.DrawString("all coins collected  ·  maze escaped", f,
                    new SolidBrush(Color.FromArgb(110, 200, 200, 200)), 150, 250);

            // Separator line
            g.DrawLine(new Pen(Color.FromArgb(60, 0, 255, 180), 1f), 40, 300, 560, 300);
        }
        private void WinForm_Load(object sender, EventArgs e)
        {

        }
    }
}
