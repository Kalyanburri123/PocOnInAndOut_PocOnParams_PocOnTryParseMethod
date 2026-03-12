using System;
namespace PocOnTryParsemethod
{
    class Program
    {
        public static void Main(string[] args)
        {
            int Age;
            Console.WriteLine("Enter your age:");

            // TryParse attempts to convert the user input string into an integer without any exception.
            // It returns true or false instead of throwing exceptions.
            // The loop will continue until the user enters a valid integer.
            while (!int.TryParse(Console.ReadLine(),out Age))   
            { 
                Console.WriteLine("Please enter a valid integer:");
            }
            Console.WriteLine("Your age is: "+Age);
        }
    }
}