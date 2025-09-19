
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
                        task.Start();

                        var outTask = WriteToStdOut(task.StandardOutput);
                        var errTask = WriteToStdErr(task.StandardError);
                        if (standardIn is not null)
                        {
                            while (!task.HasExited)
                            {
                                Console.WriteLine($"sick task running brah {command}");
                                if (standardIn.Count == 0 && standardInClosed) { break; }
                                if (standardIn.Count == 0)
                                {
                                    //todo: Something around the lifetimes of closing processes.
                                    //removing the delay allows for some to work but not others. 
                                    //look at global quit logic.
                                    Task.Delay(25).Wait();
                                    continue;
                                }
                                task.StandardInput.BaseStream.WriteByte(standardIn.Dequeue());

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