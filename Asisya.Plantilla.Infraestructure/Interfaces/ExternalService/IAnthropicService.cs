namespace Asisya.Plantilla.Infraestructure.Interfaces.ExternalService
{
    public interface IAnthropicService
    {
        Task<string> GradeAsync(string systemPrompt, string userMessage);
        Task<string> RecommendAsync(string systemPrompt, string userMessage);
    }
}
