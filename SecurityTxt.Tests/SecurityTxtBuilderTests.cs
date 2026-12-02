namespace SecurityTxt.Tests;

public class SecurityTxtBuilderTests
{
    private readonly SecurityTxtBuilder _builder = new();

    [Fact]
    public void Set_Contacts()
    {
        // Arrange
        const string contact = "mailto:contact@example.com";

        // Act
        var result = _builder.WithContact(contact).Build();

        // Assert
        result.Contact.ShouldBe([contact]);
    }

    [Fact]
    public void Set_Expires()
    {
        // Arrange
        var expires = DateTimeOffset.UtcNow;

        // Act
        var result = _builder.WithExpires(expires).Build();

        // Assert
        result.Expires.ShouldBe(expires);
    }

    [Fact]
    public void Set_Expires_From_DateTime_Converts_Implicitly()
    {
        // Arrange
        var expires = new DateTime(2030, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        // Act
        var result = _builder.WithExpires(expires).Build();

        // Assert
        result.Expires.ShouldBe(new DateTimeOffset(expires));
    }

    [Fact]
    public void Set_Acknowledgments()
    {
        // Arrange
        const string acknowledgments = "https://example.com/thanks";

        // Act
        var result = _builder.WithAcknowledgments(acknowledgments).Build();

        // Assert
        result.Acknowledgments.ShouldBe([acknowledgments]);
    }

    [Fact]
    public void Set_Encryption()
    {
        // Arrange
        const string encryption = "https://example.com/pgp";

        // Act
        var result = _builder.WithEncryption(encryption).Build();

        // Assert
        result.Encryption.ShouldBe([encryption]);
    }

    [Fact]
    public void Set_PreferredLanguages()
    {
        // Arrange
        const string languages = "en, pt";

        // Act
        var result = _builder.WithPreferredLanguages(languages).Build();

        // Assert
        result.PreferredLanguages.ShouldBe(languages);
    }

    [Fact]
    public void Set_Canonical()
    {
        // Arrange
        const string canonical = "https://example.com/.well-known/security.txt";

        // Act
        var result = _builder.WithCanonical(canonical).Build();

        // Assert
        result.Canonical.ShouldBe([canonical]);
    }

    [Fact]
    public void Set_Policy()
    {
        // Arrange
        const string policy = "https://example.com/policy";

        // Act
        var result = _builder.WithPolicy(policy).Build();

        // Assert
        result.Policy.ShouldBe([policy]);
    }

    [Fact]
    public void Set_Hiring()
    {
        // Arrange
        const string hiring = "https://example.com/jobs";

        // Act
        var result = _builder.WithHiring(hiring).Build();

        // Assert
        result.Hiring.ShouldBe([hiring]);
    }

    [Fact]
    public void Set_Csaf()
    {
        // Arrange
        const string csaf = "https://example.com/csaf.json";

        // Act
        var result = _builder.WithCsaf(csaf).Build();

        // Assert
        result.Csaf.ShouldBe([csaf]);
    }

    [Fact]
    public void Set_Comments()
    {
        // Arrange
        string[] comments = ["one", "two"];

        // Act
        var result = _builder.WithComment(comments).Build();

        // Assert
        result.Comments.ShouldBe(comments);
    }

    [Fact]
    public void Set_LegacyPathRedirect()
    {
        // Arrange
        var builder = _builder;

        // Act
        var result = builder.WithLegacyPathRedirect().Build();

        // Assert
        result.RedirectFromLegacyPath.ShouldBeTrue();
    }

    [Fact]
    public void Repeated_Calls_Append_Values()
    {
        // Arrange
        _builder.WithContact("mailto:a@example.com");

        // Act
        var result = _builder
            .WithContact("mailto:b@example.com", "tel:+1-201-555-0123")
            .Build();

        // Assert
        result.Contact.ShouldBe(["mailto:a@example.com", "mailto:b@example.com", "tel:+1-201-555-0123"]);
    }
}
