
using System.Runtime.InteropServices;

public class Pwd : BaseCommand
{

    public Pwd(UserCommand command, BaseCommand? sourceCommand = null) : base(command, sourceCommand)
    {
    }

    public override Task Run()
    {
        WriteToStdOut(Environment.CurrentDirectory + "\n");
        CloseFiles();
        return Task.CompletedTask;
    }
}