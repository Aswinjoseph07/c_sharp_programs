using System;

class Myclass<T>
{
public T Data;
public void Display()
{
Console.WriteLine(Data);
}
}

public class Repository<T>
{
public void Add(T item)
{
Console.WriteLine("Item Added:" +item);
}
}

//====================================================================================================//


public static class StringExtensions
{
public static void Welcome(this string name)
{
Console.WriteLine("Welcome " +name);
}
}