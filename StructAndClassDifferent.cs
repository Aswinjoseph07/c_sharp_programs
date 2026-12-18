struct Student
{
    public int Age;
}

class Program
{
    static void Main()
    {
        Student s1;
        s1.Age = 20;

        Student s2 = s1;

        s2.Age = 30;

        Console.WriteLine(s1.Age);
        Console.WriteLine(s2.Age);
    }
}

//output=20
//       30

//=======================================================================================================//


class Student
{
    public int Age;
}

class Program
{
    static void Main()
    {
        Student s1 = new Student();

        s1.Age = 20;

        Student s2 = s1;

        s2.Age = 50;

        Console.WriteLine(s1.Age);
        Console.WriteLine(s2.Age);
    }
}
//output=50
//       50
