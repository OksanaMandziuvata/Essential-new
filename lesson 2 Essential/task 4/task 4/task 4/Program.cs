using System;

namespace Task_4
{
    class Invoice
    {
        public readonly int account = 0;
        public readonly string customer = null;
        public readonly string provider = null;

        public string Article { get; set; }
        public int Quantity { get; set; }

        public Invoice(int account, string customer, string provider)
        {
            this.account = account;
            this.customer = customer;
            this.provider = provider;
        }

        public void CostCalculation(bool needVat)
        {
            double cost;
            switch (Article.ToLower())
            {
                case "laptop":
                    cost = 5400;
                    break;
                case "sd-card": 
                    cost = 30;
                    break;
                case "usb-hub": 
                    cost = 12;
                    break;
                default:
                    Console.WriteLine("No information about this product.");
                    return;
            }

            if (needVat)
            {
                cost = cost * 1.2;
            }

            Console.WriteLine($"Product: {Article}");
            Console.WriteLine($"Total payment: {cost * Quantity}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Invoice invoice = new Invoice(12345, "Alex", "Rozetka");

            invoice.Article = "laptop";
            invoice.Quantity = 1;

            invoice.CostCalculation(true);

            invoice.Article = "usb-hub";
            invoice.Quantity = 3;
            invoice.CostCalculation(false);

            Console.ReadKey();
        }
    }
}