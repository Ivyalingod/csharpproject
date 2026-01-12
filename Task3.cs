using System;

namespace CSharpTasks
{
    class Task3
    {
        static void Main(string[] args)
        {
            // Declare and initialize the array
            int[] numbers = { 3, 7, 12, 19, 21, 25, 30 };

            // Ask the user for input
            Console.Write("Enter a number to search for: ");
            int targetNumber = int.Parse(Console.ReadLine());

            bool isFound = false;

            // Use a for loop to search the array
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] == targetNumber)
                {
                    Console.WriteLine($"Number found at position {i}!");
                    isFound = true;
                    break; // Stop searching once the number is found
                }
            }

            // If the number was not found
            if (!isFound)
            {
                Console.WriteLine("Number not found in the list.");
            }
        }
    }
}
