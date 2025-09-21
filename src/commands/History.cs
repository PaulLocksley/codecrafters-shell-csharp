
using System.Runtime.InteropServices;
using Microsoft.VisualBasic;

public class History : BaseCommand
{

    int? count = null;
    public History(UserCommand command, BaseCommand? sourceCommand = null) : base(command, sourceCommand)
    {
        if (command.Args.Count > 0)
        {
            if (int.TryParse(command.Args[0], out var c))
            {
                count = c;
            }
        }
    }

    public override Task Run()
    {
        var history = HistoryCache.Instance.GetHistory().ToArray();
        if (count is not null)
        {
            history = new ArraySegment<string>(history,
            Math.Max(history.Length - (int)count, 0),
            Math.Min((int)count, history.Length)).ToArray();
        }
        for (int i = 0; i < history.Length; i++)
        {
            WriteToStdOut($"{i + 1} {history[i]}\n");
        }
        return Task.CompletedTask;
    }
}

public class HistoryCache
{
    private static readonly HistoryCache _instance = new();
    private List<string> history;
    private int pointer;
    private string currentCommand;

    private HistoryCache()
    {
        history = [];
        pointer = 0;
        currentCommand = "saiouhdj9128yeh129h";
    }

    public static HistoryCache Instance { get { return _instance; } }

    public List<string> GetHistory()
    {
        return history;
    }
    public void AddToHistory(string input)
    {
        history.Add(input);
        pointer = 0;
        currentCommand = "iasuhdjaiuhds";
    }

    public string GetOlder(string text)
    {
        var ctext = text.Trim();
        //Console.WriteLine($"\n\nInput: '{ctext}'\ncc: '{currentCommand}'\n\n");
        if (history.Count == 0) { return string.Empty; }
        if (ctext == currentCommand)
        {
            pointer = Math.Max(pointer - 1, 0);
            currentCommand = history[pointer];
            return currentCommand;
        }
        pointer = history.Count - 1;
        currentCommand = history.Last();
        return currentCommand;
    }
    public string GetNewer(string text)
    {
        var ctext = text.Trim();
        if (history.Count == 0) { return string.Empty; }
        if (ctext == currentCommand && pointer + 1 < history.Count)
        {
            pointer = pointer + 1;
            currentCommand = history[pointer];
            return currentCommand;
        }
        pointer = 0;
        currentCommand = "osaijdaoidsjso";
        return "";
    }
}