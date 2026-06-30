namespace GlitchMazeExe.Managers
{
    public enum GameState { Playing, Won, Lost }

    public class GameManager
    {
        public GameState State { get; private set; }
        public int Lives { get; private set; }

        public GameManager()
        {
            State = GameState.Playing;
            Lives = 3;
        }

        public void LoseLife()
        {
            Lives--;
            if (Lives <= 0)
            {
                State = GameState.Lost;
            }
        }

        public void WinGame()
        {
            State = GameState.Won;
        }

        public void Reset()
        {
            Lives = 3;
            State = GameState.Playing;
        }
    }
}

