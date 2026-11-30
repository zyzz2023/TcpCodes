using System.Text.Json;
using TcpCodes.Client.Infrastructure;

public class Program
{
    public static async Task Main(string[] args)
    {
        using var cts = new CancellationTokenSource();
        Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };

        var settingsPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        var settingsJson = await File.ReadAllTextAsync(settingsPath).ConfigureAwait(false);
        var settings = JsonSerializer.Deserialize<ClientSettings>(settingsJson) 
            ?? throw new InvalidOperationException("Ошибка загрузки настроек");

        await using var repository = new CodesRepository(settings.OutputFilePath);
        var client = new CodeClient(
            settings.ServerHost,
            settings.ServerPort,
            repository,
            TimeSpan.FromMilliseconds(settings.ReconnectInitialDelayMilliseconds),
            TimeSpan.FromMilliseconds(settings.ReconnectMaxDelayMilliseconds));

        try
        {
            await client.RunAsync(cts.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (cts.IsCancellationRequested)
        {
            Console.WriteLine("Клиент остановлен");
        }

        Console.WriteLine("Конец");
    }
}