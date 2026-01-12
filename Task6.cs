using System;

namespace CSharpTasks
{
    // Student class definition
    class Student
    {
        // Properties
        public string Name { get; set; }
        public int Age { get; set; }
        public double Grade { get; set; }

        // Method to display student information
        public void DisplayInfo()
        {
            Console.WriteLine($"Student Name: {Name}");
            Console.WriteLine($"Age: {Age}");
            Console.WriteLine($"Grade: {Grade}");
        }

        // Method to check if the student passed
        public bool IsPassed()
        {
            return Grade >= 75;
        }
    }

    class Task6
    {
        static void Main(string[] args)
        {
            // Create an instance of Student
            Student student = new Student();

            // Assign sample values
            student.Name = "Marco";
            student.Age = 20;
            student.Grade = 85.5;

            // Call methods
            student.DisplayInfo();

            // Display pass/fail status
            string status = student.IsPassed() ? "Passed" : "Failed";
            Console.WriteLine($"Status: {status
