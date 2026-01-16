var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder
    .Services
    .AddSecurityTxt(x =>
{
    x
        .WithContact("mailto:security@example.com")
        .WithExpires(DateTime.Now.AddYears(1))
        .WithEncryption("https://example.com/pgp-key.txt")
        .WithAcknowledgments("https://example.com/hall-of-fame.html")
        .WithPreferredLanguages("en, pt")
        .WithCanonical("https://example.com/.well-known/security.txt")
        .WithPolicy("https://example.com/security-policy.html")
        .WithHiring("https://example.com/jobs.html")
        .WithCsaf("https://example.com/.well-known/csaf/provider-metadata.json")
        .Build();
});

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSecurityTxt();

app.Run();