using System.Runtime.InteropServices;

public enum Command
{
    Exit,
    Echo,
    Type,
    Pwd,
    Cd,
    History,
    None,
}

public class UserCommand(Command command,
                        IList<string> args,
                        string? stdin = null,
                        string? stdout = null,
                        FileMode stdoutMode = FileMode.Append,
                        string? stderr = null,
                        FileMode stdErrMode = FileMode.Append,
                        UserCommand? targetCommand = null
                        )
{
    public Command Command = command;
    public IList<string> Args = args;
    public string? stdout = stdout;
    public FileMode stdoutMode = stdoutMode;
    public string? stderr = stderr;
    public FileMode stdErrMode = stdErrMode;
    public string? stdin = stdin;
    public UserCommand? targetChild = targetCommand;
}