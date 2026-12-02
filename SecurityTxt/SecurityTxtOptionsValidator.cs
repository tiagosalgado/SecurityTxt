using Microsoft.Extensions.Options;

namespace SecurityTxt;

/// <summary>
/// Validates <see cref="SecurityTxtOptions"/> against RFC 9116 when the application starts.
/// </summary>
internal sealed class SecurityTxtOptionsValidator : IValidateOptions<SecurityTxtOptions>
{
    public ValidateOptionsResult Validate(string? name, SecurityTxtOptions options)
    {
        var errors = new List<string>();

        if (options.Contact.Length == 0 || options.Contact.All(string.IsNullOrWhiteSpace))
        {
            errors.Add("Contact is required (RFC 9116 section 2.5.3).");
        }

        if (options.Expires is null)
        {
            errors.Add("Expires is required (RFC 9116 section 2.5.5).");
        }

        ValidateUris(errors, nameof(options.Contact), options.Contact);
        ValidateUris(errors, nameof(options.Encryption), options.Encryption);
        ValidateUris(errors, nameof(options.Acknowledgments), options.Acknowledgments);
        ValidateUris(errors, nameof(options.Canonical), options.Canonical);
        ValidateUris(errors, nameof(options.Policy), options.Policy);
        ValidateUris(errors, nameof(options.Hiring), options.Hiring);
        ValidateUris(errors, nameof(options.Csaf), options.Csaf);

        ValidateSingleLine(errors, nameof(options.PreferredLanguages), options.PreferredLanguages);
        foreach (var comment in options.Comments ?? [])
        {
            ValidateSingleLine(errors, nameof(options.Comments), comment);
        }

        return errors.Count == 0
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(errors.Select(e => "security.txt: " + e));
    }

    private static void ValidateUris(List<string> errors, string field, string[]? values)
    {
        foreach (var value in values ?? [])
        {
            if (string.IsNullOrWhiteSpace(value) || !ValidateSingleLine(errors, field, value))
            {
                continue;
            }

            // On Unix, "/path" parses as an absolute file:// URI, so also require the scheme to be written out.
            if (!Uri.TryCreate(value, UriKind.Absolute, out var uri)
                || !value.StartsWith(uri.Scheme + ":", StringComparison.OrdinalIgnoreCase))
            {
                errors.Add($"{field} value '{value}' must be an absolute URI, e.g. 'https://...' or 'mailto:...'.");
            }
            else if (uri.Scheme == Uri.UriSchemeHttp)
            {
                errors.Add($"{field} value '{value}' must use https:// (RFC 9116 section 2.3).");
            }
        }
    }

    private static bool ValidateSingleLine(List<string> errors, string field, string? value)
    {
        if (value is not null && value.AsSpan().ContainsAny('\r', '\n'))
        {
            errors.Add($"{field} values must not contain line breaks.");
            return false;
        }

        return true;
    }
}
