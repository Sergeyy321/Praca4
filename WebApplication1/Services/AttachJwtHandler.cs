using System.Net.Http.Headers;
using Microsoft.AspNetCore.Http;

namespace WebApplication1.Services;

public class AttachJwtHandler : DelegatingHandler
{
    private readonly IHttpContextAccessor _ctx;

    public AttachJwtHandler(IHttpContextAccessor ctx)
    {
        _ctx = ctx;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        try
        {
            var token = _ctx.HttpContext?.Request?.Cookies["JWT"];
            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }
        catch { }

        return base.SendAsync(request, cancellationToken);
    }
}
