using System;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace GlitchMazeExe.Forms
{
    // HowToPlayForm — themed instruction screen with simple drawn icons
    public partial class HowToPlayForm : Form
    {
        private Button _btnClose;

        public HowToPlayForm()
        {
            SetupForm();
            SetupCloseButton();
        }

        private void SetupForm()
        {
            this.Text = "How to Play — GlitchMaze";
            this.Size = new Size(520, 480);
            this.BackColor = Color.Black;
            this.DoubleBuffered = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
        }

        private void SetupCloseButton()
        {
            _btnClose = new Button();
            _btnClose.Text = "> OK, GOT IT";
            _btnClose.Size = new Size(200, 44);
            _btnClose.Location = new Point(160, 398);
            _btnClose.FlatStyle = FlatStyle.Flat;
            _btnClose.FlatAppearance.BorderColor = Color.FromArgb(0, 255, 180);
            _btnClose.BackColor = Color.FromArgb(15, 0, 255, 180);
            _btnClose.ForeColor = Color.FromArgb(0, 255, 180);
            _btnClose.Font = new Font("Courier New", 11, FontStyle.Bold);
            _btnClose.Cursor = Cursors.Hand;
            _btnClose.Click += new EventHandler(BtnClose_Click);
            this.Controls.Add(_btnClose);
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Dark background
            g.FillRectangle(new SolidBrush(Color.FromArgb(8, 8, 18)), this.ClientRectangle);

            // Neon grid
            Pen gridPen = new Pen(Color.FromArgb(18, 0, 255, 180), 1f);
            for (int x = 0; x < this.Width; x += 30)
            {
                g.DrawLine(gridPen, x, 0, x, this.Height);
            }
            for (int y = 0; y < this.Height; y += 30)
            {
                g.DrawLine(gridPen, 0, y, this.Width, y);
            }

            // Title
            Font titleFont = new Font("Courier New", 20, FontStyle.Bold);
            g.DrawString("HOW TO PLAY", titleFont,
                new SolidBrush(Color.FromArgb(0, 255, 180)), 130, 22);

            // Underline
            g.DrawLine(new Pen(Color.FromArgb(0, 255, 180), 1.5f), 30, 60, 490, 60);

            // Instructions with small drawn icons
            int startY = 78;
            int rowH = 52;

            DrawRow(g, 0, startY + rowH * 0,
                DrawArrowKeys,
                "ARROW KEYS",
                "Move the player through the maze");

            DrawRow(g, 1, startY + rowH * 1,
                DrawCoinIcon,
                "COLLECT ALL COINS",
                "Pick up every gold coin to unlock the exit");

            DrawRow(g, 2, startY + rowH * 2,
                DrawEnemyIcon,
                "AVOID ENEMIES",
                "Red snake and orange scorpion — don't touch them!");

            DrawRow(g, 3, startY + rowH * 3,
                DrawHeartsIcon,
                "3 LIVES",
                "Lose a heart every time an enemy hits you");

            DrawRow(g, 4, startY + rowH * 4,
                DrawExitIcon,
                "REACH THE EXIT",
                "Gate glows teal when all coins are collected");

            // Bottom tip
            g.DrawLine(new Pen(Color.FromArgb(40, 0, 255, 180), 1f), 30, 375, 490, 375);
            Font tipFont = new Font("Courier New", 9);
            g.DrawString("TIP: watch the compass arrow in the HUD — it always points to the exit!",
                tipFont, new SolidBrush(Color.FromArgb(120, 180, 180, 180)), 28, 380);
        }

        // Draws one instruction row: icon area + bold label + description
        private void DrawRow(Graphics g, int index, int y,
            Action<Graphics, int, int> drawIcon, string label, string desc)
        {
            Color rowColor = (index % 2 == 0)
                ? Color.FromArgb(12, 0, 255, 180)
                : Color.FromArgb(8, 120, 0, 255);

            g.FillRectangle(new SolidBrush(rowColor), 25, y, 470, 46);

            // Draw the icon into the left 46x46 box
            drawIcon(g, 30, y + 5);

            // Label
            Font labelFont = new Font("Courier New", 10, FontStyle.Bold);
            g.DrawString(label, labelFont,
                new SolidBrush(Color.FromArgb(0, 255, 180)), 88, y + 6);

            // Description
            Font descFont = new Font("Courier New", 8);
            g.DrawString(desc, descFont,
                new SolidBrush(Color.FromArgb(190, 200, 200, 200)), 88, y + 26);
        }

        // ── Small icons drawn with GDI+ ─────────────────────────────

        private void DrawArrowKeys(Graphics g, int x, int y)
        {
            // Four small squares representing arrow keys
            Brush kb = new SolidBrush(Color.FromArgb(0, 200, 255));
            Pen kp = new Pen(Color.White, 0.8f);
            // Up
            g.FillRectangle(kb, x + 14, y, 14, 11);
            g.DrawRectangle(kp, x + 14, y, 14, 11);
            g.DrawString("▲", new Font("Arial", 6), Brushes.White, x + 16, y + 1);
            // Left
            g.FillRectangle(kb, x, y + 13, 14, 11);
            g.DrawRectangle(kp, x, y + 13, 14, 11);
            g.DrawString("◄", new Font("Arial", 6), Brushes.White, x + 2, y + 14);
            // Down
            g.FillRectangle(kb, x + 14, y + 13, 14, 11);
            g.DrawRectangle(kp, x + 14, y + 13, 14, 11);
            g.DrawString("▼", new Font("Arial", 6), Brushes.White, x + 16, y + 14);
            // Right
            g.FillRectangle(kb, x + 28, y + 13, 14, 11);
            g.DrawRectangle(kp, x + 28, y + 13, 14, 11);
            g.DrawString("►", new Font("Arial", 6), Brushes.White, x + 30, y + 14);
        }

        private void DrawCoinIcon(Graphics g, int x, int y)
        {
            // Gold coin with glow
            g.FillEllipse(new SolidBrush(Color.FromArgb(40, 255, 200, 0)),
                x + 6, y + 2, 28, 28);
            g.FillEllipse(new SolidBrush(Color.FromArgb(255, 200, 0)),
                x + 9, y + 5, 22, 22);
            g.FillEllipse(new SolidBrush(Color.FromArgb(100, 255, 255, 200)),
                x + 11, y + 7, 10, 10);
            g.DrawEllipse(new Pen(Color.FromArgb(200, 160, 0), 1f),
                x + 9, y + 5, 22, 22);
            g.DrawString("$", new Font("Courier New", 9, FontStyle.Bold),
                new SolidBrush(Color.FromArgb(180, 100, 0)), x + 14, y + 10);
        }

        private void DrawEnemyIcon(Graphics g, int x, int y)
        {
            // Red danger square with "E" — like enemy in game
            g.FillEllipse(new SolidBrush(Color.FromArgb(50, 255, 0, 0)),
                x + 4, y + 2, 32, 30);
            g.FillRectangle(new SolidBrush(Color.FromArgb(220, 30, 30)),
                x + 7, y + 5, 26, 24);
            g.DrawRectangle(new Pen(Color.FromArgb(255, 100, 100), 1.5f),
                x + 7, y + 5, 26, 24);
            g.DrawString("E", new Font("Courier New", 12, FontStyle.Bold),
                Brushes.White, x + 13, y + 9);
        }

        private void DrawHeartsIcon(Graphics g, int x, int y)
        {
            // Three small hearts
            Color[] heartColors = {
                Color.FromArgb(255, 60, 100),
                Color.FromArgb(255, 60, 100),
                Color.FromArgb(255, 60, 100)
            };
            for (int i = 0; i < 3; i++)
            {
                int hx = x + 2 + i * 14;
                int hy = y + 8;
                g.FillEllipse(new SolidBrush(heartColors[i]), hx, hy, 8, 8);
                g.FillEllipse(new SolidBrush(heartColors[i]), hx + 8, hy, 8, 8);
                Point[] tri = {
                    new Point(hx,      hy + 6),
                    new Point(hx + 8,  hy + 14),
                    new Point(hx + 16, hy + 6)
                };
                g.FillPolygon(new SolidBrush(heartColors[i]), tri);
            }
        }

        private void DrawExitIcon(Graphics g, int x, int y)
        {
            // Glowing teal portal square
            g.FillEllipse(new SolidBrush(Color.FromArgb(60, 0, 255, 180)),
                x + 3, y + 1, 34, 32);
            g.FillRectangle(new SolidBrush(Color.FromArgb(0, 180, 120)),
                x + 8, y + 5, 24, 24);
            g.DrawRectangle(new Pen(Color.FromArgb(0, 255, 180), 1.5f),
                x + 8, y + 5, 24, 24);
            g.DrawString("X", new Font("Courier New", 10, FontStyle.Bold),
                new SolidBrush(Color.White), x + 13, y + 10);
        }

        private void HowToPlayForm_Load(object sender, EventArgs e)
        {

        }
    }
}
