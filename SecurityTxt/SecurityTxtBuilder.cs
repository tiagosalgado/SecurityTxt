namespace SecurityTxt;

/// <summary>
/// Fluent builder for <see cref="SecurityTxtOptions"/>.
/// Methods that take several values add to any values already set.
/// </summary>
public sealed class SecurityTxtBuilder
{
    private readonly SecurityTxtOptions _options;

    /// <summary>Creates a builder for a new, empty <see cref="SecurityTxtOptions"/>.</summary>
    public SecurityTxtBuilder() : this(new SecurityTxtOptions())
    {
    }

    internal SecurityTxtBuilder(SecurityTxtOptions options) => _options = options;

    /// <summary>Returns the configured options.</summary>
    public SecurityTxtOptions Build() => _options;

    /// <summary>Adds comment lines to the top of the file.</summary>
    public SecurityTxtBuilder WithComment(params string[] comments)
    {
        _options.Comments = Append(_options.Comments, comments);
        return this;
    }

    /// <summary>Adds contact URIs (required), e.g. <c>mailto:security@example.com</c>.</summary>
    public SecurityTxtBuilder WithContact(params string[] contact)
    {
        _options.Contact = Append(_options.Contact, contact);
        return this;
    }

    /// <summary>Sets when the file should be considered stale (required).</summary>
    public SecurityTxtBuilder WithExpires(DateTimeOffset expires)
    {
        _options.Expires = expires;
        return this;
    }

    /// <summary>Adds links to encryption keys.</summary>
    public SecurityTxtBuilder WithEncryption(params string[] encryption)
    {
        _options.Encryption = Append(_options.Encryption, encryption);
        return this;
    }

    /// <summary>Adds links to acknowledgments pages.</summary>
    public SecurityTxtBuilder WithAcknowledgments(params string[] acknowledgments)
    {
        _options.Acknowledgments = Append(_options.Acknowledgments, acknowledgments);
        return this;
    }

    /// <summary>Sets the comma-separated list of preferred language codes.</summary>
    public SecurityTxtBuilder WithPreferredLanguages(string languages)
    {
        _options.PreferredLanguages = languages;
        return this;
    }

    /// <summary>Adds canonical URIs of the security.txt file.</summary>
    public SecurityTxtBuilder WithCanonical(params string[] canonical)
    {
        _options.Canonical = Append(_options.Canonical, canonical);
        return this;
    }

    /// <summary>Adds links to security policies.</summary>
    public SecurityTxtBuilder WithPolicy(params string[] policy)
    {
        _options.Policy = Append(_options.Policy, policy);
        return this;
    }

    /// <summary>Adds links to security-related job openings.</summary>
    public SecurityTxtBuilder WithHiring(params string[] hiring)
    {
        _options.Hiring = Append(_options.Hiring, hiring);
        return this;
    }

    /// <summary>Adds links to CSAF provider metadata.</summary>
    public SecurityTxtBuilder WithCsaf(params string[] csaf)
    {
        _options.Csaf = Append(_options.Csaf, csaf);
        return this;
    }

    /// <summary>Redirects the legacy <c>/security.txt</c> path to the security.txt endpoint.</summary>
    public SecurityTxtBuilder WithLegacyPathRedirect(bool enabled = true)
    {
        _options.RedirectFromLegacyPath = enabled;
        return this;
    }

    private static string[] Append(string[]? existing, string[]? values) =>
        [.. existing ?? [], .. values ?? []];
}
