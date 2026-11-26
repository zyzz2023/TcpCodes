using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace TcpCodes.Server.Core;

/// <summary>
/// Реализация генерации упрощенных сообщений формата GS1
/// в соответствии с AI 01 + AI 21 (до 20 символов)
/// </summary>
public class CodeGenerator
{
    private const string Cset82Alphabet = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz!\"%&'()*+,-./:;<=>?_";
    private readonly int _length;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="length">длина serial строки для AI 21</param>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    public CodeGenerator(int length)
    {
        if(length < 1 || length > 20)
            throw new ArgumentOutOfRangeException(nameof(length), "Длина .");
        
        _length = length;
    }

    public string Next()
    {
        var gtin14 = GenerateGtin14();
        var serial = RandomCset82(_length);

        return $"01{gtin14}21{serial}";
    }

    private string RandomCset82(int length)
    {
        var buf = new char[length];
        for (int i = 0; i < length; i++)
            buf[i] = Cset82Alphabet[RandomNumberGenerator.GetInt32(Cset82Alphabet.Length)];
        return new string(buf);
    }

    private string GenerateGtin14()
    {
        var buffer = new char[14];
        for (int i = 0; i < 13; i++)
            buffer[i] = (char)('0' + RandomNumberGenerator.GetInt32(10));
        // последний символ - контрольный
        buffer[13] = ComputeGtin14CheckDigit(buffer, 13);

        return new string(buffer);
    }

    private char ComputeGtin14CheckDigit(char[] buffer, int length)
    {
        int sum = 0;
        for(int i = 0; i < length; i++)
        {
            int digit = buffer[i] - '0';
            int weight = (length - i) % 2 == 1 ? 3 : 1;
            sum += digit * weight;
        }

        return (char)('0' + (10 - sum % 10) % 10);
    }
}
