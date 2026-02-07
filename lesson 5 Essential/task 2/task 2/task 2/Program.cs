using System;

namespace Task_2
{
    class MyArray
    {
        private int[] array;

        public MyArray(int n)
        {
            array = new int[Math.Abs(n)];
            Random random = new Random();
            Console.WriteLine("Array elements:");
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = random.Next(0, 40);
                Console.Write("{0} ", array[i]);
            }
            Console.WriteLine();
        }

        public void MinMax()
        {
            int min = array[0];
            int max = array[0];
            foreach (int value in array)
            {
                if (value > max) max = value;
                if (value < min) min = value;
            }
            Console.WriteLine($"Max = {max}; Min = {min}");
        }

        public int GetSum()
        {
            int sum = 0;
            foreach (int value in array)
            {
                sum += value;
            }
            return sum;
        }

        public void ShowStatistics()
        {
            int sum = GetSum();
            double average = (double)sum / array.Length;

            Console.WriteLine($"Sum = {sum}");
            Console.WriteLine($"Average = {average:F2}");
        }

        public void ShowOddValues()
        {
            Console.WriteLine("Odd values:");
            bool found = false;
            foreach (int value in array)
            {
                if (value % 2 != 0)
                {
                    Console.Write("{0} ", value);
                    found = true;
                }
            }
            if (!found) Console.Write("None");
            Console.WriteLine();
        }
    }

    class Program
    {
        static void Main()
        {
            Console.Write("Enter array size: ");
            if (int.TryParse(Console.ReadLine(), out int size))
            {
                MyArray myArr = new MyArray(size);
                myArr.MinMax();
                myArr.ShowStatistics();
                myArr.ShowOddValues();
            }

            Console.ReadKey();
        }
    }
}