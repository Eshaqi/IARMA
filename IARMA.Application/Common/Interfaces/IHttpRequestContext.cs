
namespace IARMA.Application.Common.Interfaces;

public interface IHttpRequestContext
{
    string ClientIp { get; }
    string? UserAgent { get; }
}
