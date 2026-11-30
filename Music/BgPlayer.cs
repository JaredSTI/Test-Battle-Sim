using System;
using System.Collections.Generic;
using System.Media;
using System.Text;

namespace Test.Music
{
    public static class BgPlayer
    {
        //private static SoundPlayer _player = new SoundPlayer();
        private static string path = Path.Combine(AppContext.BaseDirectory, "Music");
        static string[] files = Directory.GetFiles(path);

        public static void PlayBG()
        {
            
            if (files.Length > 0)
            {
                string randomFile = files[Random.Shared.Next(files.Length)];
                SoundPlayer _player = new SoundPlayer(randomFile);
                _player.PlayLooping();
                Console.WriteLine($"Selected file: {randomFile}");
            }
        }
    }
}
