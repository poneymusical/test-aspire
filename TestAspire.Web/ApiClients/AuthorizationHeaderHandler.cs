using Microsoft.AspNetCore.Authentication;

namespace TestAspire.Web.ApiClients;

public class AuthorizationHeaderHandler(IHttpContextAccessor httpContextAccessor) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var httpContext = httpContextAccessor.HttpContext;
        var accessToken = httpContext is not null ? await httpContext.GetTokenAsync("access_token") : null;
        if (string.IsNullOrEmpty(accessToken))
            throw new Exception("Could not retrieve access token from HttpContext.");
        
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
        return await base.SendAsync(request, cancellationToken);
    }
}
