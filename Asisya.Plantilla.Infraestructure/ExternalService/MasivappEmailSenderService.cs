using Asisya.Plantilla.Domain.Dto.Masivapp;
using Asisya.Plantilla.Infraestructure.Interfaces.ExternalService;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Asisya.Plantilla.Infraestructure.ExternalService
{
    public class MasivappEmailSenderService : IMasivappEmailSenderService
    {
        private readonly HttpClient _httpClient;
        private readonly MassivAppServiceSettings _settings;
        private readonly string _authHeaderValue;

        public MasivappEmailSenderService(HttpClient httpClient, IOptions<MassivAppServiceSettings> settings)
        {
            _httpClient = httpClient;
            _settings = settings.Value;

            if (string.IsNullOrEmpty(_settings.Username) || string.IsNullOrEmpty(_settings.Password))
            {
                throw new InvalidOperationException("Las credenciales de MassivAppService (Username/Password) no están configuradas.");
            }

            string credentials = $"{_settings.Username}:{_settings.Password}";
            _authHeaderValue = Convert.ToBase64String(Encoding.ASCII.GetBytes(credentials));
        }

        public async Task<bool> SendEmailAsync(EmailSendRequest request)
        {
            var requestMessage = new HttpRequestMessage(HttpMethod.Post, _settings.Endpoint)
            {
                Content = new StringContent(
                    JsonSerializer.Serialize(request),
                    Encoding.UTF8,
                    "application/json"
                )
            };

            requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Basic", _authHeaderValue);

            try
            {
                var response = await _httpClient.SendAsync(requestMessage);

                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new HttpRequestException($"Error al enviar correo. Status: {response.StatusCode}. Detalle: {errorContent}");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
