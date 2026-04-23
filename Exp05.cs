using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Program started...");

        await DoWorkAsync();

        Console.WriteLine("Program finished...");
    }

    static async Task DoWorkAsync()
    {
        Console.WriteLine("Task started...");

        // Simulating long-running task
        await Task.Delay(3000);

        Console.WriteLine("Task completed after 3 seconds");
    }
}