using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using SecurityTxt;

// Lives in this namespace so the extension methods are available without an extra using.
namespace Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Registers the security.txt services.
/// </summary>
public static class SecurityTxtServiceCollectionExtensions
{
    /// <summary>
    /// Configures the security.txt content in code.
    /// Can be combined with <see cref="AddSecurityTxt(IServiceCollection, IConfiguration)"/>; values are merged.
    /// </summary>
    /// <exception cref="OptionsValidationException">Thrown at startup when the content is not valid per RFC 9116.</exception>
    public static IServiceCollection AddSecurityTxt(this IServiceCollection services, Action<SecurityTxtBuilder> configure)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);

        AddCore(services).Configure(options => configure(new SecurityTxtBuilder(options)));
        return services;
    }

    /// <summary>
    /// Binds the security.txt content from configuration, e.g. <c>builder.Configuration.GetSection("SecurityTxt")</c>.
    /// Property names match <see cref="SecurityTxtOptions"/>.
    /// </summary>
    /// <exception cref="OptionsValidationException">Thrown at startup when the content is not valid per RFC 9116.</exception>
    public static IServiceCollection AddSecurityTxt(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        AddCore(services).Bind(configuration);
        return services;
    }

    private static OptionsBuilder<SecurityTxtOptions> AddCore(IServiceCollection services)
    {
        services.TryAddEnumerable(
            ServiceDescriptor.Singleton<IValidateOptions<SecurityTxtOptions>, SecurityTxtOptionsValidator>());
        services.TryAddSingleton(SecurityTxtResponder.Create);

        return services.AddOptions<SecurityTxtOptions>().ValidateOnStart();
    }
}
