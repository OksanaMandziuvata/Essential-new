using System;

namespace HomeworkLesson1
{
    class MyClassA
    {
        public string textA;

        public void PrintToConsole()
        {
            Console.WriteLine("Клас A повідомляє: " + textA);
        }
    }

    class MyClassB
    {
        public string textB;

        public void ShowMessage()
        {
            Console.WriteLine("Клас B повідомляє: " + textB);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            MyClassA instanceA = new MyClassA();

            instanceA.textA = "Hello from Class A!";

            instanceA.PrintToConsole();

            Console.WriteLine("----------------");

            MyClassB instanceB = new MyClassB();

            instanceB.textB = "Hello from Class B!";

            instanceB.ShowMessage();

            Console.ReadKey();
        }
    }
}