using System.Net;
using System.Net.Sockets;

// Uncomment this line to pass the first stage
while (true)
{
    Console.Write("$ ");

    var command = Console.ReadLine();
    var parsedCommand = Parser.ParseCommand(command ?? string.Empty);
    if (parsedCommand is null)
    {
        Console.WriteLine($"{command}: command not found");
        continue;
    }

    ICommandInterface? userCommand = null;
    switch (parsedCommand.Value.Command)
    {
        case Command.Exit:
            userCommand = new Exit(parsedCommand.Value);
            break;
        case Command.Echo:
            userCommand = new Echo(parsedCommand.Value);
            break;
    }

    if (userCommand is null)
    {
        Console.WriteLine($"{command}: command not configured");
        continue;
    }
    userCommand.Run();
}