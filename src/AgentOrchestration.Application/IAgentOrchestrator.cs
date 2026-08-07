using AgentOrchestration.Domain;

namespace AgentOrchestration.Application;

/// <summary>Executa um pipeline de agentes sobre uma entrada inicial e devolve a conversa completa.</summary>
public interface IAgentOrchestrator
{
    Task<Conversation> RunPipelineAsync(
        IReadOnlyList<AgentDefinition> pipeline,
        string initialInput,
        CancellationToken cancellationToken = default);
}
