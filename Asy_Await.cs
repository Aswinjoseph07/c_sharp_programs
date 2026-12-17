
using System;
using System.Threading.Tasks;

class Asy_Await
{
    public async Task asyExample()
    {
        Console.WriteLine("Start");

        await Work();

        Console.WriteLine("End");
    }

    static async Task Work()
    {
        await Task.Delay(3000);

        Console.WriteLine("Working Done");
    }
}
