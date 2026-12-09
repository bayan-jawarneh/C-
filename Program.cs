using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] fruits = {
    "Apple",
    "Banana",
    "Orange",
    "Mango",
    "Grape",
    "Kiwi"
};

            for (int i = 0; i < fruits.Length; i++)
            {
                Console.WriteLine("Index: " + i + " Fruit: " + fruits[i]);
            }

            Console.WriteLine("Total fruits: " + fruits.Length);
            int[] numbers = new int[5];

            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine("Enter number:");
                numbers[i] = Convert.ToInt32(Console.ReadLine());
            }

            Console.WriteLine("Original Array:");

            for (int i = 0; i < numbers.Length; i++)
            {
                Console.Write(numbers[i] + " ");
            }

            Array.Reverse(numbers);

            Console.WriteLine("\nReversed Array:");

            for (int i = 0; i < numbers.Length; i++)
            {
                Console.Write(numbers[i] + " ");
            }
            string[] colors = {
    "Red",
    "Blue",
    "Green",
    "Rose",
    "Yellow",
    "red",
    "Orange"
};

            int count = 0;

            for (int i = 0; i < colors.Length; i++)
            {
                if (colors[i].ToUpper().StartsWith("R"))
                {
                    count++;
                }
            }

            Console.WriteLine("Colors starting with R: " + count);
            int[] numberss = new int[6];

            int sum = 0;

            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine("Enter number:");
                numberss[i] = Convert.ToInt32(Console.ReadLine());

                sum = sum + numberss[i];
            }

            double average = (double)sum / numberss.Length;

            Array.Sort(numberss);

            Console.WriteLine("Sum: " + sum);
            Console.WriteLine("Average: " + average);
            Console.WriteLine("Min: " + numberss[0]);
            Console.WriteLine("Max: " + numbers[numberss.Length - 1]);

            Console.WriteLine("Sort:");

            for (int i = 0; i < numberss.Length; i++)
            {
                Console.Write(numberss[i] + " ");
            }
        }

    }

}
