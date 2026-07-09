using Asisya.Plantilla.Domain.Dto.Auth;
using Asisya.Plantilla.Infraestructure.Interfaces.ExternalService;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace Asisya.Plantilla.Infraestructure.ExternalService
{
    public class AuthLADPService : IAuthLADPService
    {
        private readonly HttpClient _client;
        private readonly AuthServiceSettings _settings;
        private string _accessToken = string.Empty;

        public AuthLADPService(HttpClient client, IOptions<AuthServiceSettings> settings)
        {
            _client = client;
            _settings = settings.Value;
        }

        private async Task GetTokenAsync()
        {
            if (!string.IsNullOrEmpty(_accessToken))
            {
                return;
            }

            var tokenRequest = new
            {
                clientId = _settings.ClientId,
                clientSecret = _settings.ClientSecret
            };

            var response = await _client.PostAsJsonAsync(_settings.AuthEndpoint, tokenRequest);
            response.EnsureSuccessStatusCode();

            var tokenResponse = await response.Content.ReadFromJsonAsync<AuthTokenResponse>();

            _accessToken = tokenResponse.AccessToken;
        }

        private void SetAuthorizationHeader()
        {
            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _accessToken);
        }

        public async Task<AuthResponse> ValidateUserAsync(LoginDTO user, string otp = null)
        {
            await GetTokenAsync();
            SetAuthorizationHeader();

            var validationUser = new ValidationUserDTO
            {
                Domain = _settings.Domain,
                Username = user.Username,
                Password = user.Password,
                Signature = _settings.Signature,
                Otp = otp ?? ""
            };

            var response = await _client.PostAsJsonAsync(_settings.Endpoint, validationUser);

            if (!response.IsSuccessStatusCode)
            {
                response.EnsureSuccessStatusCode();
            }

            var authResponse = await response.Content.ReadFromJsonAsync<AuthResponse>();

            return authResponse;
        }

        public async Task<AuthResponse> ResendOtpAsync(LoginDTO user)
        {
            await GetTokenAsync();
            SetAuthorizationHeader();

            var resendDto = new ValidationUserDTO
            {
                Domain = _settings.Domain,
                Username = user.Username,
                Password = user.Password,
                Signature = _settings.Signature,
                Otp = ""
            };

            var response = await _client.PostAsJsonAsync(_settings.ResendOtpEndpoint, resendDto);
            response.EnsureSuccessStatusCode();

            var authResponse = await response.Content.ReadFromJsonAsync<AuthResponse>();

            return authResponse;
        }
    }
}
