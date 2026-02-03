using System;

namespace Task_3
{
    interface IPlayable
    {
        void Play();
        void Pause();
        void Stop();
    }

    interface IRecodable
    {
        void Record();
        void Pause();
        void Stop();
    }

    class Player : IPlayable, IRecodable
    {
        public void Play()
        {
            Console.WriteLine("Play melody");
        }

        public void Record()
        {
            Console.WriteLine("Start recording");
        }

        void IPlayable.Pause()
        {
            Console.WriteLine("Pause melody");
        }

        void IPlayable.Stop()
        {
            Console.WriteLine("Stop melody");
        }

        void IRecodable.Pause()
        {
            Console.WriteLine("Pause recording");
        }

        void IRecodable.Stop()
        {
            Console.WriteLine("Stop recording");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Player player = new Player();


            Console.WriteLine("--- Testing Playback ---");
            IPlayable playable = player;
            playable.Play();
            playable.Pause();
            playable.Stop();

            Console.WriteLine("\n--- Testing Recording ---");
            IRecodable recodable = player;
            recodable.Record();
            recodable.Pause();
            recodable.Stop();

            Console.ReadKey();
        }
    }
}