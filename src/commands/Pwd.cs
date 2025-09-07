
using System.Runtime.InteropServices;

public class Pwd : BaseCommand
{

    public Pwd(UserCommand command) : base(command)
    {
    }

    public override Task Run()
    {
        WriteToStdOut(Environment.CurrentDirectory + "\n");
        return Task.CompletedTask;
    }
}