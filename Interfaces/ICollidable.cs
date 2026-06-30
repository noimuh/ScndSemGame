using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlitchMazeExe.Interfaces
{
    public interface ICollidable
    {
        bool CollidesWith(System.Drawing.Rectangle other);
    }
}

