using System;

namespace Task_4
{
    
    static class Extension
    {
        static public void SortUp(this int[] array)
        {
            for (int i = 0; i < array.Length; i++)
            {
                for (int j = i + 1; j < array.Length; j++)
                {
                    if (array[i] > array[j])
                    {
                        int temp = array[j];
                        array[j] = array[i];
                        array[i] = temp;
                    }
                }
            }
        }
    }

    class Program
    {
        static void Main()
        {
            int[] array = { 1, 5, 0, 2, 3, 7, 8, 9, 6 };

            array.SortUp();

            Console.WriteLine("Sorted array:");
            foreach (int a in array)
            {
                Console.Write(a + " ");
            }

            Console.ReadKey();
        }
    }
}