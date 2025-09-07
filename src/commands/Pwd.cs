
using System.Runtime.InteropServices;

public class Pwd : BaseCommand
{

    public Pwd(UserCommand command) : base(command)
    {
    }

    public override Task Run()
    {
        Console.WriteLine(Environment.CurrentDirectory);
        return Task.CompletedTask;
    }
}