using System.Net.Http.Json;
using System.Text.Json.Serialization;
using AgentOrchestration.Application;

namespace AgentOrchestration.Infrastructure;

/// <summary>
/// Implementação real de <see cref="ILlmProvider"/> contra qualquer endpoint compatível com o formato
/// "chat completions" da OpenAI — cobre OpenAI, Azure OpenAI, e vários provedores locais/self-hosted
/// (ex.: Ollama) que replicam o mesmo contrato. É a prova de que o resto do sistema (domínio, orquestração,
/// agentes) não muda uma linha ao trocar de provedor: só esta classe é substituída.
///
/// Não é usada por padrão no <c>ConsoleDemo</c> (que roda com <see cref="MockLlmProvider"/> para não exigir
/// chave de API). Para usar de verdade: configurar <c>BaseUrl</c> e <c>ApiKey</c> via variável de ambiente
/// (<c>AGENT_LLM_BASE_URL</c> / <c>AGENT_LLM_API_KEY</c>) e registrar esta classe no lugar da mock.
/// </summary>
public sealed class OpenAiCompatibleLlmProvider(HttpClient httpClient, string model) : ILlmProvider
{
    public async Task<string> CompleteAsync(string systemPrompt, string userPrompt, CancellationToken cancellationToken = default)
    {
        var request = new ChatCompletionRequest(
            model,
            [new ChatMessage("system", systemPrompt), new ChatMessage("user", userPrompt)]);

        var response = await httpClient.PostAsJsonAsync("chat/completions", request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<ChatCompletionResponse>(cancellationToken)
                   ?? throw new InvalidOperationException("Resposta vazia do provedor de LLM.");

        return body.Choices.FirstOrDefault()?.Message.Content
               ?? throw new InvalidOperationException("Provedor de LLM não retornou nenhuma escolha.");
    }

    private sealed record ChatCompletionRequest(string Model, ChatMessage[] Messages);
    private sealed record ChatMessage(string Role, string Content);
    private sealed record ChatCompletionResponse([property: JsonPropertyName("choices")] ChatChoice[] Choices);
    private sealed record ChatChoice(ChatMessage Message);
}
