using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using TcpCodes.Client.Abstract;
using TcpCodes.Protocol;

namespace TcpCodes.Client.Infrastructure;

public class CodeClient
{
    private readonly string _serverHost;
    private readonly int _serverPort;
    private readonly ICodesRepository _codesRepository;
    private readonly TimeSpan _initialReconnectDelay;
    private readonly TimeSpan _maxReconnectDelay;

    public CodeClient(
        string serverHost,
        int serverPort,
        ICodesRepository codesRepository,
        TimeSpan initialReconnectDelay,
        TimeSpan maxReconnectDelay)
    {
        _serverHost = serverHost;
        _serverPort = serverPort;
        _codesRepository = codesRepository;
        _initialReconnectDelay = initialReconnectDelay;
        _maxReconnectDelay = maxReconnectDelay;
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        var delay = _initialReconnectDelay;

        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                await ConnectAndWriteAsync(cancellationToken).ConfigureAwait(false);
                delay = _initialReconnectDelay;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Соединение потеряно: {ex.Message}");
            }

            try 
            { 
                await Task.Delay(delay, cancellationToken).ConfigureAwait(false); 
            }
            catch (OperationCanceledException) 
            { 
                break; 
            }

            delay = TimeSpan.FromMilliseconds(Math.Min(delay.TotalMilliseconds * 2, _maxReconnectDelay.TotalMilliseconds));
        }
    }

    private async Task ConnectAndWriteAsync(CancellationToken cancellationToken)
    {
        using var client = new TcpClient();
        await client.ConnectAsync(_serverHost, _serverPort, cancellationToken).ConfigureAwait(false);

        var stream = client.GetStream();

        while (!cancellationToken.IsCancellationRequested)
        {
            var message = await ProtocolReader.ReadMessageAsync(stream, cancellationToken);
            if (string.IsNullOrEmpty(message))
                return;

            await _codesRepository.AppendAsync(message, cancellationToken).ConfigureAwait(false);
            Console.WriteLine($"Сохранен код {message}");
        }
    }
}
