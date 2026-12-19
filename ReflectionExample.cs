using System;
using System.Reflection;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public void Display()
    {
        Console.WriteLine("Student Details");
    }
}

public class ReflectionExample {
    public static void Main(string[] args) {
// Type type = typeof(Student);
// Console.WriteLine(type.Name);
// Console.WriteLine(type.FullName);
// Console.WriteLine(type.Namespace);

Student student = new Student
{
    Id = 1,
    Name = "Aswin"
};
student.Display();

PropertyInfo property =
    typeof(Student).GetProperty("Name");

Console.WriteLine(property.GetValue(student));

property.SetValue(student, "Joseph");

Console.WriteLine(student.Name);        
        Console.WriteLine ("Try clicking the Run button.");
    }
}