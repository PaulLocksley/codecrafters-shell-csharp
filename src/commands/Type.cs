
using System.Globalization;

public class Type : BaseCommand
{
    private IList<string> commandsToEvaluate;

    public Type(UserCommand command, BaseCommand? sourceCommand = null) : base(command, sourceCommand)
    {
        commandsToEvaluate = command.Args;
    }

    public override Task Run()
    {
        TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
        if (commandsToEvaluate.Count == 0)
        {
            Environment.Exit(1);
        }

        foreach (var command in commandsToEvaluate)
        {
            if (Enum.TryParse(textInfo.ToTitleCase(command), out Command parsedCommand))
            {
                WriteToStdOut($"{command} is a shell builtin\n");
            }
            else if (TryFindExe(command, out string filePath))
            {
                WriteToStdOut($"{command} is {filePath}\n");
            }
            else
            {
                WriteToStdOut($"{command}: not found\n");
            }
        }
        CloseFiles();

        return Task.CompletedTask;
    }

    public static bool TryFindExe(string command, out string filePath)
    {
        var paths = Environment.GetEnvironmentVariable("PATH")?.Split(":") ?? [];
        foreach (var path in paths)
        {
            if (!Path.IsPathFullyQualified(path) || !Path.Exists(path))
            {
                continue;
            }
            var directoryInfo = new DirectoryInfo(path);
            var match = directoryInfo.EnumerateFiles(command).FirstOrDefault();
            if (match is null) { continue; }
#pragma warning disable CA1416
            if (!File.GetUnixFileMode(match.FullName).HasFlag(UnixFileMode.UserExecute))
            {
                continue;

            }
            filePath = match.FullName;
            return true;
        }

        filePath = string.Empty;
        return false;
    }

}