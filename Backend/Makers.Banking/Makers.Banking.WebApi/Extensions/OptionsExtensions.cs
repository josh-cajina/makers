using Makers.Banking.WebApi.Options;

namespace Makers.Banking.WebApi.Extensions
{
    public static class OptionsExtensions
    {
        public static IServiceCollection AddAppOptions(this IServiceCollection services, IConfiguration config)
        {
            services.AddOptions<JwtOptions>()
                .Bind(config.GetSection("Jwt"))
                .Validate(options => !string.IsNullOrWhiteSpace(options.SecretKey), "Jwt:SecretKey is required")
                .ValidateOnStart();

            services.AddOptions<CorsOptions>()
                .Bind(config.GetSection("Cors"))
                .Validate(o => o.AllowedOrigins.Length > 0, "Cors:AllowedOrigins must have at least one origin")
                .ValidateOnStart();

            services.AddOptions<SeedOptions>()
                .Bind(config.GetSection("Seed"))
                .ValidateOnStart();

            return services;
        }
    }
}
