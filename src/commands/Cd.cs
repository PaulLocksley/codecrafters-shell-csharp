
public class Cd : BaseCommand
{
    private string newDirectory = string.Empty;

    public Cd(UserCommand command, BaseCommand? sourceCommand = null) : base(command, sourceCommand)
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
            WriteToStdOut($"cd: {newDirectory}: No such file or directory\n");
            return Task.CompletedTask;
        }
        Environment.CurrentDirectory = newDirectory.ToString();
        CloseFiles();
        return Task.CompletedTask;
    }
}