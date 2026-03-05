using System;
using System.Collections.Generic;

public class DisplayManager
{
    public static void DisplayAll(List<Student> students, List<Instructor> instructors)
    {
        Console.WriteLine("\n--- Students ---");

        foreach (Student s in students)
        {
            Console.WriteLine($"ID: {s.Id} | Name: {s.Name} | Age: {s.Age} | Course: {s.Course}");
        }

        Console.WriteLine("\n--- Instructors ---");

        foreach (Instructor i in instructors)
        {
            Console.WriteLine($"ID: {i.Id} | Name: {i.Name} | Age: {i.Age} | Department: {i.Department}");
        }
    }
}