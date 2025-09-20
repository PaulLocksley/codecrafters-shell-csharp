using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
public class Program
{
    public static async Task Main(string[] args)
    {
        try
        {
            var InputController = new InputController();
            // Uncomment this line to pass the first stage
            while (true)
            {
                Console.Write("$ ");
                var command = InputController.CollectInput();
                //var command = "cat /tmp/baz/file-50 | head -n 5 | wc";
                CancellationTokenSource cts = new();
                //Console.WriteLine($"Collected input is '{command}'");
                var parsedCommand = new Parser().ParseCommand(command ?? string.Empty);
                var c = parsedCommand;
                // while (c is not null)
                // {
                //     Console.WriteLine($"{c.Command}, {string.Join(" ", c.Args)}");
                //     c = c.targetChild;
                // }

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
                Thread.Sleep(1000);
                while (areTasksRunning(in taskList))
                {
                    if (Console.KeyAvailable)
                    {
                        Console.ReadKey(intercept: true);
                    }
                    await Task.Delay(100);
                }
                userCommand = parent_command;
                cts.Cancel();
                while (userCommand is not null)
                {
                    userCommand.CloseFiles();
                    userCommand = userCommand.targetCommand;
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine($"Crashed with {e}");
        }
    }

    private static bool areTasksRunning(in List<Task> tasks)
    {

        foreach (var task in tasks)
        {
            //Console.WriteLine(task.Status);
            if (task.IsFaulted)
            {
                Console.WriteLine(task.Exception);
                return false;
            }
        }
        if (tasks.All(x => x.IsCompleted))
            return false;

        if (tasks.Last().IsCompleted)
            return false;

        //Console.WriteLine("running");
        return true;

    }
}