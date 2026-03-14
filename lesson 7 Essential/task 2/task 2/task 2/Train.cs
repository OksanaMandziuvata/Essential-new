using System;

namespace Task2
{
    public struct Train
    {
        private string destination;
        private int trainNumber;
        private DateTime departureTime;

        public Train(string destination, int trainNumber, DateTime departureTime)
        {
            this.destination = destination;
            this.trainNumber = trainNumber;
            this.departureTime = departureTime;
        }

        public string Destination => destination;
        public int TrainNumber => trainNumber;
        public DateTime DepartureTime => departureTime;
    }
}