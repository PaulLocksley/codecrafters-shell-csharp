
public class StreamUtils
{

    public static async void WriteStreamOutputToOtherStream(Stream sourceStream, Stream destinationStream)
    {
        var buffer = new byte[1024];
        int bytesRead;
        while (sourceStream.CanRead && sourceStream.CanWrite)
        {
            bytesRead = await sourceStream.ReadAsync(buffer.AsMemory(0, 1024));
            await destinationStream.WriteAsync(buffer.AsMemory(0, bytesRead));
        }
    }
}