using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace SecurityTxt.Tests;

public class SecurityTxtTests
{
    private const string DefaultUrl = "/.well-known/security.txt";

    private const string ExpectedContent =
        "Contact: mailto:test@example.com\n" +
        "Expires: 2030-08-31T23:00:00.000Z\n";

    public enum Hosting { Middleware, Endpoint }

    private static void ConfigureValid(SecurityTxtBuilder builder) => builder
        .WithContact("mailto:test@example.com")
        .WithExpires(new DateTimeOffset(2030, 8, 31, 23, 0, 0, TimeSpan.Zero));

    private static async Task<WebApplication> StartAsync(
        Hosting hosting,
        Action<IServiceCollection> services,
        string? path = null)
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.WebHost.UseTestServer();
        builder.Logging.ClearProviders();
        services(builder.Services);

        var app = builder.Build();
        if (hosting == Hosting.Middleware)
        {
            if (path is null) { app.UseSecurityTxt(); } else { app.UseSecurityTxt(path); }
        }
        else
        {
            if (path is null) { app.MapSecurityTxt(); } else { app.MapSecurityTxt(path); }
        }

        await app.StartAsync(TestContext.Current.CancellationToken);
        return app;
    }

    private static Task<HttpResponseMessage> SendAsync(WebApplication app, HttpMethod method, string url) =>
        app.GetTestClient().SendAsync(new HttpRequestMessage(method, url), TestContext.Current.CancellationToken);

    [Theory]
    [InlineData(Hosting.Middleware)]
    [InlineData(Hosting.Endpoint)]
    public async Task Get_Returns_Content_As_Utf8_Plain_Text(Hosting hosting)
    {
        // Arrange
        await using var app = await StartAsync(hosting, s => s.AddSecurityTxt(ConfigureValid));

        // Act
        var response = await SendAsync(app, HttpMethod.Get, DefaultUrl);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Content.Headers.ContentType!.ToString().ShouldBe("text/plain; charset=utf-8");
        response.Content.Headers.ContentLength.ShouldBe(ExpectedContent.Length);
        (await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken)).ShouldBe(ExpectedContent);
    }

    [Theory]
    [InlineData(Hosting.Middleware)]
    [InlineData(Hosting.Endpoint)]
    public async Task Head_Returns_Headers_Without_Body(Hosting hosting)
    {
        // Arrange
        await using var app = await StartAsync(hosting, s => s.AddSecurityTxt(ConfigureValid));

        // Act
        var response = await SendAsync(app, HttpMethod.Head, DefaultUrl);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Content.Headers.ContentType!.ToString().ShouldBe("text/plain; charset=utf-8");
        (await response.Content.ReadAsByteArrayAsync(TestContext.Current.CancellationToken)).ShouldBeEmpty();
    }

    [Theory]
    [InlineData(Hosting.Middleware)]
    [InlineData(Hosting.Endpoint)]
    public async Task Other_Methods_Are_Not_Allowed(Hosting hosting)
    {
        // Arrange
        await using var app = await StartAsync(hosting, s => s.AddSecurityTxt(ConfigureValid));

        // Act
        var response = await SendAsync(app, HttpMethod.Post, DefaultUrl);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.MethodNotAllowed);
        response.Content.Headers.Allow.ShouldBe(["GET", "HEAD"], ignoreOrder: true);
    }

    [Theory]
    [InlineData(Hosting.Middleware, "/.well-known/security.txt/extra")]
    [InlineData(Hosting.Middleware, "/security.txt")]
    [InlineData(Hosting.Endpoint, "/.well-known/security.txt/extra")]
    [InlineData(Hosting.Endpoint, "/security.txt")]
    public async Task Other_Paths_Are_Not_Served(Hosting hosting, string url)
    {
        // Arrange
        await using var app = await StartAsync(hosting, s => s.AddSecurityTxt(ConfigureValid));

        // Act
        var response = await SendAsync(app, HttpMethod.Get, url);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Theory]
    [InlineData(Hosting.Middleware)]
    [InlineData(Hosting.Endpoint)]
    public async Task Serves_Custom_Path(Hosting hosting)
    {
        // Arrange
        await using var app = await StartAsync(hosting, s => s.AddSecurityTxt(ConfigureValid), path: "/custom/security.txt");

        // Act
        var customPathResponse = await SendAsync(app, HttpMethod.Get, "/custom/security.txt");
        var defaultPathResponse = await SendAsync(app, HttpMethod.Get, DefaultUrl);

        // Assert
        customPathResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        defaultPathResponse.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Theory]
    [InlineData(Hosting.Middleware)]
    [InlineData(Hosting.Endpoint)]
    public async Task Legacy_Path_Redirects_When_Enabled(Hosting hosting)
    {
        // Arrange
        await using var app = await StartAsync(
            hosting, s => s.AddSecurityTxt(b => ConfigureValid(b.WithLegacyPathRedirect())));

        // Act
        var response = await SendAsync(app, HttpMethod.Get, "/security.txt");

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.MovedPermanently);
        response.Headers.Location!.ToString().ShouldBe(DefaultUrl);
    }

    [Theory]
    [InlineData(Hosting.Middleware)]
    [InlineData(Hosting.Endpoint)]
    public async Task Invalid_Options_Throw_At_Startup(Hosting hosting)
    {
        // Arrange
        Func<Task> start = () => StartAsync(hosting, s => s.AddSecurityTxt(b => b.WithContact("http://example.com")));

        // Act
        var exception = await Record.ExceptionAsync(start);

        // Assert
        var validationException = exception.ShouldBeOfType<OptionsValidationException>();
        validationException.Failures.ShouldContain(f => f.Contains("Expires is required"));
        validationException.Failures.ShouldContain(f => f.Contains("must use https://"));
    }

    [Theory]
    [InlineData(Hosting.Middleware)]
    [InlineData(Hosting.Endpoint)]
    public async Task Missing_Registration_Throws_Clear_Error(Hosting hosting)
    {
        // Arrange
        Func<Task> start = () => StartAsync(hosting, _ => { });

        // Act
        var exception = await Record.ExceptionAsync(start);

        // Assert
        exception.ShouldBeOfType<InvalidOperationException>().Message.ShouldContain("AddSecurityTxt");
    }

    [Fact]
    public async Task Binds_From_Configuration_And_Merges_With_Builder()
    {
        // Arrange
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["SecurityTxt:Contact:0"] = "mailto:test@example.com",
                ["SecurityTxt:Expires"] = "2030-08-31T23:00:00Z",
                ["SecurityTxt:RedirectFromLegacyPath"] = "true",
            })
            .Build();

        await using var app = await StartAsync(Hosting.Endpoint, s => s
            .AddSecurityTxt(configuration.GetSection("SecurityTxt"))
            .AddSecurityTxt(b => b.WithPolicy("https://example.com/policy")));

        // Act
        var response = await SendAsync(app, HttpMethod.Get, DefaultUrl);
        var legacyResponse = await SendAsync(app, HttpMethod.Get, "/security.txt");

        // Assert
        (await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken))
            .ShouldBe(ExpectedContent + "Policy: https://example.com/policy\n");
        legacyResponse.StatusCode.ShouldBe(HttpStatusCode.MovedPermanently);
    }

    [Fact]
    public async Task Signer_Output_Is_Served()
    {
        // Arrange
        await using var app = await StartAsync(Hosting.Middleware, s => s
            .AddSingleton<ISecurityTxtSigner, FakeSigner>()
            .AddSecurityTxt(ConfigureValid));

        // Act
        var response = await SendAsync(app, HttpMethod.Get, DefaultUrl);

        // Assert
        (await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken))
            .ShouldBe("-----BEGIN PGP SIGNED MESSAGE-----\n" + ExpectedContent + "-----END PGP SIGNATURE-----\n");
    }

    private sealed class FakeSigner : ISecurityTxtSigner
    {
        public string Sign(string content) =>
            "-----BEGIN PGP SIGNED MESSAGE-----\n" + content + "-----END PGP SIGNATURE-----\n";
    }
}
