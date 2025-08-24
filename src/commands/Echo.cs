
public class Echo: ICommandInterface
{
    private string output = string.Empty;

    public Echo(UserCommand command)
    {
        if (command.Args.Count == 0)
        {
            return;
        }

        output = command.Args.Aggregate((acumulator, word) => $"{acumulator} {word}");
    }

    public Task Run()
    {
        Console.WriteLine(output);
        return Task.CompletedTask;
    }
}