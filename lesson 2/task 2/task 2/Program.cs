using System;
using FirstNamespace;

namespace Lesson2Homework
{
    class Program
    {
        static void Main(string[] args)
        {
            MyClass1 instance1 = new MyClass1();
            instance1.ShowMessage1();

            SecondNamespace.MyClass2 instance2 = new SecondNamespace.MyClass2();
            instance2.ShowMessage2();

            Console.ReadKey();
        }
    }
}

namespace FirstNamespace
{
    class MyClass1
    {
        public void ShowMessage1()
        {
            Console.WriteLine("i method with MyClass1");
        }
    }
}

namespace SecondNamespace
{
    class MyClass2
    {
        public void ShowMessage2()
        {
            Console.WriteLine("i method with MyClass2");
        }
    }
}