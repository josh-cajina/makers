namespace Makers.Banking.WebApi.Options
{
    public class JwtOptions
    {
        public string SecretKey { get; set; } = default!;
        public string? Issuer { get; set; }
        public string? Audience { get; set; }
        public int ExpirationMinutes { get; set; } = 60;
    }
}
