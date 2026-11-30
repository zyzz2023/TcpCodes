using System.Net;

public sealed class ServerSettings
{
    public string ListenAddress { get; init; } = "127.0.0.1";
    public int Port { get; init; } = 5000;
    public int GenerationIntervalMilliseconds { get; init; } = 500;
    public int SerialLength { get; init; } = 10;

    public IPAddress GetListenAddress()
    {
        if (!IPAddress.TryParse(ListenAddress, out var address))
            throw new InvalidOperationException($"Невалидный ListenAddress: '{ListenAddress}'.");
        

        return address;
    }
}
