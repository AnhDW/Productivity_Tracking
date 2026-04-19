using NAudio.Wave;
using System.Drawing;
using WebServerBL.Services.IServices;

namespace WebServerBL.Services
{
    public class SoundService : ISoundService
    {

        public void ClusterNumber(int number)
        {
            var clusterPath = SoundFilePath("cum.mp3");
            var numberPath = SoundFilePath($"{number}.mp3");
            using (var clusterFile = new AudioFileReader(clusterPath))
            using (var numberFile = new AudioFileReader(numberPath))
            using (var outputDevice = new WaveOutEvent())
            {
                outputDevice.Init(clusterFile);
                outputDevice.Play();

                while (outputDevice.PlaybackState == PlaybackState.Playing)
                {
                    System.Threading.Thread.Sleep(10);
                }

                outputDevice.Init(numberFile);
                outputDevice.Play();

                while (outputDevice.PlaybackState == PlaybackState.Playing)
                {
                    System.Threading.Thread.Sleep(500);
                }
            }
        }

        public void LightSignal(string color)
        {
            var colorPath = SoundFilePath($"{color}-on.mp3");
            using (var colorFile = new AudioFileReader(colorPath))
            using (var outputDevice = new WaveOutEvent())
            {
                outputDevice.Init(colorFile);
                outputDevice.Play();
                while (outputDevice.PlaybackState == PlaybackState.Playing)
                {
                    System.Threading.Thread.Sleep(500);
                }
            }
        }

        public void LineNumber(int number)
        {
            var linePath = SoundFilePath("chuyen.mp3");
            var numberPath = SoundFilePath($"{number}.mp3");
            using (var lineFile = new AudioFileReader(linePath))
            using (var numberFile = new AudioFileReader(numberPath))
            using (var outputDevice = new WaveOutEvent())
            {
                outputDevice.Init(lineFile);
                outputDevice.Play();

                while (outputDevice.PlaybackState == PlaybackState.Playing)
                {
                    System.Threading.Thread.Sleep(10);
                }

                outputDevice.Init(numberFile);
                outputDevice.Play();

                while (outputDevice.PlaybackState == PlaybackState.Playing)
                {
                    System.Threading.Thread.Sleep(500);
                }
            }
        }

        private string SoundFilePath(string nameFile)
        {
            var pathFile = Path.Combine("wwwroot", "lightSignalSounds", nameFile);
            if (!System.IO.File.Exists(pathFile))
            {
                return Path.Combine("wwwroot", "lightSignalSounds", "error");
            }
            return pathFile;
        }

        public void Start()
        {
            var startPath = SoundFilePath("dao_dau.mp3");
            using (var startFile = new AudioFileReader(startPath))
            using (var outputDevice = new WaveOutEvent())
            {
                outputDevice.Init(startFile);
                outputDevice.Play();
                while (outputDevice.PlaybackState == PlaybackState.Playing)
                {
                    System.Threading.Thread.Sleep(500);
                }
            }
        }
    }
}
