using System.Security.Claims;

namespace TestAspire.Web._Authentication;

internal static class ClaimsPrincipalExtensions
{
    extension(ClaimsPrincipal user)
    {
        internal string? Username => user.FindFirstValue("preferred_username");
        internal string? Name => user.FindFirstValue("name");
        internal string? Firstname => user.FindFirstValue("given_name");
        internal string? Lastname => user.FindFirstValue("family_name");
        internal string? Id => user.FindFirstValue("sid");
        internal string? Email => user.FindFirstValue("email");
    }
}