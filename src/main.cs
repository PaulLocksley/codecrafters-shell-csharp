using System.Net;
using System.Net.Sockets;

var InputController = new InputController();
// Uncomment this line to pass the first stage
while (true)
{
    Console.Write("$ ");
    var command = InputController.CollectInput();
    var parsedCommand = new Parser().ParseCommand(command ?? string.Empty);
    if (parsedCommand is null)
    {
        Console.WriteLine($"{command}: command not found");
        continue;
    }

    BaseCommand? userCommand = parsedCommand.Value.Command switch
    {
        Command.Exit => new Exit(parsedCommand.Value),
        Command.Echo => new Echo(parsedCommand.Value),
        Command.Type => new Type(parsedCommand.Value),
        Command.Pwd => new Pwd(parsedCommand.Value),
        Command.Cd => new Cd(parsedCommand.Value),
        _ => new RunExe(parsedCommand.Value),
    };

    await userCommand.Run();
    userCommand.CloseFiles();
}