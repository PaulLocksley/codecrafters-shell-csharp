public enum Command
{
    Exit,
    Echo,
}

public struct UserCommand(Command command, IList<string> args)
{ 
    public Command Command = command;
    public IList<string> Args = args;
}