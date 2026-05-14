using System;

class Program
{
    static void Main(string[] args)
    {
        // Create a repository object for Student
        Repository<Student> studentRepository =
            new Repository<Student>();

        // Create a Student object
        Student student = new Student();

        // Assign values to properties
        student.Id = 1;
        student.Name = "Hardi";

        // Call Add method and display result
        Console.WriteLine(studentRepository.Add(student));

        // Call Update method and display result
        Console.WriteLine(studentRepository.Update(student));

        // Call Delete method and display result
        Console.WriteLine(studentRepository.Delete(student));

        // Call GetAll method and display result
        Console.WriteLine(studentRepository.GetAll());
    }
}
