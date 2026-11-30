namespace TcpCodes.Client.Abstract;

public interface ICodesRepository
{
    public Task AppendAsync(string code, CancellationToken ct = default);

}