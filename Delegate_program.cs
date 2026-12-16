//1. MyDelegate defines a method signature.
//2. Display matches that signature.
//3. obj stores a reference to Display.
//4. Calling obj() executes Display().


using System;

class Delegate_program
{
    // Declare delegate
    delegate void MyDelegate(string message);

    static void Display(string message)
    {
        Console.WriteLine(message);
    }

    public void dele()
    {
        MyDelegate obj = Display;

        obj("Hello from Delegate!");
    }
}

class PaymentService
{
    public delegate void PaymentCallback();

    public void ProcessPayment(PaymentCallback callback)
    {
        Console.WriteLine("Processing payment...");

        Console.WriteLine("Payment successful!");

        callback?.Invoke();
    }
}

class Real_world
{
    static void SendEmail()
    {
        Console.WriteLine("Sending confirmation email...");
    }

    static void GenerateInvoice()
    {
        Console.WriteLine("Generating invoice...");
    }

    public void delegate_uses()
    {
        PaymentService service = new PaymentService();

        service.ProcessPayment(SendEmail);
    }
}