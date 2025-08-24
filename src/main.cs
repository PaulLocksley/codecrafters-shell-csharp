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

    ICommandInterface? userCommand;
    switch (parsedCommand.Value.Command)
    {
        case Command.Exit:
            userCommand = new Exit(parsedCommand.Value);
            userCommand.Run();
            break;
    }
}