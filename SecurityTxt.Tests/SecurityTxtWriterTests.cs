namespace SecurityTxt.Tests;

public class SecurityTxtWriterTests
{
    [Fact]
    public void Writes_All_Fields_In_Order_With_LF_Line_Endings()
    {
        // Arrange
        var options = new SecurityTxtBuilder()
            .WithComment("Hello researchers")
            .WithContact("mailto:test@example.com", "https://example.com/contact")
            .WithExpires(new DateTimeOffset(2021, 8, 31, 23, 0, 0, TimeSpan.Zero))
            .WithEncryption("https://example.com/pgp")
            .WithAcknowledgments("https://example.com/thank-you")
            .WithPreferredLanguages("en, pt")
            .WithCanonical("https://example.com/.well-known/security.txt")
            .WithPolicy("https://example.com/security-policy")
            .WithHiring("https://example.com/jobs")
            .WithCsaf("https://example.com/.well-known/csaf/provider-metadata.json")
            .Build();

        // Act
        var content = options.ToString();

        // Assert
        content.ShouldBe(
            "# Hello researchers\n" +
            "Contact: mailto:test@example.com\n" +
            "Contact: https://example.com/contact\n" +
            "Expires: 2021-08-31T23:00:00.000Z\n" +
            "Encryption: https://example.com/pgp\n" +
            "Acknowledgments: https://example.com/thank-you\n" +
            "Preferred-Languages: en, pt\n" +
            "Canonical: https://example.com/.well-known/security.txt\n" +
            "Policy: https://example.com/security-policy\n" +
            "Hiring: https://example.com/jobs\n" +
            "CSAF: https://example.com/.well-known/csaf/provider-metadata.json\n");
    }

    [Fact]
    public void Expires_With_Offset_Is_Written_In_Utc()
    {
        // Arrange
        var options = new SecurityTxtOptions
        {
            Expires = new DateTimeOffset(2030, 6, 1, 10, 30, 0, TimeSpan.FromHours(2)),
        };

        // Act
        var content = options.ToString();

        // Assert
        content.ShouldBe("Expires: 2030-06-01T08:30:00.000Z\n");
    }

    [Fact]
    public void Omits_Empty_Fields()
    {
        // Arrange
        var options = new SecurityTxtOptions
        {
            Contact = ["mailto:a@example.com", " "],
            PreferredLanguages = "",
            Policy = [],
        };

        // Act
        var content = options.ToString();

        // Assert
        content.ShouldBe("Contact: mailto:a@example.com\n");
    }

    [Fact]
    public void Does_Not_Write_Redirect_Setting()
    {
        // Arrange
        var options = new SecurityTxtOptions { RedirectFromLegacyPath = true };

        // Act
        var content = options.ToString();

        // Assert
        content.ShouldBeEmpty();
    }
}
