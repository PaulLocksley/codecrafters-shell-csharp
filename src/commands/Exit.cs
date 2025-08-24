
public class Exit : ICommandInterface
{
    private int returnCode = 0;

    public Exit(UserCommand command)
    {
        if (command.Args.Count > 0 && int.TryParse(command.Args[0], out int userCode))
        {
            returnCode = userCode;
        }
    }

    public Task Run()
    {
        Environment.Exit(returnCode);
        return Task.CompletedTask;
    }
}