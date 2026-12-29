using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ToDoList.Infrastructure.Shared
{
    public sealed class OllamaClient
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public OllamaClient(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<string> GenerateResponse(string promptText, CancellationToken cancellationToken, JsonElement? format = null)
        {
            ChatMessage prompt = new ChatMessage() { role = "user", Content = promptText };

            OllamaRequest ollamaRequest = new OllamaRequest()
            {
                Model = _configuration["Ollama:Model"]!,
                Stream = false,
                Messages = new List<ChatMessage>() { prompt },
                Format = format
            };

            using HttpResponseMessage response =
                await _httpClient.PostAsJsonAsync("/api/chat", ollamaRequest, cancellationToken);
            response.EnsureSuccessStatusCode();

            ChatResponse? chatResponse =
                await response.Content.ReadFromJsonAsync<ChatResponse>(cancellationToken);

            if (chatResponse != null)
            {
                return chatResponse.Message.Content;
            }
            else
            {
                throw new InvalidOperationException("Ollama returned an empty response.");
            }
        }

        private sealed record OllamaRequest
        {
            public required string Model { get; init; }
            public required bool Stream { get; init; }
            public required IReadOnlyList<ChatMessage> Messages { get; init; }

            [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
            public JsonElement? Format { get; init; }
        }

        private sealed record ChatMessage
        {
            public required string role { get; init; }
            public required string Content { get; init; }
        }

        private sealed record ChatResponse
        {
            public required ChatMessage Message { get; init; }
        }
    }
}
