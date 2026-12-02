using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using SecurityTxt;

// Lives in this namespace so the extension methods are available without an extra using.
namespace Microsoft.AspNetCore.Builder;

/// <summary>
/// Serves security.txt as a routed endpoint.
/// </summary>
public static class SecurityTxtEndpointRouteBuilderExtensions
{
    /// <summary>
    /// Maps security.txt at <paramref name="path"/> (default <c>/.well-known/security.txt</c>) for <c>GET</c> and <c>HEAD</c>.
    /// The returned builder applies conventions (e.g. <c>CacheOutput()</c>, <c>RequireRateLimiting()</c>)
    /// to the security.txt endpoint and, when enabled, the legacy-path redirect.
    /// </summary>
    public static IEndpointConventionBuilder MapSecurityTxt(
        this IEndpointRouteBuilder endpoints,
        string path = SecurityTxtResponder.DefaultPath)
    {
        ArgumentNullException.ThrowIfNull(endpoints);
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        var responder = SecurityTxtResponder.Resolve(endpoints.ServiceProvider);
        var target = new PathString(path);
        var group = endpoints.MapGroup(string.Empty);

        group.MapMethods(path, SecurityTxtResponder.AllowedMethods, responder.ServeAsync)
            .WithDisplayName("security.txt")
            .ExcludeFromDescription();

        if (responder.ShouldRedirect(target))
        {
            group.MapMethods(
                    SecurityTxtResponder.LegacyPath.Value!,
                    SecurityTxtResponder.AllowedMethods,
                    context => SecurityTxtResponder.RedirectAsync(context, target))
                .WithDisplayName("security.txt legacy redirect")
                .ExcludeFromDescription();
        }

        return group;
    }
}
