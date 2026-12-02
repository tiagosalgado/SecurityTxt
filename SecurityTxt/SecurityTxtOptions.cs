namespace SecurityTxt;

/// <summary>
/// The content of a security.txt file, as defined by RFC 9116.
/// Configure it with <see cref="SecurityTxtBuilder"/>, or bind it from configuration.
/// </summary>
public sealed class SecurityTxtOptions
{
    /// <summary>
    /// Comment lines written at the top of the file, each prefixed with <c>#</c>.
    /// </summary>
    public string[]? Comments { get; set; }

    /// <summary>
    /// Required. A link or e-mail address for people to contact you about security issues.
    /// Remember to include "https://" for URLs, and "mailto:" for e-mails.
    /// </summary>
    public string[] Contact { get; set; } = [];

    /// <summary>
    /// Required. The date and time when the content of the security.txt file should be considered stale
    /// (so security researchers should then not trust it). It is always written in UTC.
    /// RFC 9116 recommends a value less than a year into the future.
    /// </summary>
    public DateTimeOffset? Expires { get; set; }

    /// <summary>
    /// A link to a key which security researchers should use to securely talk to you.
    /// Remember to include "https://".
    /// </summary>
    public string[]? Encryption { get; set; }

    /// <summary>
    /// A link to a web page where you say thank you to security researchers who have helped you.
    /// Remember to include "https://".
    /// </summary>
    public string[]? Acknowledgments { get; set; }

    /// <summary>
    /// A comma-separated list of language codes that your security team speaks.
    /// </summary>
    public string? PreferredLanguages { get; set; }

    /// <summary>
    /// The URLs for accessing your security.txt file.
    /// It is important to include this if you are digitally signing the security.txt file,
    /// so that the location of the security.txt file can be digitally signed too.
    /// </summary>
    public string[]? Canonical { get; set; }

    /// <summary>
    /// A link to a policy detailing what security researchers should do when searching for or reporting security issues.
    /// Remember to include "https://".
    /// </summary>
    public string[]? Policy { get; set; }

    /// <summary>
    /// A link to any security-related job openings in your organisation.
    /// Remember to include "https://".
    /// </summary>
    public string[]? Hiring { get; set; }

    /// <summary>
    /// A link to the provider-metadata.json of your CSAF (Common Security Advisory Framework) provider.
    /// Remember to include "https://".
    /// </summary>
    public string[]? Csaf { get; set; }

    /// <summary>
    /// When <see langword="true"/>, requests to the legacy <c>/security.txt</c> path are permanently
    /// redirected to the security.txt endpoint, as allowed by RFC 9116 section 3. Not written to the file.
    /// </summary>
    public bool RedirectFromLegacyPath { get; set; }

    /// <summary>
    /// Renders the security.txt file content (unsigned), using <c>\n</c> line endings.
    /// </summary>
    public override string ToString() => SecurityTxtWriter.Write(this);
}
