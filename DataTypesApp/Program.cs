using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTypesApp
{
    class DataTypesProgram
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the pieces of apple: ");
            int pieces = int.Parse(Console.ReadLine());

            Console.Write($"Enter total price of {pieces} apple(s): ");
            double totalPrice = double.Parse(Console.ReadLine());

            Console.WriteLine($"The total price of {pieces} apple(s) is {totalPrice}");

            Console.WriteLine($"The value of original price is {totalPrice}");

            int convertedPrice = (int)totalPrice;
            Console.WriteLine($"The value of converted price is {convertedPrice}");

            Console.WriteLine("Press any key to exit.....");
            Console.ReadKey();
        }
    }
}