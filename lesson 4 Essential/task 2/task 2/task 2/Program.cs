using System;

namespace Task_2
{
    class Program
    {
        static void Main(string[] args)
        {
            Redactor redactor = new Redactor();

            Console.WriteLine("Enter file name (e.g., test.xml):");
            string name = Console.ReadLine();

            redactor.ChooseDocument(name);
            redactor.Open();
            redactor.Create();
            redactor.Change();
            redactor.Save();

            Console.ReadKey();
        }
    }
}