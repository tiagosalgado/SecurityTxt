using System;
using SecurityTxt;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class SecurityTxtServiceCollectionExtensions
    {
        public static IServiceCollection AddSecurityTxt(this IServiceCollection services, Action<SecurityTxtBuilder> builderAction)
        {
            var builder = new SecurityTxtBuilder();
            builderAction(builder);
            services.AddSingleton(builder.Build());
            return services;
        }
    }
}