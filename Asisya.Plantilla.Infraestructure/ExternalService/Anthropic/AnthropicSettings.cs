namespace Asisya.Plantilla.Infraestructure.ExternalService.Anthropic
{
    public class AnthropicSettings
    {
        public string ApiKey { get; set; } = string.Empty;
        public string Url { get; set; } = "https://api.anthropic.com/v1/messages";
        public string Model { get; set; } = "claude-haiku-4-5-20251001";
    }
}
