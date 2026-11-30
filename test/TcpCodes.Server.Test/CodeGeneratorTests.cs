using TcpCodes.Server.Core;
using Xunit;

namespace TcpCodes.Server.Tests;

public class CodeGeneratorTests
{
    [Fact]
    public void Next_HasGs1Structure_Ai01_14digits_Ai21_serial()
    {
        var gen = new CodeGenerator(10);

        var code = gen.Next();

        Xunit.Assert.Matches(@"^01\d{14}21[0-9A-Za-z!""%&'()*+,\-./:;<=>?_]{10}$", code);
    }

    [InlineData(1)]
    [InlineData(10)]
    [InlineData(20)]
    public void Next_SerialLength_MatchesConstructorArgument(int serialLength)
    {
        var gen = new CodeGenerator(serialLength);

        var code = gen.Next();

        Xunit.Assert.Equal(18 + serialLength, code.Length);
        Xunit.Assert.StartsWith("01", code);
        Xunit.Assert.Equal("21", code.Substring(16, 2));
        Xunit.Assert.Equal(serialLength, code.Length - 18);
    }

    [Fact]
    public void Next_AllCharactersInSerial_AreWithinCset82()
    {
        const string cset82 = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz!\"%&'()*+,-./:;<=>?_";
        var gen = new CodeGenerator(20);

        for (int i = 0; i < 1000; i++)
        {
            var serial = gen.Next().Substring(18);
            Xunit.Assert.All(serial, c => Xunit.Assert.Contains(c, cset82));
        }
    }

    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(21)]
    [InlineData(int.MaxValue)]
    public void Constructor_InvalidLength_Throws(int badLength)
    {
        Xunit.Assert.Throws<ArgumentOutOfRangeException>(() => new CodeGenerator(badLength));
    }

    [InlineData(1)]
    [InlineData(20)]
    public void Constructor_BoundaryLengths_AreAccepted(int goodLength)
    {
        var gen = new CodeGenerator(goodLength);
        Xunit.Assert.NotNull(gen.Next());
    }
}