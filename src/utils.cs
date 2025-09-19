
public class utils()
{

    public static async Task AnyFaultedOrAllDone(IEnumerable<Task> tasks)
    {
        foreach (var task in tasks)
        {
            if (task.IsFaulted)
                return;
        }
        if (tasks.All(x => x.IsCompleted))
            return;
        await Task.Delay(100);

    }
}