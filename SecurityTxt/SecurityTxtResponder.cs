using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace SecurityTxt;

/// <summary>
/// Holds the rendered (and optionally signed) security.txt document and writes it to responses.
/// Created once per application by <c>AddSecurityTxt</c>; the content is fixed at startup.
/// </summary>
internal sealed class SecurityTxtResponder
{
    public const string DefaultPath = "/.well-known/security.txt";
    public const string ContentType = "text/plain; charset=utf-8";
    public static readonly PathString LegacyPath = new("/security.txt");

    private static readonly string[] _allowedMethods = [HttpMethods.Get, HttpMethods.Head];
    private readonly byte[] _body;

    private SecurityTxtResponder(byte[] body, bool redirectFromLegacyPath)
    {
        _body = body;
        RedirectFromLegacyPath = redirectFromLegacyPath;
    }

    public static IReadOnlyList<string> AllowedMethods => _allowedMethods;

    public bool RedirectFromLegacyPath { get; }

    public static SecurityTxtResponder Create(IServiceProvider services)
    {
        // Accessing Value runs SecurityTxtOptionsValidator and throws OptionsValidationException when invalid.
        var options = services.GetRequiredService<IOptions<SecurityTxtOptions>>().Value;
        var content = SecurityTxtWriter.Write(options);

        var signer = services.GetService<ISecurityTxtSigner>();
        if (signer is not null)
        {
            content = signer.Sign(content);
        }

        return new SecurityTxtResponder(Encoding.UTF8.GetBytes(content), options.RedirectFromLegacyPath);
    }

    public static SecurityTxtResponder Resolve(IServiceProvider services) =>
        services.GetService<SecurityTxtResponder>()
        ?? throw new InvalidOperationException(
            "security.txt services are not registered. Call services.AddSecurityTxt(...) before mapping the endpoint.");

    public bool ShouldRedirect(PathString target) =>
        RedirectFromLegacyPath && !LegacyPath.Equals(target, StringComparison.OrdinalIgnoreCase);

    public Task ServeAsync(HttpContext context)
    {
        var request = context.Request;
        var response = context.Response;

        if (!HttpMethods.IsGet(request.Method) && !HttpMethods.IsHead(request.Method))
        {
            response.StatusCode = StatusCodes.Status405MethodNotAllowed;
            response.Headers.Allow = string.Join(", ", _allowedMethods);
            return Task.CompletedTask;
        }

        response.StatusCode = StatusCodes.Status200OK;
        response.ContentType = ContentType;
        response.ContentLength = _body.Length;

        return HttpMethods.IsHead(request.Method)
            ? Task.CompletedTask
            : response.Body.WriteAsync(_body, context.RequestAborted).AsTask();
    }

    public static Task RedirectAsync(HttpContext context, PathString target)
    {
        context.Response.Redirect(context.Request.PathBase.Add(target), permanent: true);
        return Task.CompletedTask;
    }
}
