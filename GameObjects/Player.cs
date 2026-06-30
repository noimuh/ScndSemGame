using GlitchMazeExe.Interfaces;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace GlitchMazeExe.GameObjects
{
    // Player inherits common behavior from GameObject
    public class Player : GameObject, IMovable
    {
        public int Lives { get; private set; } = 3;

        // Wing flap animation counter
        private int _wingTick = 0;
        private bool _wingUp = true;

        public Player(int startX, int startY)
        {
            X = startX;
            Y = startY;
        }

        // Movement is handled by GameForm + InputManager
        public void Move() { }

        public void LoseLife() { Lives--; }

        public override void Draw(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int ts = TileSize;      // 24
            int px = X * ts;
            int py = Y * ts;
            int cx = px + ts / 2;  // center x
            int cy = py + ts / 2;  // center y

            // Animate wing flap
            _wingTick++;
            if (_wingTick >= 6) { _wingTick = 0; _wingUp = !_wingUp; }
            int wingOffset = _wingUp ? -3 : 1;

            // ── Outer neon glow ──────────────────────────────────
            g.FillEllipse(new SolidBrush(Color.FromArgb(40, 0, 220, 255)),
                px - 2, py - 2, ts + 4, ts + 4);

            // ── Wings ────────────────────────────────────────────
            // Left wing — sweeps back-left
            Point[] leftWing = {
                new Point(cx - 2,  cy),
                new Point(cx - 12, cy + wingOffset - 2),
                new Point(cx - 9,  cy + wingOffset + 3),
            };
            // Right wing — sweeps back-right
            Point[] rightWing = {
                new Point(cx + 2,  cy),
                new Point(cx + 12, cy + wingOffset - 2),
                new Point(cx + 9,  cy + wingOffset + 3),
            };
            g.FillPolygon(new SolidBrush(Color.FromArgb(0, 180, 220)), leftWing);
            g.FillPolygon(new SolidBrush(Color.FromArgb(0, 180, 220)), rightWing);
            // Wing highlight edge
            g.DrawPolygon(new Pen(Color.FromArgb(100, 0, 255, 255), 0.8f), leftWing);
            g.DrawPolygon(new Pen(Color.FromArgb(100, 0, 255, 255), 0.8f), rightWing);

            // ── Body — round cyan teardrop ────────────────────────
            g.FillEllipse(new SolidBrush(Color.FromArgb(0, 200, 255)),
                cx - 6, cy - 5, 12, 10);

            // ── Tail feathers ────────────────────────────────────
            Point[] tail = {
                new Point(cx - 4, cy + 4),
                new Point(cx,     cy + 9),
                new Point(cx + 4, cy + 4),
            };
            g.FillPolygon(new SolidBrush(Color.FromArgb(0, 160, 210)), tail);

            // ── Head ─────────────────────────────────────────────
            g.FillEllipse(new SolidBrush(Color.FromArgb(0, 220, 255)),
                cx - 5, cy - 10, 10, 9);

            // ── Crest (little spike on top of head) ──────────────
            Point[] crest = {
                new Point(cx,     cy - 10),
                new Point(cx + 2, cy - 15),
                new Point(cx + 4, cy - 10),
            };
            g.FillPolygon(new SolidBrush(Color.FromArgb(255, 220, 0)), crest);

            // ── Eye ──────────────────────────────────────────────
            g.FillEllipse(Brushes.White, cx + 1, cy - 9, 4, 4);
            g.FillEllipse(new SolidBrush(Color.FromArgb(20, 20, 60)),
                                                cx + 2, cy - 8, 2, 2);

            // ── Beak ─────────────────────────────────────────────
            Point[] beak = {
                new Point(cx + 5,  cy - 7),
                new Point(cx + 10, cy - 5),
                new Point(cx + 5,  cy - 4),
            };
            g.FillPolygon(new SolidBrush(Color.FromArgb(255, 200, 0)), beak);

            // ── Neon outline around body+head ────────────────────
            g.DrawEllipse(new Pen(Color.FromArgb(80, 0, 255, 255), 1f),
                cx - 6, cy - 5, 12, 10);
            g.DrawEllipse(new Pen(Color.FromArgb(60, 0, 255, 255), 0.8f),
                cx - 5, cy - 10, 10, 9);
        }
    }
}
