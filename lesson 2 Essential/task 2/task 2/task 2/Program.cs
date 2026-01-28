using System;

namespace Task_2
{
    class Converter
    {
        double usd, eur, pln; 

        public Converter(double usd, double eur, double pln)
        {
            this.usd = usd;
            this.eur = eur;
            this.pln = pln;
        }

        public void ToUsd(double uahSum)
        {
            Console.WriteLine(uahSum / usd);
        }

        public void FromUsd(double usdSum)
        {
            Console.WriteLine(usdSum * usd);
        }

        public void ToEur(double uahSum)
        {
            Console.WriteLine(uahSum / eur);
        }

        public void FromEur(double eurSum)
        {
            Console.WriteLine(eurSum * eur);
        }

        public void ToPln(double uahSum)
        {
            Console.WriteLine(uahSum / pln);
        }

        public void FromPln(double plnSum)
        {
            Console.WriteLine(plnSum * pln);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Converter converter = new Converter(42.5, 45.2, 10.5);

            converter.ToUsd(1000);
            converter.FromPln(100);

            Console.ReadKey();
        }
    }
}