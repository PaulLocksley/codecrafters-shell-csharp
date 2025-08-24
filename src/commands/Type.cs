
using System.Globalization;

public class Type: ICommandInterface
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
            else
            {
                Console.WriteLine($"{command}: not found");
            }
        }
    }
}