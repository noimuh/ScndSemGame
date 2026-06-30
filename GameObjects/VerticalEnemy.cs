using System.Drawing;
using System.Drawing.Drawing2D;

namespace GlitchMazeExe.GameObjects
{
    // VerticalEnemy — drawn as a neon scorpion, overrides Move() showing polymorphism
    public class VerticalEnemy : Enemy
    {
        public VerticalEnemy(int startX, int startY, int maxSteps, int ticksPerStep = 1)
            : base(startX, startY, maxSteps, ticksPerStep) { }

        protected override void DoMove()
        {
            int nextY = Y + Direction * Speed;

            // If map is available, check wall before moving
            if (Map != null && !Map.IsWalkable(X, nextY))
            {
                Direction *= -1; // hit a wall — reverse
                StepCount = 0;
                return;
            }

            Y = nextY;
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

            // Direction: 1 = moving down, -1 = moving up
            bool facingDown = (Direction == 1);

            // ── Outer orange danger glow ───────────────────────
            g.FillEllipse(new SolidBrush(Color.FromArgb(50, 255, 100, 0)),
                px - 3, py - 3, ts + 6, ts + 6);

            // ── Body — central oval ────────────────────────────
            g.FillEllipse(new SolidBrush(Color.FromArgb(200, 90, 0)),
                px + 6, py + 4, ts - 12, ts - 8);

            // ── Segmented tail curling upward/downward ─────────
            // tail tip (the stinger end) curves to the opposite of facing
            int tailTipY = facingDown ? py + 1 : py + ts - 3;
            int tailMidY = facingDown ? py + 5 : py + ts - 7;

            using (var tailPen = new Pen(Color.FromArgb(220, 100, 0), 2f))
            {
                // Tail base from body
                g.DrawLine(tailPen, px + ts / 2, py + ts / 2,
                                    px + ts / 2 + 4, tailMidY);
                // Tail curves over
                g.DrawLine(tailPen, px + ts / 2 + 4, tailMidY,
                                    px + ts / 2, tailTipY);
            }

            // Stinger dot
            g.FillEllipse(new SolidBrush(Color.FromArgb(255, 60, 0)),
                px + ts / 2 - 2, tailTipY - 2, 5, 5);

            // ── Claws — two small triangles on the facing side ─
            int clawY = facingDown ? py + ts - 6 : py + 2;

            // Left claw
            Point[] leftClaw = {
                new Point(px + 3,      clawY + 3),
                new Point(px + 3,      clawY),
                new Point(px + 7,      clawY + 2),
            };
            // Right claw
            Point[] rightClaw = {
                new Point(px + ts - 3,  clawY + 3),
                new Point(px + ts - 3,  clawY),
                new Point(px + ts - 7,  clawY + 2),
            };
            g.FillPolygon(new SolidBrush(Color.FromArgb(230, 110, 0)), leftClaw);
            g.FillPolygon(new SolidBrush(Color.FromArgb(230, 110, 0)), rightClaw);

            // ── Four legs — pairs on each side of body ─────────
            using (var legPen = new Pen(Color.FromArgb(180, 80, 0), 1f))
            {
                int mid = py + ts / 2;
                // Left legs
                g.DrawLine(legPen, px + 6, mid - 3, px + 1, mid - 7);
                g.DrawLine(legPen, px + 6, mid + 1, px + 1, mid + 5);
                // Right legs
                g.DrawLine(legPen, px + ts - 6, mid - 3, px + ts - 1, mid - 7);
                g.DrawLine(legPen, px + ts - 6, mid + 1, px + ts - 1, mid + 5);
            }

            // ── Head ───────────────────────────────────────────
            int headY = facingDown ? py + ts - 11 : py + 2;
            g.FillEllipse(new SolidBrush(Color.FromArgb(220, 100, 0)),
                px + 7, headY, ts - 14, 9);

            // ── Two eyes ───────────────────────────────────────
            g.FillEllipse(Brushes.White, px + 8, headY + 2, 4, 4);
            g.FillEllipse(Brushes.White, px + ts - 12, headY + 2, 4, 4);
            g.FillEllipse(new SolidBrush(Color.FromArgb(255, 30, 0)), px + 9, headY + 3, 2, 2);
            g.FillEllipse(new SolidBrush(Color.FromArgb(255, 30, 0)), px + ts - 11, headY + 3, 2, 2);

            // ── Neon orange outline on body ────────────────────
            g.DrawEllipse(new Pen(Color.FromArgb(255, 140, 0), 1f),
                px + 6, py + 4, ts - 12, ts - 8);
        }
    }
}

