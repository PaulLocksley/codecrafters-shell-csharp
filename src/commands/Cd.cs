
public class Cd : ICommandInterface
{
    private string newDirectory = string.Empty;

    public Cd(UserCommand command)
    {
        if (command.Args.Count == 1)
        {
            newDirectory = command.Args[0];
        }
    }

    public Task Run()
    {
        if (!Path.Exists(newDirectory))
        {
            Console.WriteLine($"cd: {newDirectory} does_not_exist: No such file or directory");
            return Task.CompletedTask;
        }
        Environment.CurrentDirectory = newDirectory.ToString();
        return Task.CompletedTask;
    }
}