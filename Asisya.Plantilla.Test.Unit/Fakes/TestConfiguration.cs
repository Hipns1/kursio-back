using Microsoft.Extensions.Configuration;

namespace Asisya.Plantilla.Test.Unit.Fakes
{
    public static class TestConfiguration
    {
        // HmacSha256 signing requires a key of at least 128 bits, so this must stay >= 16 ASCII chars.
        public const string JwtSecret = "test-secret-key-with-enough-entropy-for-hmac-sha256";
        public const string AdminUsername = "admin";
        public const string AdminPassword = "correct-horse-battery-staple";

        public static IConfiguration Build() => new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["JwtSettings:Secret"] = JwtSecret,
                ["AdminSettings:Username"] = AdminUsername,
                ["AdminSettings:Password"] = AdminPassword
            })
            .Build();
    }
}
