using System;
using System.Collections.Generic;
using System.Media;
using System.Runtime.CompilerServices;
using System.Text;
using NAudio.Wave;
namespace Test.Music
{

    public static class BgPlayer
    {
        private static IWavePlayer player;
        private static AudioFileReader reader;

        //private static SoundPlayer _player = new SoundPlayer();
        private static string path = Path.Combine(AppContext.BaseDirectory, "Music");
        static string[] files = Directory.GetFiles(path);

        public static void PlayBG()
        {
            
            if (files.Length > 0)
            {
                string randomFile = files[Random.Shared.Next(files.Length)];
                reader = new AudioFileReader(randomFile);
                player = new WaveOut();
                player.PlaybackStopped += (sender, args) =>
                {
                    if (reader != null && player != null)
                    {
                        reader.Position = 0;
                        player.Play();
                    }
                };

                player.Init(reader);
                player.Play();
            }
        }
        public static void playAudio(string filePath)
        {
            AudioFileReader reader1 = new AudioFileReader(filePath);
            IWavePlayer player1 = new WaveOut();

            if (File.Exists(filePath))
            {
                player1.Init(reader1);
                player1.Play();
            }
            else
            {
                Console.WriteLine($"File not found: {filePath}");
            }
        }
        public static void playAudioBall()
        {

            string filePath = Path.Combine(AppContext.BaseDirectory, "Audio/Ball", "throwin.wav");
            AudioFileReader reader1 = new AudioFileReader(filePath);
            IWavePlayer player1 = new WaveOut();
            if (File.Exists(filePath))
            {
                player1.Init(reader1);
                player1.Play();
            }
            else
            {
                Console.WriteLine($"File not found: {filePath}");
            }
        }
        public static void stopBG()
        {
            if (player != null)
            {
                player.Stop();
                player.Dispose();
                player = null;
            }
            if (reader != null)
            {
                reader.Dispose();
                reader = null;
            }
        }
    }
}
