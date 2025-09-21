using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            var InputController = new InputController();
            while (true)
            {
                Console.Write("$ ");
                var command = InputController.CollectInput();
                if (command.Contains("tail -f"))
                {
                    Console.WriteLine("The stuck one?");
                    Task.Delay(500).Wait();//yeah.
                    Console.WriteLine("Thdd?");
                }
                //var command = "tail -f /tmp/baz/file-50 | head -n 5";
                //Console.WriteLine($"Collected input is '{command}'");
                var parsedCommand = new Parser().ParseCommand(command ?? string.Empty);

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
                while (areTasksRunning(in taskList))
                {
                    if (Console.KeyAvailable)
                    {
                        Console.ReadKey(intercept: true);
                    }
                }
                userCommand = parent_command;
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

        return true;

    }
}