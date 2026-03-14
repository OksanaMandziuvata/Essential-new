using System;
using System.Diagnostics;

namespace Task2
{
    public static class TrainManager
    {
        public static void Sort(Train[] trains)
        {
            for (int i = 0; i < trains.Length - 1; i++)
            {
                for (int j = i + 1; j < trains.Length; j++)
                {
                    if (trains[i].TrainNumber > trains[j].TrainNumber)
                    {
                        Train temp = trains[i];
                        trains[i] = trains[j];
                        trains[j] = temp;
                    }
                }
            }
        }

        public static void Search(Train[] trains, int searchNumber)
        {
            bool found = false;
            for (int i = 0; i < trains.Length; i++)
            {
                if (trains[i].TrainNumber == searchNumber)
                {
                    Console.WriteLine("Train No: {0} | Destination: {1} | Departure Time: {2:HH:mm}",
                        trains[i].TrainNumber, trains[i].Destination, trains[i].DepartureTime);
                    found = true;
                }
            }
            if (!found)
                Console.WriteLine("Train with number {0} not found!", searchNumber);
        }

        public static void FillArray(Train[] trains)
        {
            for (int i = 0; i < trains.Length; i++)
            {
                Console.WriteLine($"Entry #{i + 1}:");

                Console.Write("Enter destination: ");
                string dest = Console.ReadLine();
                dest = string.IsNullOrEmpty(dest) ? "Unknown" : dest;

                Console.Write("Enter train number: ");
                string numInput = Console.ReadLine();
                int num = string.IsNullOrEmpty(numInput) ? 0 : Convert.ToInt32(numInput);

                Console.Write("Enter departure time (HH:mm): ");
                string timeInput = Console.ReadLine();
                DateTime time = string.IsNullOrEmpty(timeInput) ? DateTime.Now : DateTime.Parse(timeInput);

                trains[i] = new Train(dest, num, time);
                Console.WriteLine();
            }
        }

        public static void ShowAll(Train[] trains)
        {
            foreach (var t in trains)
            {
                Console.WriteLine("Train No: {0,-5} | To: {1,-15} | Time: {2:HH:mm}",
                    t.TrainNumber, t.Destination, t.DepartureTime);
            }
        }
    }
}