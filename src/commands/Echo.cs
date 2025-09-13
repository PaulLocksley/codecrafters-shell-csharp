
using System.Runtime.InteropServices.Swift;

public class Echo : BaseCommand
{
    private string output = string.Empty;

    public Echo(UserCommand command, BaseCommand? sourceCommand = null) : base(command, sourceCommand)
    {
        if (command.Args.Count == 0)
        {
            return;
        }

        output = command.Args.Aggregate((acumulator, word) => $"{acumulator} {word}");
    }

    public override Task Run()
    {
        WriteToStdOut(output + "\n");
        CloseFiles();
        return Task.CompletedTask;
    }
}