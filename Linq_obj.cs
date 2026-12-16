using System;
using System.Linq;
using System.Collections.Generic;

class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Marks { get; set; }
}

class Linq_obj{
public void obj(){
List<Student> students = new List<Student>()
{
    new Student(){Id=1, Name="John", Marks=90},
    new Student(){Id=2, Name="Sam", Marks=70},
    new Student(){Id=3, Name="David", Marks=95}
};

var toppers = students
    .Where(s => s.Marks > 80)
    .Select(s => $"{s.Id} - {s.Name} - {s.Marks}");

Console.WriteLine(string.Join("\n", toppers));
}}

class Even_num{

public void even(){

List<int> num=new List<int>(){1,2,3,4,5,6};
var even=num.Where(x=>x%2==0).ToList();
Console.WriteLine("Even numbers: " + string.Join(" ", even));

var squ=num.Select(x=>x*x);
Console.Write("Squares: ");
foreach(var n1 in squ){
Console.Write(n1+" ");
}

Console.WriteLine();

int total = num.Sum();
Console.WriteLine("add:"+total);

int max = num.Max();
Console.WriteLine("maximum:"+max);

int min = num.Min();
Console.WriteLine("minimum:"+min);

double avg = num.Average();
Console.WriteLine("average:"+avg);
}
}