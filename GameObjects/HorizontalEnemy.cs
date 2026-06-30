using System.Drawing;
using System.Drawing.Drawing2D;

namespace GlitchMazeExe.GameObjects
{
    // HorizontalEnemy — drawn as a neon snake, overrides Move() showing polymorphism
    public class HorizontalEnemy : Enemy
    {
        public HorizontalEnemy(int startX, int startY, int maxSteps, int ticksPerStep = 1)
            : base(startX, startY, maxSteps, ticksPerStep) { }

        protected override void DoMove()
        {
            int nextX = X + Direction * Speed;

            if (Map != null && !Map.IsWalkable(nextX, Y))
            {
                Direction *= -1;
                StepCount = 0;
                return;
            }

            X = nextX;
            StepCount++;

            if (StepCount >= MaxSteps)
            {
                Direction *= -1;
                StepCount = 0;
            }
        }

        // IMovable.Move() is handled by base class throttle — do not override here

        public override void Draw(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int px = X * TileSize;
            int py = Y * TileSize;
            int ts = TileSize; // 24

            // Facing direction: Direction=1 means moving right, -1 means left
            bool facingRight = (Direction == 1);

            // ── Outer danger glow ──────────────────────────────
            g.FillEllipse(new SolidBrush(Color.FromArgb(45, 0, 255, 80)),
                px - 3, py - 3, ts + 6, ts + 6);

            // ── Body — elongated horizontal oval ──────────────
            g.FillEllipse(new SolidBrush(Color.FromArgb(30, 180, 30)),
                px + 1, py + 6, ts - 2, ts - 12);

            // Scale pattern — two darker stripes across body
            using (var scalePen = new Pen(Color.FromArgb(80, 0, 120, 0), 1f))
            {
                g.DrawLine(scalePen, px + 5, py + 9, px + 5, py + ts - 7);
                g.DrawLine(scalePen, px + 11, py + 7, px + 11, py + ts - 5);
                g.DrawLine(scalePen, px + 17, py + 9, px + 17, py + ts - 7);
            }

            // ── Head — rounder, on the facing side ────────────
            int hx = facingRight ? px + ts - 10 : px + 1;
            g.FillEllipse(new SolidBrush(Color.FromArgb(50, 220, 50)),
                hx, py + 4, 12, ts - 8);

            // ── Eye (on the head side) ─────────────────────────
            int ex = facingRight ? px + ts - 6 : px + 4;
            g.FillEllipse(Brushes.White, ex, py + 7, 5, 5);
            g.FillEllipse(new SolidBrush(Color.FromArgb(255, 50, 50)),
                ex + 1, py + 8, 3, 3); // red slit pupil

            // ── Forked tongue ──────────────────────────────────
            int tx = facingRight ? px + ts - 1 : px;
            int txDir = facingRight ? 1 : -1;
            using (var tonguePen = new Pen(Color.FromArgb(255, 80, 80), 1f))
            {
                // Base of tongue
                g.DrawLine(tonguePen, tx, py + 11, tx + txDir * 4, py + 11);
                // Fork
                g.DrawLine(tonguePen, tx + txDir * 4, py + 11, tx + txDir * 7, py + 9);
                g.DrawLine(tonguePen, tx + txDir * 4, py + 11, tx + txDir * 7, py + 13);
            }

            // ── Tail — tapered on the opposite side ────────────
            int tailX = facingRight ? px : px + ts - 5;
            g.FillEllipse(new SolidBrush(Color.FromArgb(25, 150, 25)),
                tailX, py + 9, 6, ts - 18);

            // ── Neon border outline ────────────────────────────
            g.DrawEllipse(new Pen(Color.FromArgb(80, 255, 80), 1f),
                px + 1, py + 6, ts - 2, ts - 12);
        }
    }
}

