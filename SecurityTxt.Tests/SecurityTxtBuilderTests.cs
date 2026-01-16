using System;
using Xunit;
using Shouldly;
namespace SecurityTxt.Tests
{
    public class SecurityTxtBuilderTests
    {
        private readonly SecurityTxtBuilder _builder;
        public SecurityTxtBuilderTests()
        {
            _builder = new SecurityTxtBuilder();
        }

        [Fact]
        public void Set_Contacts()
        {
            // Arrange
            var contacts = "mailto:contact@example.com";
            
            // Act
            var result = _builder
                .WithContact(contacts)
                .Build();

            // Assert
            result.Contact.ShouldContain(contacts);
        }

        [Fact]
        public void Set_Expires()
        {
            // Arrange
            var expires = DateTime.UtcNow;
            
            // Act
            var result = _builder
                .WithExpires(expires)
                .Build();

            // Assert
            result.Expires.ShouldBe(expires);
        }
        
        [Fact]
        public void Set_Acknowledgments()
        {
            // Arrange
            var acknowledgments = "acknowledgments";
            
            // Act
            var result = _builder
                .WithAcknowledgments(acknowledgments)
                .Build();

            // Assert
            result.Acknowledgments.ShouldContain(acknowledgments);
        }
        
        [Fact]
        public void Set_Encryption()
        {
            // Arrange
            var encryption = "encryption";
            
            // Act
            var result = _builder
                .WithEncryption(encryption)
                .Build();

            // Assert
            result.Encryption.ShouldContain(encryption);
        }
        
        [Fact]
        public void Set_PreferredLanguages()
        {
            // Arrange
            var languages = "en, pt";
            
            // Act
            var result = _builder
                .WithPreferredLanguages(languages)
                .Build();

            // Assert
            result.PreferredLanguages.ShouldContain(languages);
        }
        
        [Fact]
        public void Set_Canonical()
        {
            // Arrange
            var canonical = "canonical";
            
            // Act
            var result = _builder
                .WithCanonical(canonical)
                .Build();

            // Assert
            result.Canonical.ShouldContain(canonical);
        }
        
        [Fact]
        public void Set_Policy()
        {
            // Arrange
            var policy = "policy";
            
            // Act
            var result = _builder
                .WithPolicy(policy)
                .Build();

            // Assert
            result.Policy.ShouldContain(policy);
        }
        
        [Fact]
        public void Set_Hiring()
        {
            // Arrange
            var hiring = "hiring";
            
            // Act
            var result = _builder
                .WithHiring(hiring)
                .Build();

            // Assert
            result.Hiring.ShouldContain(hiring);
        }

        [Fact]
        public void Set_Csaf()
        {
            // Arrange
            var csaf = "csaf";
            
            // Act
            var result = _builder
                .WithCsaf(csaf)
                .Build();
            
            // Assert
            result.Csaf.ShouldContain(csaf);
        }
    }
}