using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using SecurityTxt;

namespace Microsoft.AspNetCore.Builder
{
    public static class SecurityTxtApplicationBuilderExtensions
    {
        private const string DefaultPath = "/.well-known/security.txt";

        public static IApplicationBuilder UseSecurityTxt(
            this IApplicationBuilder applicationBuilder)
            => UseSecurityTxt(applicationBuilder, DefaultPath);
        
        public static IApplicationBuilder UseSecurityTxt(
            this IApplicationBuilder applicationBuilder,
            string path)
        {
            var builder = applicationBuilder
                .ApplicationServices
                .GetRequiredService<SecurityTxtOptions>();
            
            applicationBuilder.Map(path, appBuilder =>
            {
                appBuilder.Run(async context =>
                {
                    context.Response.ContentType = "text/plain";
                    await context.Response.WriteAsync(builder.ToString());
                });
            });

            return applicationBuilder;
        }
    }
}