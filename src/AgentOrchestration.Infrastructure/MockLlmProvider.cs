using AgentOrchestration.Application;

namespace AgentOrchestration.Infrastructure;

/// <summary>
/// Implementação determinística de <see cref="ILlmProvider"/> — sem chamada de rede, sem chave de API.
/// Existe para permitir que o repositório inteiro (demo + testes + CI) rode em qualquer máquina/pipeline
/// sem segredo nenhum. Trocar para um provedor real (OpenAI, Anthropic, Gemini) é implementar esta mesma
/// interface e registrar a nova implementação na composição da aplicação — nada mais muda.
/// </summary>
public sealed class MockLlmProvider : ILlmProvider
{
    public Task<string> CompleteAsync(string systemPrompt, string userPrompt, CancellationToken cancellationToken = default)
    {
        var response = $"[resposta simulada para o papel definido em \"{FirstLine(systemPrompt)}\", " +
                        $"considerando o contexto recebido]";
        return Task.FromResult(response);
    }

    private static string FirstLine(string text) =>
        text.Split('\n', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? text;
}
