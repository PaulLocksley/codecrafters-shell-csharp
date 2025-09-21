
using System.Diagnostics;
using System.Globalization;
using System.Text;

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
                            task.StartInfo.StandardInputEncoding = Encoding.ASCII;
                        }
                        task.StartInfo.FileName = command;
                        foreach (var arg in args)
                        {
                            task.StartInfo.ArgumentList.Add(arg);
                        }
                        task.StartInfo.RedirectStandardOutput = true;
                        task.StartInfo.RedirectStandardError = true;
                        task.StartInfo.StandardOutputEncoding = Encoding.ASCII;
                        task.StartInfo.CreateNoWindow = true;
                        task.Start();
                        var outTask = WriteToStdOut(task.StandardOutput, task);
                        var errTask = WriteToStdErr(task.StandardError);
                        if (standardIn is not null)
                        {
                            task.StandardInput.AutoFlush = true;
                            while (!task.HasExited)
                            {
                                if (standardIn.Count == 0 && standardInClosed) { break; }
                                if (standardIn.Count == 0)
                                {
                                    continue;
                                }
                                if (standardIn.TryDequeue(out byte result))
                                {
                                    try
                                    {
                                        task.StandardInput.BaseStream.WriteByte(result);
                                        task.StandardInput.BaseStream.Flush();
                                    }
                                    catch (Exception e)
                                    {
                                        if (task.HasExited) { break; }
                                        Console.WriteLine($"Failed to write to queue with {e}");
                                    }
                                }
                            }
                            try { task.StandardInput.Close(); } catch { }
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
                //WriteToStdOut($"{command}: command not found\n");
                HistoryCache.Instance.AddToHistory(command);
            }
            if (targetCommand is not null)
                targetCommand.standardInClosed = true;
        });

    }
}