
public class Exit : BaseCommand
{
    private int returnCode = 0;

    public Exit(UserCommand command) : base(command)
    {
        if (command.Args.Count > 0 && int.TryParse(command.Args[0], out int userCode))
        {
            returnCode = userCode;
        }
    }

    public override Task Run()
    {
        Environment.Exit(returnCode);
        return Task.CompletedTask;
    }
}