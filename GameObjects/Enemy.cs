using GlitchMazeExe.Interfaces;
using GlitchMazeExe.Managers;
using System.Drawing;

namespace GlitchMazeExe.GameObjects
{
    // Enemy is an abstract class — HorizontalEnemy and VerticalEnemy extend it (inheritance)
    public abstract class Enemy : GameObject, IMovable
    {
        protected int Speed = 1;
        protected int StepCount = 0;
        protected int MaxSteps;
        protected int Direction = 1;

        // TicksPerStep controls how many game loop ticks before enemy moves one tile.
        // Higher = slower. 1 = moves every tick, 2 = moves every 2nd tick, etc.
        protected int TicksPerStep;
        private int _tickAccumulator = 0;
        protected MapLoader Map;

        public Enemy(int startX, int startY, int maxSteps, int ticksPerStep = 1)
        {
            X = startX;
            Y = startY;
            MaxSteps = maxSteps;
            TicksPerStep = ticksPerStep;
        }

        public void SetMap(MapLoader map)
        {
            Map = map;
        }

        // Move() is throttled by TicksPerStep so enemy speed is controllable
        public void Move()
        {
            _tickAccumulator++;
            if (_tickAccumulator < TicksPerStep) return;
            _tickAccumulator = 0;
            DoMove();
        }

        // Each subclass implements actual movement direction — polymorphism
        protected abstract void DoMove();

        public abstract override void Draw(Graphics g);
    }
}

