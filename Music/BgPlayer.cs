using System;
using System.Collections.Generic;
using System.Media;
using System.Runtime.CompilerServices;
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
        public static void playAudio(string filePath)
        {
            
            if (File.Exists(filePath))
            {
                SoundPlayer player = new SoundPlayer(filePath);
                player.Play();
            }
            else
            {
                Console.WriteLine($"File not found: {filePath}");
            }
        }
        public static void playAudioBall()
        {
            string filePath = Path.Combine(AppContext.BaseDirectory, "Audio/Ball", "throwin.wav");
            if (File.Exists(filePath))
            {
                SoundPlayer player = new SoundPlayer(filePath);
                player.Play();
            }
            else
            {
                Console.WriteLine($"File not found: {filePath}");
            }
        }
    }
}
