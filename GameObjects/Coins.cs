using GlitchMazeExe.Interfaces;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace GlitchMazeExe.GameObjects
{
    // Coin inherits from GameObject (inheritance) and implements ICollidable (interface)
    public class Coin : GameObject, ICollidable
    {
        public bool Collected { get; private set; } = false;

        public Coin(int x, int y)
        {
            X = x;
            Y = y;
            TileSize = 24;
        }

        public void Collect()
        {
            Collected = true;
        }

        public override void Draw(Graphics g)
        {
            if (Collected) return;

            g.SmoothingMode = SmoothingMode.AntiAlias;
            int padding = 7;
            int px = X * TileSize + padding;
            int py = Y * TileSize + padding;
            int size = TileSize - padding * 2;

            // Subtle outer glow
            g.FillEllipse(new SolidBrush(Color.FromArgb(40, 255, 220, 0)),
                px - 2, py - 2, size + 4, size + 4);

            // Gold coin body
            g.FillEllipse(new SolidBrush(Color.FromArgb(255, 200, 0)), px, py, size, size);

            // Inner highlight
            g.FillEllipse(new SolidBrush(Color.FromArgb(100, 255, 255, 200)),
                px + 2, py + 2, size / 2, size / 2);

            // Border
            g.DrawEllipse(new Pen(Color.FromArgb(200, 160, 0), 1f), px, py, size, size);
        }
    }
}

