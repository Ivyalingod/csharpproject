using System;

namespace CSharpTasks
{
    class Task4
    {
        static void Main(string[] args)
        {
            char continueChoice = 'Y';

            while (continueChoice == 'Y' || continueChoice == 'y')
            {
                Console.WriteLine("Press any following key to perform an arithmetic operation:");
                Console.WriteLine("1 - Addition");
                Console.WriteLine("2 - Subtraction");
                Console.WriteLine("3 - Multiplication");
                Console.WriteLine("4 - Division");

                Console.Write("Enter your choice: ");
                int choice = int.Parse(Console.ReadLine());

                Console.Write("Enter Value 1: ");
                double value1 = double.Parse(Console.ReadLine());

                Console.Write("Enter Value 2: ");
                double value2 = double.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.WriteLine($"{value1} + {value2} = {Add(value1, value2)}");
                        break;

                    case 2:
                        Console.WriteLine($"{value1} - {value2} = {Subtract(value1, value2)}");
                        break;

                    case 3:
                        Console.WriteLine($"{value1} * {value2} = {Multiply(value1, value2)}");
                        break;

                    case 4:
                        if (value2 != 0)
                        {
                            Console.WriteLine($"{value1} / {value2} = {Divide(value1, value2)}");
                        }
                        else
                        {
                            Console.WriteLine("Error: Division by zero is not allowed.");
                        }
                        break;

                    default:
                        Console.WriteLine("Invalid operation choice.");
                        break;
                }

                Console.Write("Do you want to continue again (Y/N)? ");
                continueChoice = Console.ReadLine()[0];
                Console.WriteLine();
            }
        }

        // Separate methods for arithmetic operations
        static double Add(double a, double b)
        {
            return a + b;
        }

        static double Subtract(double a, double b)
        {
            return a - b;
        }

        static double Multiply(double a, double b)
        {
            return a * b;
        }

        static double Divide(double a, double b)
        {
            return a / b;
        }
    }
}
