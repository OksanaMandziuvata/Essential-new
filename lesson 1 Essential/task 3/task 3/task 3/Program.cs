using System;

namespace Task_3
{
    class Title
    {
        readonly string title;

        public Title(string title)
        {
            this.title = title;
        }

        public void Show()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Title: " + title);
            Console.ResetColor();
        }
    }

    class Author
    {
        readonly string author;

        public Author(string author)
        {
            this.author = author;
        }

        public void Show()
        {
            Console.ForegroundColor = ConsoleColor.Green; 
            Console.WriteLine("Author: " + author);
            Console.ResetColor();
        }
    }

    class Content
    {
        readonly string content;

        public Content(string content)
        {
            this.content = content;
        }

        public void Show()
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Content: " + content);
            Console.ResetColor();
        }
    }

    class Book
    {
        Title title;
        Author author;
        Content content;

        public Book(string titleText, string authorText, string contentText)
        {
            this.title = new Title(titleText);
            this.author = new Author(authorText);
            this.content = new Content(contentText);
        }

        public void Show()
        {
            title.Show();
            author.Show();
            content.Show();
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("enter the title of the book");
            string t = Console.ReadLine();

            Console.WriteLine("enter the author");
            string a = Console.ReadLine();

            Console.WriteLine("enter the сontent ");
            string c = Console.ReadLine();

            Book myBook = new Book(t, a, c);

            Console.WriteLine("\nresult");
            
            myBook.Show();

            Console.ReadKey();
        }
    }
}