using System;

// Class 1: Handles student data
class Student
{
    public string Name { get; set; }
    public int RollNo { get; set; }
}

// Class 2: Handles student display (Responsibility: Output)
class StudentPrinter
{
    public void Print(Student student)
    {
        Console.WriteLine("Name: " + student.Name);
        Console.WriteLine("Roll No: " + student.RollNo);
    }
}

// Class 3: Handles student storage (Responsibility: Save data)
class StudentRepository
{
    public void Save(Student student)
    {
        Console.WriteLine("Student data saved to database.");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Student student = new Student()
        {
            Name = "Shantanu",
            RollNo = 101
        };

        StudentPrinter printer = new StudentPrinter();
        printer.Print(student);

        StudentRepository repository = new StudentRepository();
        repository.Save(student);
    }
}