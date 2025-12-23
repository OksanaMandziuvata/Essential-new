using System;

namespace Task_4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Triangle");
            Point a = new Point("A", 0, 0);
            Point b = new Point("B", 0, 4);
            Point c = new Point("C", 3, 0);

            Figure triangle = new Figure(a, b, c);
            triangle.PerimeterCalculator();

            Console.WriteLine("\nTetragon");
            Point p1 = new Point("A", 0, 0);
            Point p2 = new Point("B", 0, 5);
            Point p3 = new Point("C", 5, 5);
            Point p4 = new Point("D", 5, 0);

            Figure square = new Figure(p1, p2, p3, p4);
            square.PerimeterCalculator();

            Console.ReadKey();
        }
    }
}