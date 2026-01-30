using System;

namespace Task_3
{
    class Vehicle
    {
        readonly int xLocation;
        public int XLocation
        {
            get { return xLocation; }
        }

        readonly int yLocation;
        public int YLocation
        {
            get { return yLocation; }
        }

        readonly uint price;
        public uint Price
        {
            get { return price; }
        }

        readonly uint speed;
        public uint Speed
        {
            get { return speed; }
        }

        readonly uint year;
        public uint Year
        {
            get { return year; }
        }

        public Vehicle(int xLocation, int yLocation, uint price, uint speed, uint year)
        {
            this.xLocation = xLocation;
            this.yLocation = yLocation;
            this.price = price;
            this.speed = speed;
            this.year = year;
        }

        public Vehicle(uint price, uint speed, uint year)
            : this(0, 0, price, speed, year)
        {
        }

        public virtual void ShowInfo()
        {
            Console.WriteLine($"Location: ({XLocation}, {YLocation})");
            Console.WriteLine($"Price: {Price}");
            Console.WriteLine($"Speed: {Speed}");
            Console.WriteLine($"Year: {Year}");
        }
    }

    class Car : Vehicle
    {
        public Car(int xLocation, int yLocation, uint price, uint speed, uint year)
            : base(xLocation, yLocation, price, speed, year)
        {
        }
        public Car(uint price, uint speed, uint year)
            : base(price, speed, year)
        {
        }

        public override void ShowInfo()
        {
            Console.WriteLine("\n--- Car ---");
            base.ShowInfo();
        }
    }

    class Ship : Vehicle
    {
        public Ship(int xLocation, int yLocation, uint price, uint speed, uint year)
            : base(xLocation, yLocation, price, speed, year)
        {
        }
        public Ship(uint price, uint speed, uint year)
            : base(price, speed, year)
        {
        }

        private int passengers;
        public int Passengers
        {
            get { return passengers; }
            set
            {
                if (value < 0)
                    Console.WriteLine("Error: Passengers count cannot be negative.");
                else
                    passengers = value;
            }
        }

        private string port;
        public string Port
        {
            get
            {
                if (port == null) return "Port not set";
                return port;
            }
            set
            {
                if (value == null)
                    Console.WriteLine("Error: Port cannot be null.");
                else
                    port = value;
            }
        }

        public override void ShowInfo()
        {
            Console.WriteLine("\n--- Ship ---");
            base.ShowInfo();
            Console.WriteLine($"Passengers: {Passengers}");
            Console.WriteLine($"Port: {Port}");
        }
    }

    class Plane : Vehicle
    {
        public Plane(int xLocation, int yLocation, uint price, uint speed, uint year)
            : base(xLocation, yLocation, price, speed, year)
        {
        }
        public Plane(uint price, uint speed, uint year)
            : base(price, speed, year)
        {
        }

        public int Hight { get; set; }

        private int passengers;
        public int Passengers
        {
            get { return passengers; }
            set
            {
                if (value < 0)
                    Console.WriteLine("Error: Passengers count cannot be negative.");
                else
                    passengers = value;
            }
        }

        public override void ShowInfo()
        {
            Console.WriteLine("\n--- Plane ---");
            base.ShowInfo();
            Console.WriteLine($"Height: {Hight}");
            Console.WriteLine($"Passengers: {Passengers}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Car myCar = new Car(10, 20, 15000, 220, 2022);

            Ship myShip = new Ship(0, 0, 5000000, 40, 2010);
            myShip.Passengers = 200;
            myShip.Port = "Odessa";

            Plane myPlane = new Plane(100, 200, 12000000, 900, 2023);
            myPlane.Hight = 10000;
            myPlane.Passengers = 150;

            myCar.ShowInfo();
            myShip.ShowInfo();
            myPlane.ShowInfo();

            Console.WriteLine("\nTesting validation:");
            myShip.Passengers = -50;

            Console.ReadKey();
        }
    }
}