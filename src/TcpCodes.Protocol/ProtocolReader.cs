using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Text;

namespace TcpCodes.Protocol;

public class ProtocolReader
{
    public static async Task<string?> ReadMessageAsync(Stream stream, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(stream);

        var header = new byte[ProtocolOptions.HeaderSize];
        if (!await TryReadExactlyAsync(stream, header, ct).ConfigureAwait(false))
            return null;

        int length = BinaryPrimitives.ReadInt32BigEndian(header);
        if(length > ProtocolOptions.MaxMessageSize)
            throw new ArgumentOutOfRangeException($"Недопустимая длина кадра: {length} байт");

        if (length == 0)
            return string.Empty;

        var payload = new byte[length];
        if (!await TryReadExactlyAsync(stream, payload, ct).ConfigureAwait(false))
            throw new EndOfStreamException("Поток закрыт в середине кадра.");

        return Encoding.UTF8.GetString(payload);
    }

    private static async Task<bool> TryReadExactlyAsync(Stream stream, byte[] buffer, CancellationToken ct)
    {
        int total = 0;
        while (total < buffer.Length)
        {
            int read = await stream.ReadAsync(buffer.AsMemory(total), ct).ConfigureAwait(false);
            if (read == 0)
                return total != 0 ? throw new EndOfStreamException($"EOF после {total} из {buffer.Length} байт.") : false;
            total += read;
        }
        return true;
    }
}
