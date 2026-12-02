using Microsoft.AspNetCore.Http;
using SecurityTxt;

// Lives in this namespace so the extension methods are available without an extra using.
namespace Microsoft.AspNetCore.Builder;

/// <summary>
/// Serves security.txt from the middleware pipeline.
/// </summary>
public static class SecurityTxtApplicationBuilderExtensions
{
    /// <summary>
    /// Serves security.txt at <c>/.well-known/security.txt</c>.
    /// </summary>
    public static IApplicationBuilder UseSecurityTxt(this IApplicationBuilder applicationBuilder)
        => UseSecurityTxt(applicationBuilder, SecurityTxtResponder.DefaultPath);

    /// <summary>
    /// Serves security.txt at <paramref name="path"/>. Only <c>GET</c> and <c>HEAD</c> are answered;
    /// other methods get <c>405 Method Not Allowed</c>.
    /// </summary>
    public static IApplicationBuilder UseSecurityTxt(this IApplicationBuilder applicationBuilder, string path)
    {
        ArgumentNullException.ThrowIfNull(applicationBuilder);
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        var responder = SecurityTxtResponder.Resolve(applicationBuilder.ApplicationServices);
        var target = new PathString(path);
        var redirect = responder.ShouldRedirect(target);

        return applicationBuilder.Use((context, next) =>
        {
            var requestPath = context.Request.Path;

            if (requestPath.Equals(target, StringComparison.OrdinalIgnoreCase))
            {
                return responder.ServeAsync(context);
            }

            if (redirect && requestPath.Equals(SecurityTxtResponder.LegacyPath, StringComparison.OrdinalIgnoreCase))
            {
                return SecurityTxtResponder.RedirectAsync(context, target);
            }

            return next(context);
        });
    }
}
