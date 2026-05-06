using System;

namespace ConsoleAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Multiply by 50
            // Using 'long' to handle inputs larger than 10,000,000 as requested
            Console.WriteLine("Enter a number to multiply by 50:");
            long num1 = Convert.ToInt64(Console.ReadLine());
            Console.WriteLine("Result: " + (num1 * 50));

            // 2. Add 25
            Console.WriteLine("\nEnter a number to add 25 to:");
            int num2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Result: " + (num2 + 25));

            // 3. Divide by 12.5
            // Using 'double' because the divisor is a decimal
            Console.WriteLine("\nEnter a number to divide by 12.5:");
            double num3 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Result: " + (num3 / 12.5));

            // 4. Check if greater than 50
            // This prints a boolean (True/False) result
            Console.WriteLine("\nEnter a number to check if it is greater than 50:");
            int num4 = Convert.ToInt32(Console.ReadLine());
            bool isGreater = num4 > 50;
            Console.WriteLine("Is it greater than 50? " + isGreater);

            // 5. Remainder after dividing by 7
            // The % operator finds the remainder (modulus)
            Console.WriteLine("\nEnter a number to find the remainder after dividing by 7:");
            int num5 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Remainder: " + (num5 % 7));

            // Closing message and keeping the console open
            Console.WriteLine("\nTask complete. Press any key to exit.");
            Console.ReadLine();
        }
    }
}