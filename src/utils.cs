
public class utils()
{

    public static async Task AnyFaultedOrAllDone(IEnumerable<Task> tasks, CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            foreach (var task in tasks)
            {
                if (task.IsFaulted)
                {
                    Console.WriteLine(task.Exception);
                    return;
                }
            }
            if (tasks.All(x => x.IsCompleted))
                return;
            await Task.Delay(100);
        }
    }
}