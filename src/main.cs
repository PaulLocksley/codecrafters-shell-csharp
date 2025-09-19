using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Sockets;
using System.Reflection;

try
{
    var InputController = new InputController();
    // Uncomment this line to pass the first stage
    while (true)
    {
        Console.Write("$ ");
        var command = InputController.CollectInput();
        Console.WriteLine($"Collected input is '{command}'");
        var parsedCommand = new Parser().ParseCommand(command ?? string.Empty);
        var c = parsedCommand;
        while (c is not null)
        {
            Console.WriteLine($"{c.Command}, {string.Join(" ", c.Args)}");
            c = c.targetChild;
        }
        if (parsedCommand is null)
        {
            Console.WriteLine($"{command}: command not found");
            continue;
        }

        BaseCommand? userCommand = parsedCommand.Command switch
        {
            Command.Exit => new Exit(parsedCommand),
            Command.Echo => new Echo(parsedCommand),
            Command.Type => new Type(parsedCommand),
            Command.Pwd => new Pwd(parsedCommand),
            Command.Cd => new Cd(parsedCommand),
            _ => new RunExe(parsedCommand),
        };
        var taskList = new List<Task>();
        var parent_command = userCommand;
        while (userCommand is not null)
        {
            taskList.Add(userCommand.Run());
            userCommand = userCommand.targetCommand;
        }


        Console.WriteLine("starting wait");
        Console.WriteLine("starting wait");
        Console.WriteLine("starting wait");
        Console.WriteLine("starting wait");
        Console.WriteLine("starting wait");
        Task.WhenAny(taskList.Last(), Task.WhenAll(taskList)).Wait();
        Console.WriteLine("done");
        Console.WriteLine("done");
        Console.WriteLine("done");
        userCommand = parent_command;
        while (userCommand is not null)
        { //this can be deleted now, but I think I'm leaving it in for safety.
            userCommand.CloseFiles();
            userCommand = userCommand.targetCommand;
        }

        Console.WriteLine("closed");
    }
}
catch (Exception e)
{
    Console.WriteLine($"Crashed with {e}");
}
Console.WriteLine("ooooo");
Console.WriteLine("oooo");