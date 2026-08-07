namespace AgentOrchestration.Application;

/// <summary>
/// Abstração sobre qualquer provedor de LLM (OpenAI, Anthropic, Gemini, modelo local, mock de teste).
/// É o ponto único de troca de fornecedor — nenhuma camada acima desta depende de um provedor específico
/// ("Vendor Agnostic AI"): trocar de provedor é implementar esta interface, sem tocar em domínio,
/// orquestração ou nos agentes que a consomem.
/// </summary>
public interface ILlmProvider
{
    Task<string> CompleteAsync(string systemPrompt, string userPrompt, CancellationToken cancellationToken = default);
}
