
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
            Console.WriteLine($"starting on {commandsToEvaluate[0]}");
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
                        task.Start();


                        Console.WriteLine($"Task Started {command}");
                        var outTask = WriteToStdOut(task.StandardOutput);
                        var errTask = WriteToStdErr(task.StandardError);
                        Console.WriteLine($"before input {command}");
                        if (standardIn is not null)
                        {
                            Console.WriteLine($"starting input read begin{command}");
                            while (!task.HasExited)
                            {
                                Console.WriteLine($"starting input read{command}");
                                if (standardIn.Count == 0 && standardInClosed) { break; }
                                Console.WriteLine($"still in input read {command}");
                                if (standardIn.Count == 0)
                                {
                                    //todo: Something around the lifetimes of closing processes.
                                    //removing the delay allows for some to work but not others. 
                                    //look at global quit logic.
                                    Console.WriteLine($"nothing in queue for {command}");
                                    continue;
                                }
                                Console.WriteLine($"input found for {command}");
                                if (standardIn.TryDequeue(out byte result))
                                    task.StandardInput.BaseStream.WriteByte(result);
                            }
                            task.StandardInput.Close();
                        }
                        Console.WriteLine($"input {command}");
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