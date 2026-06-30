using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace GlitchMazeExe.HUD
{
    // HUD displays lives, score, and coin progress in neon dashboard style
    public class HUD
    {
        private int _maxLives;

        public HUD(int maxLives = 3)
        {
            _maxLives = maxLives;
        }

        public void Draw(Graphics g, int lives, int score, int totalCoins, int collectedCoins)
        {
            // HUD background panel
            g.FillRectangle(new SolidBrush(Color.FromArgb(210, 5, 5, 18)), 0, 0, 800, 80);
            g.DrawLine(new Pen(Color.FromArgb(60, 0, 255, 180), 1.5f), 0, 79, 800, 79);

            DrawLives(g, lives);
            DrawScore(g, score);
            DrawCoins(g, collectedCoins, totalCoins);
            DrawTitle(g);
        }

        private void DrawLives(Graphics g, int lives)
        {
            // "LIVES" label
            using (var f = new Font("Courier New", 9, FontStyle.Bold))
                g.DrawString("LIVES", f, new SolidBrush(Color.FromArgb(140, 180, 180, 180)), 12, 10);

            // Draw heart icons for lives
            for (int i = 0; i < _maxLives; i++)
            {
                Color c = (i < lives) ? Color.FromArgb(255, 60, 100) : Color.FromArgb(60, 40, 40, 50);
                int hx = 12 + i * 28;
                int hy = 28;
                DrawHeart(g, hx, hy, 22, c);
            }

            // Numeric backup
            using (var f = new Font("Courier New", 9))
                g.DrawString($"{lives}/{_maxLives}", f,
                    new SolidBrush(Color.FromArgb(160, 220, 220, 220)), 16, 58);
        }

        private void DrawHeart(Graphics g, int x, int y, int size, Color c)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int s = size;
            // Simple heart using two rectangles and a diamond trick
            g.FillEllipse(new SolidBrush(c), x, y, s / 2, s / 2);
            g.FillEllipse(new SolidBrush(c), x + s / 2, y, s / 2, s / 2);
            Point[] tri = {
                new Point(x,           y + s / 2 - 2),
                new Point(x + s / 2,   y + s),
                new Point(x + s,       y + s / 2 - 2)
            };
            g.FillPolygon(new SolidBrush(c), tri);
        }

        private void DrawScore(Graphics g, int score)
        {
            int cx = 220;

            using (var f = new Font("Courier New", 9, FontStyle.Bold))
                g.DrawString("SCORE", f, new SolidBrush(Color.FromArgb(140, 180, 180, 180)), cx, 10);

            using (var f = new Font("Courier New", 22, FontStyle.Bold))
                g.DrawString($"{score:D6}", f, new SolidBrush(Color.FromArgb(255, 220, 0)), cx, 28);
        }

        private void DrawCoins(Graphics g, int collected, int total)
        {
            int cx = 420;

            using (var f = new Font("Courier New", 9, FontStyle.Bold))
                g.DrawString("COINS", f, new SolidBrush(Color.FromArgb(140, 180, 180, 180)), cx, 10);

            using (var f = new Font("Courier New", 20, FontStyle.Bold))
                g.DrawString($"{collected} / {total}", f,
                    new SolidBrush(collected == total ? Color.FromArgb(0, 255, 180) : Color.White),
                    cx, 30);

            // Coin progress bar
            int bx = cx, by = 58, bw = 180, bh = 10;
            g.FillRectangle(new SolidBrush(Color.FromArgb(50, 50, 50, 50)), bx, by, bw, bh);
            if (total > 0)
            {
                float pct = (float)collected / total;
                int fillW = (int)(bw * pct);
                Color barColor = (collected == total)
                    ? Color.FromArgb(0, 255, 180)
                    : Color.FromArgb(255, 200, 0);
                g.FillRectangle(new SolidBrush(barColor), bx, by, fillW, bh);
            }
            g.DrawRectangle(new Pen(Color.FromArgb(80, 150, 150, 150), 1f), bx, by, bw, bh);
        }

        private void DrawTitle(Graphics g)
        {
            // Small title in top-right corner
            using (var f = new Font("Courier New", 16, FontStyle.Bold))
                g.DrawString("GLITCH MAZE", f,
                    new SolidBrush(Color.FromArgb(120, 0, 255, 180)), 580, 10);
        }

        // Draws a compass arrow pointing from the player toward the exit
        public void DrawExitArrow(Graphics g, int playerX, int playerY, int exitX, int exitY, bool exitUnlocked)
        {
            int cx = 755; // center X of compass widget in HUD
            int cy = 38;  // center Y
            int radius = 28;

            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Background circle
            g.FillEllipse(new SolidBrush(Color.FromArgb(80, 10, 10, 30)),
                cx - radius, cy - radius, radius * 2, radius * 2);
            g.DrawEllipse(new Pen(Color.FromArgb(80, 100, 100, 160), 1f),
                cx - radius, cy - radius, radius * 2, radius * 2);

            // Cardinal tick marks
            using (var tickPen = new Pen(Color.FromArgb(40, 150, 150, 180), 1f))
            {
                for (int deg = 0; deg < 360; deg += 90)
                {
                    double rad = deg * System.Math.PI / 180.0;
                    int ix = (int)(cx + System.Math.Cos(rad) * (radius - 4));
                    int iy = (int)(cy + System.Math.Sin(rad) * (radius - 4));
                    int ox = (int)(cx + System.Math.Cos(rad) * (radius - 1));
                    int oy = (int)(cy + System.Math.Sin(rad) * (radius - 1));
                    g.DrawLine(tickPen, ix, iy, ox, oy);
                }
            }

            Color arrowColor = exitUnlocked
                ? Color.FromArgb(0, 255, 180)   // bright teal when exit is open
                : Color.FromArgb(255, 200, 0);  // gold when still locked

            // Direction vector from player to exit
            float dx = exitX - playerX;
            float dy = exitY - playerY;
            float dist = (float)System.Math.Sqrt(dx * dx + dy * dy);

            if (dist > 0.5f)
            {
                float nx = dx / dist;
                float ny = dy / dist;

                float tipX = cx + nx * (radius - 4);
                float tipY = cy + ny * (radius - 4);
                float baseX = cx - nx * (radius - 12);
                float baseY = cy - ny * (radius - 12);
                float perpX = -ny * 5f;
                float perpY = nx * 5f;

                Point[] arrowHead = {
                    new Point((int)tipX, (int)tipY),
                    new Point((int)(baseX + perpX), (int)(baseY + perpY)),
                    new Point((int)(baseX - perpX), (int)(baseY - perpY)),
                };
                g.FillPolygon(new SolidBrush(arrowColor), arrowHead);
                g.DrawLine(new Pen(Color.FromArgb(160, arrowColor.R, arrowColor.G, arrowColor.B), 1.5f),
                    cx, cy, (int)baseX, (int)baseY);

                // Distance in tiles (approximate)
                int tiles = (int)dist;
                using (var f = new Font("Courier New", 7))
                    g.DrawString($"{tiles}t", f,
                        new SolidBrush(Color.FromArgb(140, 200, 200, 200)),
                        cx - 8, cy - 6);
            }

            // Label
            string label = exitUnlocked ? "EXIT!" : "EXIT";
            using (var f = new Font("Courier New", 7, exitUnlocked ? System.Drawing.FontStyle.Bold : System.Drawing.FontStyle.Regular))
                g.DrawString(label, f, new SolidBrush(arrowColor), cx - 13, cy + radius + 3);
        }
    }
}

