using System.IdentityModel.Tokens.Jwt;
using Asisya.Plantilla.Application.Features.Learning.Admin.Login.Commands;
using Asisya.Plantilla.Test.Unit.Fakes;

namespace Asisya.Plantilla.Test.Unit.Application
{
    public class AdminLoginCommandHandlerTests
    {
        private static AdminLoginCommandHandler Handler() => new(TestConfiguration.Build());

        // JwtSecurityTokenHandler maps the ClaimTypes.* URIs down to their JWT short names on the way out,
        // so the token on the wire carries "role" / "unique_name", not the schemas.microsoft.com URIs.
        [Fact]
        public async Task Issues_a_token_carrying_the_Admin_role_for_valid_credentials()
        {
            var result = await Handler().Handle(
                new AdminLoginCommand { Username = TestConfiguration.AdminUsername, Password = TestConfiguration.AdminPassword },
                CancellationToken.None);

            Assert.NotNull(result);

            var token = new JwtSecurityTokenHandler().ReadJwtToken(result!.AccessToken);
            Assert.Equal("Admin", token.Claims.Single(c => c.Type == "role").Value);
            Assert.Equal(TestConfiguration.AdminUsername, token.Claims.Single(c => c.Type == "unique_name").Value);
        }

        [Fact]
        public async Task Admin_tokens_expire_in_eight_hours()
        {
            var result = await Handler().Handle(
                new AdminLoginCommand { Username = TestConfiguration.AdminUsername, Password = TestConfiguration.AdminPassword },
                CancellationToken.None);

            var token = new JwtSecurityTokenHandler().ReadJwtToken(result!.AccessToken);
            var lifetime = token.ValidTo - DateTime.UtcNow;

            Assert.InRange(lifetime.TotalHours, 7.9, 8.1);
        }

        [Fact]
        public async Task Rejects_a_wrong_password()
        {
            var result = await Handler().Handle(
                new AdminLoginCommand { Username = TestConfiguration.AdminUsername, Password = "wrong" },
                CancellationToken.None);

            Assert.Null(result);
        }

        [Fact]
        public async Task Rejects_an_unknown_username()
        {
            var result = await Handler().Handle(
                new AdminLoginCommand { Username = "someone-else", Password = TestConfiguration.AdminPassword },
                CancellationToken.None);

            Assert.Null(result);
        }

        // Both comparisons are ordinal and case-sensitive today. Pinned so that swapping in a
        // case-insensitive compare during a refactor shows up as a failing test rather than silently.
        [Fact]
        public async Task Username_and_password_comparisons_are_case_sensitive()
        {
            var wrongCaseUser = await Handler().Handle(
                new AdminLoginCommand { Username = "ADMIN", Password = TestConfiguration.AdminPassword },
                CancellationToken.None);

            var wrongCasePassword = await Handler().Handle(
                new AdminLoginCommand { Username = TestConfiguration.AdminUsername, Password = TestConfiguration.AdminPassword.ToUpperInvariant() },
                CancellationToken.None);

            Assert.Null(wrongCaseUser);
            Assert.Null(wrongCasePassword);
        }
    }
}
