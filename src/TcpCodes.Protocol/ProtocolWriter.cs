using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Text;

namespace TcpCodes.Protocol;

public static class ProtocolWriter
{
    public static async Task WriteMessageAsync(Stream stream, string message, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(stream);
        ArgumentNullException.ThrowIfNull(message);

        var payload = Encoding.UTF8.GetBytes(message);
        if (payload.Length > ProtocolOptions.MaxMessageSize)
            throw new ArgumentException($"Сообщение {payload.Length} байт превышает {ProtocolOptions.MaxMessageSize}.");

        var header = new byte[ProtocolOptions.HeaderSize];
        BinaryPrimitives.WriteInt32BigEndian(header, payload.Length);

        await stream.WriteAsync(header, ct).ConfigureAwait(false);
        await stream.WriteAsync(payload, ct).ConfigureAwait(false);
        await stream.FlushAsync(ct).ConfigureAwait(false);
    }
}
