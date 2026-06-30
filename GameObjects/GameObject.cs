using GlitchMazeExe.Interfaces;
using System.Drawing;

namespace GlitchMazeExe.GameObjects
{
    // Abstract parent class for all game objects — demonstrates abstraction
    public abstract class GameObject : IDrawable, ICollidable
    {
        // Encapsulation: X and Y have public getters, settable from within the project
        public int X { get; set; }
        public int Y { get; set; }
        public int TileSize { get; protected set; } = 24;

        // Bounds computed from tile position — used by ICollidable
        public Rectangle Bounds
        {
            get
            {
                return new Rectangle(X * TileSize, Y * TileSize, TileSize, TileSize);
            }
        }

        // All subclasses must implement Draw (polymorphism via override)
        public abstract void Draw(Graphics g);

        // ICollidable implementation shared by all game objects
        public bool CollidesWith(Rectangle other)
        {
            return Bounds.IntersectsWith(other);
        }
    }
}

