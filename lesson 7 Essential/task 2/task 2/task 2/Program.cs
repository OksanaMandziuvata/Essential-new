using System;

namespace Task2
{
    class Program
    {
        static void Main()
        {
            var trains = new Train[2];

            Console.WriteLine("Please enter train information:");
            Console.WriteLine(new string('-', 50));
            TrainManager.FillArray(trains);

            Console.WriteLine(new string('-', 50));
            Console.WriteLine("Sorted train list (by number):");
            Console.WriteLine(new string('-', 50));

            TrainManager.Sort(trains);
            TrainManager.ShowAll(trains);

            Console.WriteLine(new string('-', 50));

            Console.Write("Enter train number to search: ");
            if (int.TryParse(Console.ReadLine(), out int searchNum))
            {
                Console.WriteLine(new string('-', 50));
                TrainManager.Search(trains, searchNum);
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a numeric train number.");
            }

            Console.ReadKey();
        }
    }
}