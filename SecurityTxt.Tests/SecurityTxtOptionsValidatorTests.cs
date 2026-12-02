namespace SecurityTxt.Tests;

public class SecurityTxtOptionsValidatorTests
{
    private static readonly SecurityTxtOptionsValidator _validator = new();

    private static SecurityTxtOptions Valid() => new()
    {
        Contact = ["mailto:security@example.com"],
        Expires = DateTimeOffset.UtcNow.AddMonths(6),
    };

    [Fact]
    public void Valid_Options_Pass()
    {
        // Arrange
        var options = Valid();

        // Act
        var result = _validator.Validate(null, options);

        // Assert
        result.Succeeded.ShouldBeTrue();
    }

    [Fact]
    public void Missing_Contact_Fails()
    {
        // Arrange
        var options = Valid();
        options.Contact = [];

        // Act
        var result = _validator.Validate(null, options);

        // Assert
        result.FailureMessage!.ShouldContain("Contact is required");
    }

    [Fact]
    public void Missing_Expires_Fails()
    {
        // Arrange
        var options = Valid();
        options.Expires = null;

        // Act
        var result = _validator.Validate(null, options);

        // Assert
        result.FailureMessage!.ShouldContain("Expires is required");
    }

    [Theory]
    [InlineData("mailto:security@example.com")]
    [InlineData("tel:+1-201-555-0123")]
    [InlineData("https://example.com/contact")]
    public void Accepts_Contact_Uris(string contact)
    {
        // Arrange
        var options = Valid();
        options.Contact = [contact];

        // Act
        var result = _validator.Validate(null, options);

        // Assert
        result.Succeeded.ShouldBeTrue();
    }

    [Fact]
    public void Rejects_Http_Uris()
    {
        // Arrange
        var options = Valid();
        options.Policy = ["http://example.com/policy"];

        // Act
        var result = _validator.Validate(null, options);

        // Assert
        result.FailureMessage!.ShouldContain("must use https://");
    }

    [Fact]
    public void Rejects_Relative_Uris()
    {
        // Arrange
        var options = Valid();
        options.Hiring = ["/jobs"];

        // Act
        var result = _validator.Validate(null, options);

        // Assert
        result.FailureMessage!.ShouldContain("must be an absolute URI");
    }

    [Fact]
    public void Rejects_Line_Breaks_To_Prevent_Field_Injection()
    {
        // Arrange
        var options = Valid();
        options.PreferredLanguages = "en\nContact: mailto:attacker@example.com";
        options.Comments = ["ok", "bad\r\nline"];

        // Act
        var result = _validator.Validate(null, options);

        // Assert
        result.Failures!.Count(f => f.Contains("line breaks")).ShouldBe(2);
    }
}
