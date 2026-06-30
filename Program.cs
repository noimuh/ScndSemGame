using GlitchMazeExe.Forms;
using System;
using System.Windows.Forms;

namespace GlitchMazeExe
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new StartupForm());
        }
    }
}