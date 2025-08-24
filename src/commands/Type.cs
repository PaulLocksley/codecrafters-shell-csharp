
using System.Globalization;

public class Type : ICommandInterface
{
    private IList<string> commandsToEvaluate;

    public Type(UserCommand command)
    {
        commandsToEvaluate = command.Args;
    }

    public void Run()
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
            else if(IsCommandInPath(command, out string filePath))
            {
                Console.WriteLine($"{command} is {filePath}");
            }else
            {
                Console.WriteLine($"{command}: not found");
            }
        }
    }

    private bool IsCommandInPath(string command, out string filePath)
    {
        var paths = Environment.GetEnvironmentVariable("PATH")?.Split(":") ?? [];
        foreach (var path in paths)
        {
            if (!Path.IsPathFullyQualified(path) || !Path.Exists(path))
            {
                continue;
            }
            var directoryInfo = new DirectoryInfo(path);
            var match = directoryInfo.EnumerateFiles().Where(file => file.Name == command).ToArray();
            if(match.Length > 0)
            {
                filePath = match[0].FullName;
                return true;
            };
        }

        filePath = string.Empty;
        return false;
    }

}