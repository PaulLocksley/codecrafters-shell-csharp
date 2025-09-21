
using System.Diagnostics;
using System.Globalization;

public class RunExe : BaseCommand
{
    private string[] commandsToEvaluate;

    public RunExe(UserCommand command, BaseCommand? sourceCommand = null) : base(command, sourceCommand)
    {
        commandsToEvaluate = command.Args.ToArray();
    }

    public override Task Run()
    {
        if (commandsToEvaluate.Length == 0)
        {
            WriteToStdOut("\n");
            return Task.CompletedTask;
        }
        return Task.Run(async () =>
        {
            var command = commandsToEvaluate[0];
            var args = commandsToEvaluate[1..];
            if (Type.TryFindExe(command, out string filePath))
            {
                try
                {
                    using (Process task = new Process())
                    {
                        if (standardIn is not null)
                        {
                            task.StartInfo.RedirectStandardInput = true;
                        }
                        task.StartInfo.FileName = command;
                        foreach (var arg in args)
                        {
                            task.StartInfo.ArgumentList.Add(arg);
                        }
                        task.StartInfo.RedirectStandardOutput = true;
                        task.StartInfo.RedirectStandardError = true;
                        Console.WriteLine($"before start {command}, {standardIn}");
                        task.Start();

                        Console.WriteLine($"after start {command}, {standardIn}");

                        var outTask = WriteToStdOut(task.StandardOutput, task);
                        var errTask = WriteToStdErr(task.StandardError);
                        Console.WriteLine($"pre starting input");
                        Console.WriteLine($"{command}, {standardIn}");
                        if (standardIn is not null)
                        {
                            Console.WriteLine($"Starting input");
                            while (!task.HasExited)
                            {
                                Console.WriteLine($"looping");
                                if (standardIn.Count == 0 && standardInClosed) { break; }
                                if (standardIn.Count == 0)
                                {
                                    continue;
                                }
                                Console.WriteLine("Trye dequeueeeeee");
                                if (standardIn.TryDequeue(out byte result))
                                {
                                    Console.WriteLine("worked");
                                    task.StandardInput.BaseStream.WriteByte(result);
                                }
                            }
                            task.StandardInput.Close();
                        }
                        await Task.WhenAll(task.WaitForExitAsync(), outTask, errTask);
                    }

                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
            }
            else
            {
                WriteToStdOut($"{command}: command not found\n");
            }
            if (targetCommand is not null)
                targetCommand.standardInClosed = true;
        });

    }
}