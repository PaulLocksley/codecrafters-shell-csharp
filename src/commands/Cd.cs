
public class Cd : BaseCommand
{
    private string newDirectory = string.Empty;

    public Cd(UserCommand command) : base(command)
    {
        if (command.Args.Count != 1)
        {
            return;
        }
        newDirectory = command.Args[0];
        if (command.Args[0] == "~")
        {
            newDirectory = Environment.GetEnvironmentVariable("HOME") ?? string.Empty;
        }
    }

    public override Task Run()
    {
        if (!Path.Exists(newDirectory))
        {
            Console.WriteLine($"cd: {newDirectory}: No such file or directory");
            return Task.CompletedTask;
        }
        Environment.CurrentDirectory = newDirectory.ToString();
        return Task.CompletedTask;
    }
}