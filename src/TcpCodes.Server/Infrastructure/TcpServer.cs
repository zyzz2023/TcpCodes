using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Reflection.Emit;
using System.Text;
using TcpCodes.Protocol;
using TcpCodes.Server.Core;

namespace TcpCodes.Server.Infrastructure;

public class TcpServer : IAsyncDisposable
{
    private readonly TcpListener _tcpListener;
    private readonly CodeGenerator _generator;

    private readonly ConcurrentDictionary<Guid, Task> _clients = new();

    public TcpServer(IPAddress ipAddress, int port, CodeGenerator generator)
    {
        _tcpListener = new TcpListener(ipAddress, port);
        _generator = generator;
    }

    public async Task RunAsync(CancellationToken ct)
    {
        _tcpListener.Start();

        try
        {
            while (!ct.IsCancellationRequested)
            {
                TcpClient client;
                try 
                { 
                    client = await _tcpListener.AcceptTcpClientAsync(ct); 
                }
                catch (OperationCanceledException) 
                {
                    break;
                }
                catch (SocketException ex) 
                { 
                    Console.WriteLine($"Ошибка с клиентом: {ex.Message}"); 
                    continue;
                }
                catch (ObjectDisposedException) 
                { 
                    break; 
                }

                var clientId = Guid.NewGuid();
                _clients[clientId] = RunAndRemoveAsync(clientId, client, ct);
            }
        }
        finally
        {
            _tcpListener.Stop();
            try 
            {
                await Task.WhenAll(_clients.Values).ConfigureAwait(false); 
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) 
            { 
            
            }
            catch (Exception ex) 
            {
                Console.Error.WriteLine($"Ошибка ожидания клиентов: {ex.Message}"); 
            }
        }
    }

    private async Task RunAndRemoveAsync(Guid id, TcpClient client, CancellationToken ct)
    {
        try
        {
            await HandleClientAsync(client, ct).ConfigureAwait(false);
        }
        finally
        {
            _clients.TryRemove(id, out _);
        }
    }

    private async Task HandleClientAsync(TcpClient client, CancellationToken ct)
    {
        using (client)
        {
            client.NoDelay = true;
            var stream = client.GetStream();
            stream.WriteTimeout = 5000;
            var remote = client.Client.RemoteEndPoint;
            Console.WriteLine($"Клиент подключен: {remote}");

            try
            {
                using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(500));
                while (await timer.WaitForNextTickAsync(ct))
                {
                    var code = _generator.Next();                 
                    await ProtocolWriter.WriteMessageAsync(stream, code, ct); 
                }
            }
            catch (OperationCanceledException ex) 
            {

            }
            catch (IOException ex)
            { 
                Console.WriteLine($"Клиент {remote} отключен: {ex.Message}"); 
            }
            catch (SocketException ex) 
            { 
                Console.WriteLine($"Ошибка сокета {remote}: {ex.Message}"); 
            }
            finally 
            {
                Console.WriteLine($"Клиент отключен: {remote}"); 
            }
        }
    }

    public async ValueTask DisposeAsync()
    {
        _tcpListener.Stop();
        Task[] snapshot;
        lock (_clients) snapshot = _clients.Values.ToArray();
        try { await Task.WhenAll(snapshot).ConfigureAwait(false); }
        catch { }
    }
}
