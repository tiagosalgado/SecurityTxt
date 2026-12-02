using System.Globalization;
using System.Text;

namespace SecurityTxt;

internal static class SecurityTxtWriter
{
    private const string ExpiresFormat = "yyyy-MM-dd'T'HH:mm:ss.fff'Z'";

    public static string Write(SecurityTxtOptions options)
    {
        var sb = new StringBuilder();

        foreach (var comment in options.Comments ?? [])
        {
            sb.Append("# ").Append(comment).Append('\n');
        }

        AppendFields(sb, "Contact", options.Contact);
        AppendField(sb, "Expires", options.Expires?.UtcDateTime.ToString(ExpiresFormat, CultureInfo.InvariantCulture));
        AppendFields(sb, "Encryption", options.Encryption);
        AppendFields(sb, "Acknowledgments", options.Acknowledgments);
        AppendField(sb, "Preferred-Languages", options.PreferredLanguages);
        AppendFields(sb, "Canonical", options.Canonical);
        AppendFields(sb, "Policy", options.Policy);
        AppendFields(sb, "Hiring", options.Hiring);
        AppendFields(sb, "CSAF", options.Csaf);

        return sb.ToString();
    }

    private static void AppendFields(StringBuilder sb, string name, string[]? values)
    {
        foreach (var value in values ?? [])
        {
            AppendField(sb, name, value);
        }
    }

    private static void AppendField(StringBuilder sb, string name, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            sb.Append(name).Append(": ").Append(value).Append('\n');
        }
    }
}
