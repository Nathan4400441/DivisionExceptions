using System;

namespace DivisionExceptions
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the first number: ");
            string input1 = Console.ReadLine();

            Console.Write("Enter the second number: ");
            string input2 = Console.ReadLine();

            DivideFromStrings(input1, input2);

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        static void DivideFromStrings(string a, string b)
        {
            try
            {
                int number1 = Convert.ToInt32(a);
                int number2 = Convert.ToInt32(b);

                int result = Divide(number1, number2);

                Console.WriteLine($"The result of {number1} divided by {number2} is: {result}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: One or both inputs are not valid whole numbers.");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Error: Division by zero is not allowed.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Error: Number is too large or too small.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected error occurred.");
                Console.WriteLine(ex.Message);
            }
        }

        static int Divide(int a, int b)
        {
            return a / b;
        }
    }
}