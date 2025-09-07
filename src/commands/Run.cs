
using System.Diagnostics;
using System.Globalization;

public class RunExe : BaseCommand
{
    private string[] commandsToEvaluate;

    public RunExe(UserCommand command) : base(command)
    {
        commandsToEvaluate = command.Args.ToArray();
    }

    public override async Task Run()
    {
        if (commandsToEvaluate.Length == 0)
        {
            Console.WriteLine("");
            return;
        }

        var command = commandsToEvaluate[0];
        var args = commandsToEvaluate[1..];
        if (Type.TryFindExe(command, out string filePath))
        {
            var process = Process.Start(new ProcessStartInfo(command, args));
            while (process is not null && !process.HasExited)
            {
                await Task.Delay(100);
            }
        }
        else
        {
            Console.WriteLine($"{command}: command not found");
        }
    }

}