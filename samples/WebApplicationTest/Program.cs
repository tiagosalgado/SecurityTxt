var builder = WebApplication.CreateBuilder(args);

// Content comes from the "SecurityTxt" section of appsettings.json, merged with what is set in code below.
builder.Services
    .AddSecurityTxt(builder.Configuration.GetSection("SecurityTxt"))
    .AddSecurityTxt(x => x
        .WithComment("This is a sample security.txt file")
        .WithEncryption("https://example.com/pgp-key.txt")
        .WithAcknowledgments("https://example.com/hall-of-fame.html")
        .WithPreferredLanguages("en, pt")
        .WithCanonical("https://example.com/.well-known/security.txt")
        .WithPolicy("https://example.com/security-policy.html")
        .WithHiring("https://example.com/jobs.html")
        .WithCsaf("https://example.com/.well-known/csaf/provider-metadata.json")
        .WithLegacyPathRedirect());

var app = builder.Build();

// Serves GET/HEAD /.well-known/security.txt and redirects /security.txt.
// app.UseSecurityTxt() is the middleware alternative.
app.MapSecurityTxt();

app.Run();
