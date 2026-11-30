using System.Text.Json;
using TcpCodes.Server.Core;
using TcpCodes.Server.Infrastructure;

public class Program
{
    public static async Task Main(string[] args)
    {
        using var cts = new CancellationTokenSource();
        Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };

        var settingsPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        var settingsJson = await File.ReadAllTextAsync(settingsPath).ConfigureAwait(false);
        var settings = JsonSerializer.Deserialize<ServerSettings>(settingsJson) 
            ?? throw new InvalidOperationException("Ошибка загрузки настроек");

        var generator = new CodeGenerator(settings.SerialLength);
        try
        {
            await using var server = new TcpServer(
                settings.GetListenAddress(),
                settings.Port,
                generator,
                TimeSpan.FromMilliseconds(settings.GenerationIntervalMilliseconds));

            await server.RunAsync(cts.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (cts.IsCancellationRequested)
        {
            Console.WriteLine($"Сервер остановлен");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Сервер остановлен с ошибкой: {ex}");
            throw;
        }

        cts.Cancel();
        Console.WriteLine($"Конец");
    }
}