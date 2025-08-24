
using System.Runtime.InteropServices;

public class Pwd : ICommandInterface
{

    public Pwd()
    {
    }

    public Task Run()
    {
        Console.WriteLine(Environment.CurrentDirectory);
        return Task.CompletedTask;
    }
}