using System;

namespace Task_3
{
    class Employee
    {
        string lastName;
        string firstName;

        public Employee(string lastName, string firstName)
        {
            this.lastName = lastName;
            this.firstName = firstName;
        }

        public void CalculateSalary(string position, int experience)
        {
            double salary = 0;

            switch (position.ToLower())
            {
                case "manager":
                    salary = 20000;
                    break;
                case "developer":
                    salary = 40000;
                    break;
                case "director":
                    salary = 60000;
                    break;
                default:
                    salary = 10000;
                    break;
            }

            if (experience >= 2 && experience < 5)
            {
                salary = salary + 2000;
            }
            else if (experience >= 5)
            {
                salary = salary + 5000;
            }

            double tax = salary * 0.195;

            Console.WriteLine("------ Employee Information ------");
            Console.WriteLine("Last Name: " + lastName);
            Console.WriteLine("First Name: " + firstName);
            Console.WriteLine("Position: " + position);
            Console.WriteLine("Experience: " + experience + " years");
            Console.WriteLine("Salary: " + salary);
            Console.WriteLine("Tax: " + tax);
            Console.WriteLine("----------------------------------\n");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Employee emp1 = new Employee("Oksana", "Mandziuvata");
            emp1.CalculateSalary("Developer", 6);

            Employee emp2 = new Employee("Sophia", "Shelep");
            emp2.CalculateSalary("Manager", 1);

            Console.ReadKey();
        }
    }
}