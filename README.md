[![.NET](https://github.com/tiagosalgado/SecurityTxt/actions/workflows/dotnet.yml/badge.svg)](https://github.com/tiagosalgado/SecurityTxt/actions/workflows/dotnet.yml)
[![NuGet](https://img.shields.io/nuget/v/SecurityTxt.svg)](https://www.nuget.org/packages/SecurityTxt)

This package serves a [security.txt](https://www.rfc-editor.org/rfc/rfc9116) file from ASP.NET Core applications.
Security.txt (RFC 9116) is how website owners tell security researchers, bug bounty hunters and others how to report
security issues.

Supports .NET 10 and .NET 11. No NuGet dependencies, trimming and Native AOT compatible.

---

## Get started

### Install the package

```
dotnet add package SecurityTxt
```

### Configure the content

In code:

```csharp
builder.Services.AddSecurityTxt(x => x
    .WithContact("mailto:security@example.com")
    .WithExpires(DateTimeOffset.UtcNow.AddMonths(11))
    .WithEncryption("https://example.com/pgp-key.txt")
    .WithAcknowledgments("https://example.com/hall-of-fame.html")
    .WithPreferredLanguages("en, pt")
    .WithCanonical("https://example.com/.well-known/security.txt")
    .WithPolicy("https://example.com/security-policy.html")
    .WithHiring("https://example.com/jobs.html")
    .WithCsaf("https://example.com/.well-known/csaf/provider-metadata.json"));
```

Or from configuration, so you can update values such as `Expires` without recompiling:

```csharp
builder.Services.AddSecurityTxt(builder.Configuration.GetSection("SecurityTxt"));
```

```json
{
  "SecurityTxt": {
    "Contact": [ "mailto:security@example.com" ],
    "Expires": "2027-11-30T23:59:59Z",
    "Policy": [ "https://example.com/security-policy.html" ],
    "RedirectFromLegacyPath": true
  }
}
```

Both can be combined: values set in code are added to those from configuration.

### Serve it

As an endpoint (recommended), which lets you add conventions such as output caching or rate limiting:

```csharp
app.MapSecurityTxt();
// e.g. app.MapSecurityTxt().CacheOutput();
```

Or as middleware:

```csharp
app.UseSecurityTxt();
```

Both serve `GET` and `HEAD` requests to `/.well-known/security.txt`. A different path can be passed as an argument.

### Validate

Navigate to `https://localhost:PORT/.well-known/security.txt`.

## Options

| Builder method | Configuration key | Notes |
|---|---|---|
| `WithContact` | `Contact` | **Required.** One or more URIs, e.g. `mailto:`, `tel:` or `https://`. |
| `WithExpires` | `Expires` | **Required.** Written in UTC. RFC 9116 recommends less than a year ahead. |
| `WithEncryption` | `Encryption` | |
| `WithAcknowledgments` | `Acknowledgments` | |
| `WithPreferredLanguages` | `PreferredLanguages` | Comma-separated language codes. |
| `WithCanonical` | `Canonical` | |
| `WithPolicy` | `Policy` | |
| `WithHiring` | `Hiring` | |
| `WithCsaf` | `Csaf` | |
| `WithComment` | `Comments` | Lines written at the top of the file, prefixed with `#`. |
| `WithLegacyPathRedirect` | `RedirectFromLegacyPath` | Permanently redirects `/security.txt` to the security.txt endpoint. |

Calling a builder method more than once adds values rather than replacing them.

## Validation

The content is checked when the application starts, and an `OptionsValidationException` is thrown when:

- `Contact` or `Expires` is missing;
- a URI is not absolute, or uses `http://` instead of `https://`;
- a value contains a line break.

The file is built once at startup, so restart the application after changing its configuration.

## Signing

RFC 9116 recommends signing the file with an OpenPGP cleartext signature. To keep the package free of dependencies,
signing is pluggable: register an `ISecurityTxtSigner` and its output is served instead of the plain content.

```csharp
public sealed class MySigner : ISecurityTxtSigner
{
    // Return an OpenPGP cleartext-signed document, e.g. using BouncyCastle.
    public string Sign(string content) => ...;
}

builder.Services.AddSingleton<ISecurityTxtSigner, MySigner>();
```

When signing, also set `Canonical`.

## Upgrading from 0.x

- Requires .NET 10 or later.
- `Contact` and `Expires` are now required, and URIs are validated; invalid content throws at startup.
- `Expires` is a `DateTimeOffset` and is always written in UTC. Passing a `DateTime` still compiles.
- Builder methods add to existing values instead of replacing them.
- The response is `text/plain; charset=utf-8`, uses `\n` line endings, and ends with a newline.
- Only `GET` and `HEAD` are answered by the middleware; other methods get `405`.
