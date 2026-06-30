namespace GlitchMazeExe.Managers
{
    public class ScoreManager
    {
        public int Score { get; private set; }
        public int TotalCoins { get; private set; }

        public ScoreManager(int totalCoins)
        {
            Score = 0;
            TotalCoins = totalCoins;
        }

        public void AddPoints(int points)
        {
            Score += points;
        }

        public bool AllCoinsCollected()
        {
            return Score >= TotalCoins * 10;
        }

        public void Reset()
        {
            Score = 0;
        }
    }
}

