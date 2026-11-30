using System;
using System.Collections.Generic;
using System.Text;
using TcpCodes.Client.Abstract;

namespace TcpCodes.Client.Infrastructure;

public class CodesRepository : ICodesRepository, IAsyncDisposable
{
    private StreamWriter _writer;

    public CodesRepository(string path)
    {
        _writer = new StreamWriter(path, true, Encoding.UTF8);
        _writer.AutoFlush = false;
    }

    public async Task AppendAsync(string code, CancellationToken ct = default)
    {
        await _writer.WriteLineAsync(code.AsMemory(), ct).ConfigureAwait(false);
        await _writer.FlushAsync().ConfigureAwait(false);
    }

    public async ValueTask DisposeAsync()
    {
        await _writer.FlushAsync().ConfigureAwait(false);
        await _writer.DisposeAsync().ConfigureAwait(false);
    }
}
