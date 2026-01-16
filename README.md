[![.NET](https://github.com/tiagosalgado/SecurityTxt/actions/workflows/dotnet.yml/badge.svg)](https://github.com/tiagosalgado/SecurityTxt/actions/workflows/dotnet.yml)

This package offers a seamless solution for .NET applications to effortlessly integrate the security.txt file as middleware. 
Security.txt, a proposed standard by IETF, serves as a mechanism for website owners to communicate security-related information to security researchers, bug bounty hunters, and other concerned parties.

You can read more about the RFC 9116 in https://www.rfc-editor.org/rfc/rfc9116

---

## Get Started

### Install package

```
dotnet add package SecurityTxt
```

### Add the code

```csharp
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
```

```csharp
// Configure the HTTP request pipeline.
app.UseSecurityTxt();
```

### Validate

Navigate to https://localhost:PORT/.well-known/security.txt
