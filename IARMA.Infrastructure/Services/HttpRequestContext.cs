
using IARMA.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;

namespace IARMA.Infrastructure.Services;

public class HttpRequestContext : IHttpRequestContext
{
    private readonly IHttpContextAccessor _http;

    public HttpRequestContext(IHttpContextAccessor http)
    {
        _http = http;
    }

    public string ClientIp
    {
        get
        {
            var ctx = _http.HttpContext;
            var forwarded = ctx?.Request?.Headers["X-Forwarded-For"].ToString();
            if(!string.IsNullOrWhiteSpace(forwarded))
            {
                return forwarded.Split(',')[0].Trim();
            }
            return ctx?.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        }
    }

    public string? UserAgent => _http.HttpContext?.Request?.Headers["User-Agent"].ToString();
}
