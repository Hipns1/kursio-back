using Asisya.Plantilla.Infraestructure.Interfaces.ExternalService;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Asisya.Plantilla.Infraestructure.ExternalService.Anthropic
{
    public class AnthropicService : IAnthropicService
    {
        private readonly HttpClient _httpClient;
        private readonly AnthropicSettings _settings;

        public AnthropicService(HttpClient httpClient, IOptions<AnthropicSettings> options)
        {
            _httpClient = httpClient;
            _settings = options.Value;

            _httpClient.DefaultRequestHeaders.Add("x-api-key", _settings.ApiKey);
            _httpClient.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");
        }

        public Task<string> GradeAsync(string systemPrompt, string userMessage)
            => CallAsync(systemPrompt, userMessage, 400);

        public Task<string> RecommendAsync(string systemPrompt, string userMessage)
            => CallAsync(systemPrompt, userMessage, 1500);

        private async Task<string> CallAsync(string systemPrompt, string userMessage, int maxTokens)
        {
            var payload = new
            {
                model = _settings.Model,
                max_tokens = maxTokens,
                system = systemPrompt,
                messages = new[]
                {
                    new { role = "user", content = userMessage }
                }
            };

            var response = await _httpClient.PostAsJsonAsync(_settings.Url, payload);
            response.EnsureSuccessStatusCode();

            var body = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(body);
            return doc.RootElement
                .GetProperty("content")[0]
                .GetProperty("text")
                .GetString() ?? "{}";
        }
    }
}
