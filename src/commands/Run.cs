
using System.Diagnostics;
using System.Globalization;

public class RunExe : BaseCommand
{
    private string[] commandsToEvaluate;

    public RunExe(UserCommand command, BaseCommand? sourceCommand = null) : base(command, sourceCommand)
    {
        commandsToEvaluate = command.Args.ToArray();
    }

    public override async Task Run()
    {
        if (commandsToEvaluate.Length == 0)
        {
            WriteToStdOut("\n");
            return;
        }

        var command = commandsToEvaluate[0];
        var args = commandsToEvaluate[1..];
        if (Type.TryFindExe(command, out string filePath))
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
                        if (standardIn.Count == 0 && standardInClosed) { break; }
                        if (standardIn.Count == 0)
                        {
                            await Task.Delay(25);
                            continue;
                        }
                        task.StandardInput.BaseStream.WriteByte(standardIn.Dequeue());

                    }
                    task.StandardInput.Close();

                }
                await Task.WhenAll(task.WaitForExitAsync(), outTask, errTask);
            }
        }
        else
        {
            WriteToStdOut($"{command}: command not found\n");
        }
        CloseFiles();
    }

}