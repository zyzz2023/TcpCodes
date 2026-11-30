public sealed class ClientSettings
{
    public string ServerHost { get; init; } = "127.0.0.1";
    public int ServerPort { get; init; } = 5000;
    public string OutputFilePath { get; init; } = "codes.txt";
    public int ReconnectInitialDelayMilliseconds { get; init; } = 1000;
    public int ReconnectMaxDelayMilliseconds { get; init; } = 30000;
}
