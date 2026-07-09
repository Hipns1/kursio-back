using Asisya.Plantilla.Infraestructure.Interfaces.ExternalService;

namespace Asisya.Plantilla.Test.Unit.Fakes
{
    public sealed class FakeAnthropicService : IAnthropicService
    {
        private readonly string _response;
        private readonly Exception? _throwOnCall;

        public FakeAnthropicService(string response) => _response = response;

        public FakeAnthropicService(Exception throwOnCall)
        {
            _response = string.Empty;
            _throwOnCall = throwOnCall;
        }

        public string? LastSystemPrompt { get; private set; }
        public string? LastUserMessage { get; private set; }
        public int CallCount { get; private set; }

        public Task<string> GradeAsync(string systemPrompt, string userMessage) => Respond(systemPrompt, userMessage);

        public Task<string> RecommendAsync(string systemPrompt, string userMessage) => Respond(systemPrompt, userMessage);

        private Task<string> Respond(string systemPrompt, string userMessage)
        {
            CallCount++;
            LastSystemPrompt = systemPrompt;
            LastUserMessage = userMessage;

            if (_throwOnCall is not null)
                return Task.FromException<string>(_throwOnCall);

            return Task.FromResult(_response);
        }
    }
}
