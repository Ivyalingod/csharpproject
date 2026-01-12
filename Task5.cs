using System;

namespace CSharpTasks
{
    class Task5
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Total Students : ");
            int totalStudents = ReadPositiveInt();

            // Columns:
            // 0 - Name
            // 1 - English
            // 2 - Math
            // 3 - Computer
            // 4 - Total
            string[,] students = new string[totalStudents, 5];

            // Input student data
            for (int i = 0; i < totalStudents; i++)
            {
                Console.WriteLine("************
