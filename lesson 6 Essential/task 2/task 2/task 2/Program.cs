using System;

namespace Task_2
{
    class Book
    {
        private string _content = "C# programming is great. Static classes are useful. Nested classes are also important.";
        private int _lastIndex = 0;

        public void FindNext(string str)
        {
            Console.WriteLine($"\nSearching for: '{str}'");

            int index = _content.IndexOf(str, _lastIndex, StringComparison.OrdinalIgnoreCase);

            if (index != -1)
            {
                Console.WriteLine($"Found at position: {index}");
                _lastIndex = index + str.Length;
            }
            else
            {
                Console.WriteLine("No more matches found or text not present.");
                _lastIndex = 0;
            }
        }
    }

    static class FindAndReplaceManager
    {
        private static Book _currentBook = new Book();

        public static void FindNext(string str)
        {
            _currentBook.FindNext(str);
        }
    }

    class Program
    {
        static void Main()
        {

            FindAndReplaceManager.FindNext("classes");
            FindAndReplaceManager.FindNext("classes");
            FindAndReplaceManager.FindNext("classes"); 

            Console.ReadKey();
        }
    }
}