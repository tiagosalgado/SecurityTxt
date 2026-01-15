using System;

namespace SecurityTxt
{
    public class SecurityTxtBuilder
    {
        private readonly SecurityTxtOptions _options = new();
        public SecurityTxtOptions Build() => _options;

        public SecurityTxtBuilder WithContact(params string[] contact)
        {
            _options.Contact = contact;
            return this;
        }

        public SecurityTxtBuilder WithExpires(DateTime? date)
        {
            _options.Expires = date;
            return this;
        }

        public SecurityTxtBuilder WithEncryption(params string[] encryption)
        {
            _options.Encryption = encryption;
            return this;
        }

        public SecurityTxtBuilder WithAcknowledgments(params string[] acknowledgments)
        {
            _options.Acknowledgments = acknowledgments;
            return this;
        }

        public SecurityTxtBuilder WithPreferredLanguages(string languages)
        {
            _options.PreferredLanguages = languages;
            return this;
        }

        public SecurityTxtBuilder WithCanonical(params string[] canonical)
        {
            _options.Canonical = canonical;
            return this;
        }

        public SecurityTxtBuilder WithPolicy(params string[] policy)
        {
            _options.Policy = policy;
            return this;
        }

        public SecurityTxtBuilder WithHiring(params string[] hiring)
        {
            _options.Hiring = hiring;
            return this;
        }
    }
}