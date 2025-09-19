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

        //Console.WriteLine($"Collected input is '{command}'");
        var parsedCommand = new Parser().ParseCommand(command ?? string.Empty);
        var c = parsedCommand;
        // while (c is not null)
        // {
        //     Console.WriteLine($"{c.Command}, {string.Join(" ", c.Args)}");
        //     c = c.targetChild;
        // }
        int availableThreads, completionPortThreads;
        System.Threading.ThreadPool.GetAvailableThreads(out availableThreads, out completionPortThreads);

        Console.WriteLine($"Available threads: {availableThreads}");
        Console.WriteLine($"Completion Port threads: {completionPortThreads}");

        // Check the current number of threads in the pool
        System.Threading.ThreadPool.GetMinThreads(out int minWorkerThreads, out int minCompletionPortThreads);
        System.Threading.ThreadPool.GetMaxThreads(out int maxWorkerThreads, out int maxCompletionPortThreads);

        Console.WriteLine($"Min Worker Threads: {minWorkerThreads}");
        Console.WriteLine($"Max Worker Threads: {maxWorkerThreads}");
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
        Console.WriteLine("hhere0");
        if (command?.Contains('|') ?? false)
            Task.Delay(5000).Wait();
        Console.WriteLine("hhere1");
        await Task.WhenAny(Task.WhenAll(taskList), taskList.Last());
        Console.WriteLine("hhere2");
        userCommand = parent_command;
        while (userCommand is not null)
        { //this can be deleted now, but I think I'm leaving it in for safety.
            userCommand.CloseFiles();
            userCommand = userCommand.targetCommand;
        }

    }
}
catch (Exception e)
{
    Console.WriteLine($"Crashed with {e}");
}