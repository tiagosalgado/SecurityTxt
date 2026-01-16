using System;
using System.Globalization;
using System.Text;

namespace SecurityTxt
{
    public sealed class SecurityTxtOptions
    {
        /// <summary>
        /// A link or e-mail address for people to contact you about security issues.
        /// Remember to include "https://" for URLs, and "mailto:" for e-mails.
        /// </summary>
        public string[] Contact { get; set; } = [];

        /// <summary>
        /// The date and time when the content of the security.txt file should be considered stale (so security researchers should then not trust it).
        /// Make sure you update this value periodically and keep your file under review.
        /// </summary>
        public DateTime? Expires { get; set; }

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
        /// You may include more than one language.
        /// </summary>
        public string? PreferredLanguages { get; set; }

        /// <summary>
        /// The URLs for accessing your security.txt file.
        /// It is important to include this if you are digitally signing the security.txt file, so that the location of the security.txt file can be digitally signed too.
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

        public override string ToString()
        {
            var sb = new StringBuilder();
            AppendIfExists(nameof(Contact), Contact);
            AppendLineIfExists(nameof(Expires), Expires?.ToString("yyyy-MM-dd'T'HH:mm:ss.fffK", CultureInfo.InvariantCulture));
            AppendIfExists(nameof(Encryption), Encryption);
            AppendIfExists(nameof(Acknowledgments), Acknowledgments);
            AppendLineIfExists("Preferred-Languages", PreferredLanguages);
            AppendIfExists(nameof(Canonical), Canonical);
            AppendIfExists(nameof(Policy), Policy);
            AppendIfExists(nameof(Hiring), Hiring);
            AppendIfExists("CSAF", Csaf);
            return sb.ToString().Trim();

            void AppendIfExists(string name, string[]? values)
            {
                if (values is null || values.Length <= 0)
                {
                    return;
                }
                
                foreach (var value in values)
                {
                    sb.AppendLine($"{name}: {value}");
                }
            }

            void AppendLineIfExists(string name, string? value)
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    return;
                }
                sb.AppendLine($"{name}: {value}");
            }
        }
    }
}