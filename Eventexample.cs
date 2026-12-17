using System;

delegate void Notify();

class Process
{
    public event Notify OnCompleted;

    public void Start()
    {
        Console.WriteLine("Process Started");

        Console.WriteLine("Process Completed");

        OnCompleted?.Invoke();//if(OnCompleted != null){ OnCompleted();}
    }
}

class Eventexample
{
    static void Email()
    {
        Console.WriteLine("Email Sent");
    }

    public void event1()
    {
        Process p = new Process();
        
        //p.OnCompleted -= Email;
        p.OnCompleted += Email;

        p.Start();
    }
}