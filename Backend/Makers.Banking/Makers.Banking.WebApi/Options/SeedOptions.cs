namespace Makers.Banking.WebApi.Options
{
    public class SeedOptions
    {
        public bool Enable { get; set; }
        public string AdminUsername { get; set; } = "admin";
        public string AdminPassword { get; set; } = "Admin123!";
        public string UserUsername { get; set; } = "user";
        public string UserPassword { get; set; } = "User123!";
    }
}
