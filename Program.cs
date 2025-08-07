using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Even_or_Odd_Organizer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>();
            List<int> evenList = new List<int>();
            List<int> oddList = new List<int>();

            Console.WriteLine("Enter 12 numbers:");

            for (int i = 0; i < 12; i++)
            {
                Console.Write($"Number {i + 1}: ");
                if (int.TryParse(Console.ReadLine(), out int num))
                {
                    numbers.Add(num);
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a valid number.");
                    i--; 
                }
            }

            foreach (int num in numbers)
            {
                if (num % 2 == 0)
                {
                    evenList.Add(num);
                }
                else
                {
                    oddList.Add(num);
                }
            }

            Console.WriteLine("\nEven Numbers:");
            foreach (int even in evenList)
            {
                Console.WriteLine(even);
            }

            Console.WriteLine("\nOdd Numbers:");
            foreach (int odd in oddList)
            {
                Console.WriteLine(odd);
            }
        }
    }
}
