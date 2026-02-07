using System;

namespace Task_4
{
    class Article
    {
        private double price;

        public string Name { get; private set; }
        public string Shop { get; set; }

        public double Price
        {
            set
            {
                if (value >= 0)
                    price = value;
                else
                    Console.WriteLine("Price cannot be negative.");
            }
            get { return price; }
        }

        public Article(string name, string shop, double price)
        {
            Name = name;
            Shop = shop;
            Price = price;
        }

        public string Info()
        {
            return string.Format("{0} from {1} price: {2} UAH.", Name, Shop, Price);
        }
    }

    class Store
    {
        private Article[] articles;

        public Store(int size)
        {
            articles = new Article[Math.Abs(size)];
        }

        public string this[int index]
        {
            get
            {
                if (index >= 0 && index < articles.Length)
                {
                    return articles[index] != null ? articles[index].Info() : "Empty slot.";
                }
                return "Error: Index out of range.";
            }
        }

       
        public void AddArticle(Article value, int index)
        {
            if (index >= 0 && index < articles.Length)
                articles[index] = value;
            else
                Console.WriteLine("Error: Attempt to write outside the array bounds.");
        }

        public string this[string index]
        {
            get
            {
                for (int i = 0; i < articles.Length; i++)
                {
                    if (articles[i] != null && articles[i].Name.Equals(index, StringComparison.OrdinalIgnoreCase))
                        return articles[i].Info();
                }

                return string.Format("\"{0}\" is out of stock.", index);
            }
        }

        public void Show()
        {
            Console.WriteLine("--- Store Inventory ---");
            for (int i = 0; i < articles.Length; i++)
            {
                if (articles[i] != null)
                    Console.WriteLine(articles[i].Info());
            }
        }

        public void Sort()
        {
            for (int i = 0; i < articles.Length; i++)
            {
                for (int q = 0; q < articles.Length; q++)
                {
                    if (articles[i] != null && articles[q] != null)
                    {
                        if (articles[i].Price <= articles[q].Price)
                        {
                            Article temp = articles[i];
                            articles[i] = articles[q];
                            articles[q] = temp;
                        }
                    }
                }
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Store myStore = new Store(3);

            myStore.AddArticle(new Article("Laptop", "Rozetka", 45000), 0);
            myStore.AddArticle(new Article("Phone", "Fokstrot", 25000), 1);
            myStore.AddArticle(new Article("Headphones", "Apple", 3500), 2);

            myStore.Show();

            Console.WriteLine("\nSorting by price...");
            myStore.Sort();
            myStore.Show();

            Console.WriteLine("\nEnter product name to search:");
            string searchName = Console.ReadLine();
            Console.WriteLine(myStore[searchName]);

            Console.WriteLine("\nTrying to access index 1:");
            Console.WriteLine(myStore[1]);

            Console.ReadKey();
        }
    }
}