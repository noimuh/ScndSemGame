using System.Windows.Forms;

namespace GlitchMazeExe.Managers
{
    // InputManager handles keyboard input, keeping it separate from GameForm
    public class InputManager
    {
        private bool _moveLeft;
        private bool _moveRight;
        private bool _moveUp;
        private bool _moveDown;

        // DeltaX returns horizontal movement direction: -1, 0, or 1
        public int DeltaX
        {
            get
            {
                if (_moveLeft) return -1;
                if (_moveRight) return 1;
                return 0;
            }
        }

        // DeltaY returns vertical movement direction: -1, 0, or 1
        public int DeltaY
        {
            get
            {
                if (_moveUp) return -1;
                if (_moveDown) return 1;
                return 0;
            }
        }

        // Called on KeyDown event to track pressed keys
        public void KeyDown(Keys key)
        {
            if (key == Keys.Left) _moveLeft = true;
            if (key == Keys.Right) _moveRight = true;
            if (key == Keys.Up) _moveUp = true;
            if (key == Keys.Down) _moveDown = true;
        }

        // Called on KeyUp event to release keys
        public void KeyUp(Keys key)
        {
            if (key == Keys.Left) _moveLeft = false;
            if (key == Keys.Right) _moveRight = false;
            if (key == Keys.Up) _moveUp = false;
            if (key == Keys.Down) _moveDown = false;
        }

        // Resets all input flags (used on restart)
        public void Reset()
        {
            _moveLeft = _moveRight = _moveUp = _moveDown = false;
        }
    }
}

