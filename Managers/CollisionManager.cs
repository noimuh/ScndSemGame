using GlitchMazeExe.GameObjects;
using System.Collections.Generic;

namespace GlitchMazeExe.Managers
{
    // CollisionManager handles all collision checks, keeping them out of GameForm
    public class CollisionManager
    {
        // Returns true if two GameObjects occupy the same tile
        public bool HasCollision(GameObject a, GameObject b)
        {
            return a.X == b.X && a.Y == b.Y;
        }

        // Returns the first uncollected coin the player is standing on, or null
        public Coin GetCollectedCoin(Player player, List<Coin> coins)
        {
            foreach (var coin in coins)
            {
                if (!coin.Collected && coin.X == player.X && coin.Y == player.Y)
                    return coin;
            }
            return null;
        }

        // Returns the first enemy the player is colliding with, or null
        public Enemy GetCollidingEnemy(Player player, List<Enemy> enemies)
        {
            foreach (var enemy in enemies)
            {
                if (HasCollision(player, enemy))
                    return enemy;
            }
            return null;
        }
    }
}
