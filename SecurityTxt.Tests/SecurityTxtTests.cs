using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Shouldly;
using Xunit;

namespace SecurityTxt.Tests
{
    public class SecurityTxtTests
    {
        [Fact]
        public async Task Returns_SecurityTxt_Content()
        {
            // Arrange
            const string url = "/.well-known/security.txt";
            const string expectedResponse = @"Contact: mailto:test@example.com
Expires: 2021-08-31T23:00:00.000Z
Encryption: https://example.com/pgp
Acknowledgments: https://example.com/thank-you
Preferred-Languages: en, pt
Canonical: https://example.com/security.txt
Policy: https://example.com/security-policy
Hiring: https://example.com/jobs";
            var model = new SecurityTxtOptions
            {
                Contact = new[] {"mailto:test@example.com"},
                Expires = new DateTime(2021,8,31,23,0,0,0, DateTimeKind.Utc),
                Acknowledgments = new[] {"https://example.com/thank-you"},
                Encryption = new[] {"https://example.com/pgp"},
                PreferredLanguages = "en, pt",
                Canonical = new[] {"https://example.com/security.txt"},
                Policy = new[] {"https://example.com/security-policy"},
                Hiring = new[] {"https://example.com/jobs"}
            };
            
            using var host = await new HostBuilder()
                .ConfigureWebHost(webBuilder =>
                {
                    webBuilder
                        .UseTestServer()
                        .Configure(app => { app.UseSecurityTxt(); });
                })
                .ConfigureServices(services =>
                {
                    services.AddSecurityTxt(builder =>
                    {
                        builder
                            .WithContact(model.Contact)
                            .WithExpires(model.Expires)
                            .WithAcknowledgments(model.Acknowledgments)
                            .WithEncryption(model.Encryption)
                            .WithPreferredLanguages(model.PreferredLanguages)
                            .WithCanonical(model.Canonical)
                            .WithPolicy(model.Policy)
                            .WithHiring(model.Hiring);
                    });
                })
                .StartAsync();
            // Act
            var response = await host
                .GetTestClient()
                .GetAsync(url);

            // Assert
            (await response.Content.ReadAsStringAsync()).ShouldBe(expectedResponse);
        }
    }
}