using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GlitchMazeExe.Forms
{
    public partial class LevelSelectForm : Form
    {
        public int SelectedLevel { get; private set; } = 0; // 0 = cancelled

        public LevelSelectForm()
        {
            InitializeComponent();
            SetupForm();
            SetupButtons();
        }

        private void SetupForm()
        {
            this.Text = "Select Level — GlitchMaze";
            this.Size = new Size(600, 420);
            this.BackColor = Color.Black;
            this.DoubleBuffered = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
        }

        private void SetupButtons()
        {
            // Level 1 button
            var btnLevel1 = new Button
            {
                Text = "LEVEL 1\nThe Glitch Maze",
                Size = new Size(180, 80),
                Location = new Point(60, 220),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(15, 0, 255, 180),
                ForeColor = Color.FromArgb(0, 255, 180),
                Font = new Font("Courier New", 11, FontStyle.Bold),
                Cursor = Cursors.Hand,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };
            btnLevel1.FlatAppearance.BorderColor = Color.FromArgb(0, 255, 180);
            btnLevel1.FlatAppearance.BorderSize = 2;
            btnLevel1.Click += (s, e) =>
            {
                SelectedLevel = 1;
                this.DialogResult = DialogResult.OK;
                this.Close();
            };

            // Level 2 button
            var btnLevel2 = new Button
            {
                Text = "LEVEL 2\nThe Deep Maze",
                Size = new Size(180, 80),
                Location = new Point(280, 220),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(15, 255, 180, 0),
                ForeColor = Color.FromArgb(255, 200, 0),
                Font = new Font("Courier New", 11, FontStyle.Bold),
                Cursor = Cursors.Hand,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };
            btnLevel2.FlatAppearance.BorderColor = Color.FromArgb(255, 200, 0);
            btnLevel2.FlatAppearance.BorderSize = 2;
            btnLevel2.Click += (s, e) =>
            {
                SelectedLevel = 2;
                this.DialogResult = DialogResult.OK;
                this.Close();
            };

            // Back button
            var btnBack = new Button
            {
                Text = "< BACK",
                Size = new Size(120, 40),
                Location = new Point(240, 330),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(15, 150, 150, 150),
                ForeColor = Color.FromArgb(180, 180, 180),
                Font = new Font("Courier New", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderColor = Color.FromArgb(100, 100, 100);
            btnBack.Click += (s, e) =>
            {
                SelectedLevel = 0;
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };

            this.Controls.AddRange(new Control[] { btnLevel1, btnLevel2, btnBack });
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Background
            g.DrawImage(Properties.Resources.MainBackground, 0, 0, this.Width, this.Height);
            g.FillRectangle(new SolidBrush(Color.FromArgb(160, 0, 0, 0)), this.ClientRectangle);

            // Title
            using (var f = new Font("Courier New", 32, FontStyle.Bold))
                g.DrawString("SELECT LEVEL", f,
                    new SolidBrush(Color.FromArgb(0, 255, 180)), 90, 60);

            // Subtitle
            using (var f = new Font("Courier New", 11))
                g.DrawString("choose your challenge", f,
                    new SolidBrush(Color.FromArgb(120, 200, 200, 200)), 215, 110);

            // Level 1 card background
            g.FillRectangle(new SolidBrush(Color.FromArgb(30, 0, 255, 180)),
                50, 155, 200, 140);
            g.DrawRectangle(new Pen(Color.FromArgb(0, 255, 180), 1f),
                50, 155, 200, 140);

            // Level 1 info
            using (var f = new Font("Courier New", 9))
            {
                g.DrawString("3 enemies", f, new SolidBrush(Color.FromArgb(150, 200, 200, 200)), 70, 162);
                g.DrawString("Normal speed", f, new SolidBrush(Color.FromArgb(150, 200, 200, 200)), 70, 178);
                g.DrawString("★ BEGINNER", f, new SolidBrush(Color.FromArgb(0, 200, 120)), 70, 194);
            }

            // Level 2 card background
            g.FillRectangle(new SolidBrush(Color.FromArgb(30, 255, 200, 0)),
                270, 155, 200, 140);
            g.DrawRectangle(new Pen(Color.FromArgb(255, 200, 0), 1f),
                270, 155, 200, 140);

            // Level 2 info
            using (var f = new Font("Courier New", 9))
            {
                g.DrawString("6 enemies", f, new SolidBrush(Color.FromArgb(150, 200, 200, 200)), 290, 162);
                g.DrawString("Faster speed", f, new SolidBrush(Color.FromArgb(150, 200, 200, 200)), 290, 178);
                g.DrawString("★★ ADVANCED", f, new SolidBrush(Color.FromArgb(255, 180, 0)), 290, 194);
            }

            // Separator line
            g.DrawLine(new Pen(Color.FromArgb(40, 0, 255, 180), 1f), 40, 145, 560, 145);
        }
    }
}