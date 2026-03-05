using System;
using System.Collections.Generic;

class Program
{
    static List<Student> students = new List<Student>();
    static List<Instructor> instructors = new List<Instructor>();

    static void Main()
    {
        int choice;

        do
        {
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Add Instructor");
            Console.WriteLine("3. Display All");
            Console.WriteLine("4. Exit");
            Console.Write("Enter Choice: ");

            choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    AddStudent();
                    break;

                case 2:
                    AddInstructor();
                    break;

                case 3:
                    DisplayManager.DisplayAll(students, instructors);
                    break;

                case 4:
                    Console.WriteLine("Exiting...");
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }

        } while (choice != 4);
    }

    static void AddStudent()
    {
        Student myStudent = new Student();

        Console.WriteLine("\nAdd Student");
        Console.Write("Fill ID: ");
        myStudent.Id = Convert.ToInt32(Console.ReadLine());

        Console.Write("Fill Name: ");
        myStudent.Name = Console.ReadLine();

        Console.Write("Fill Age: ");
        myStudent.Age = Convert.ToInt32(Console.ReadLine());

        Console.Write("Fill Course: ");
        myStudent.Course = Console.ReadLine();

        students.Add(myStudent);
    }

    static void AddInstructor()
    {
        Instructor myInstructor = new Instructor();

        Console.WriteLine("\nAdd Instructor");
        Console.Write("Fill ID: ");
        myInstructor.Id = Convert.ToInt32(Console.ReadLine());

        Console.Write("Fill Name: ");
        myInstructor.Name = Console.ReadLine();

        Console.Write("Fill Age: ");
        myInstructor.Age = Convert.ToInt32(Console.ReadLine());

        Console.Write("Fill Department: ");
        myInstructor.Department = Console.ReadLine();

        instructors.Add(myInstructor);
    }
}