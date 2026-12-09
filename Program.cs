using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your name:");

            string name = Console.ReadLine();

            Console.WriteLine("Your name is: " + name);
            int age = 24;
            char grade = 'A';
            decimal price = 15.50m;
            bool isLoggedIn = true;
            string address = "Irbid";
            double temperature = 36.5;
            Console.WriteLine("age:" + age);
            Console.WriteLine("grade:" + grade);
            Console.WriteLine("price:" + price);
            Console.WriteLine("isLoggedIn:" + isLoggedIn);
            Console.WriteLine("address:" + address);
            Console.WriteLine("temperature:" + temperature);



        }
    }
}
