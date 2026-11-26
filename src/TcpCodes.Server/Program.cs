using System.Net;
using TcpCodes.Server.Core;
using TcpCodes.Server.Infrastructure;

public class Program
{
    public async static Task Main(string[] args)
    {
        using var cts = new CancellationTokenSource();
        Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };
        var generator = new CodeGenerator(10);

        try
        {
            await using var server = new TcpServer(IPAddress.Loopback, 5000, generator);
            await server.RunAsync(cts.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (cts.IsCancellationRequested)
        {
            // штатное завершение 
            Console.WriteLine($"Сервер остановлен");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Сервер остановлен с ошибкой: {ex}");
            throw;
        }

        cts.Cancel();
        Console.WriteLine($"End");
    }
}