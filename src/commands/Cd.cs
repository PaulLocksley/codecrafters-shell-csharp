
public class Cd : ICommandInterface
{
    private DirectoryInfo newDirectory;

    public Cd(UserCommand command)
    {
        if (command.Args.Count != 1)
        {
            throw new Exception("Wrong number of arguments.");
        }
        newDirectory = new DirectoryInfo(command.Args[0]);
    }

    public Task Run()
    {
        Environment.CurrentDirectory = newDirectory.ToString();
        return Task.CompletedTask;
    }
}