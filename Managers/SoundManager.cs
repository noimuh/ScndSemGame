using System.IO;
using System.Media;

namespace GlitchMazeExe.Managers
{
    public static class SoundManager
    {
        public static void PlayCoin()
        {
            PlaySound(Properties.Resources.pickupCoin);
        }

        public static void PlayOuch()
        {
            PlaySound(Properties.Resources.hitsound);
        }

        public static void PlayHit()
        {
            PlaySound(Properties.Resources.hitsound);
        }

        public static void PlayWin()
        {
            PlaySound(Properties.Resources.WinSound);
        }

        public static void PlayLose()
        {
            PlaySound(Properties.Resources.loseFahh);
        }

        private static void PlaySound(UnmanagedMemoryStream soundData)
        {
            if (soundData == null)
            {
                return;
            }

            try
            {
                soundData.Position = 0;

                SoundPlayer player = new SoundPlayer(soundData);
                player.Play();
            }
            catch
            {
                // Sound error should not crash the game
            }
        }
    }
}