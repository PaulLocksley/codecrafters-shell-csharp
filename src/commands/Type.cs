
using System.Globalization;

public class Type : ICommandInterface
{
    private IList<string> commandsToEvaluate;

    public Type(UserCommand command)
    {
        commandsToEvaluate = command.Args;
    }

    public Task Run()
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
                Console.WriteLine($"{command} is a shell builtin");
            }
            else if (TryFindExe(command, out string filePath))
            {
                Console.WriteLine($"{command} is {filePath}");
            }
            else
            {
                Console.WriteLine($"{command}: not found");
            }
        }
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
            Console.WriteLine($"The command is: {command}");
            Console.WriteLine($"The contents of this directory are:");
            foreach (var file in directoryInfo.EnumerateFiles())
            {
                Console.WriteLine($"{file.Name}");
            }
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