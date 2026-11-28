using System;

namespace ClassObjectDemo;

public class Student
{
    // Fields
    private int studentId;
    private string studentName;
    private string department;

    // Constructor
    public Student(int id, string name, string dept)
    {
        studentId = id;
        studentName = name;
        department = dept;
    }

    // Properties
    public int StudentId
    {
        get { return studentId; }
        set { studentId = value; }
    }

    public string StudentName
    {
        get { return studentName; }
        set { studentName = value; }
    }

    public string Department
    {
        get { return department; }
        set { department = value; }
    }

    public void DisplayDetails()
    {
        Console.WriteLine($"Student ID: {StudentId}");
        Console.WriteLine($"Student Name: {StudentName}");
        Console.WriteLine($"Department: {Department}");
    }
}

internal class Program
{
    private static void Main()
    {
        // Create an object and pass values to the constructor
        Student student1 = new Student(101, "Irfan", "CSE");

        // Access a property
        student1.StudentName = "Irfan Ahmed";

        // Display object details
        student1.DisplayDetails();

        Console.ReadLine();
    }
}
