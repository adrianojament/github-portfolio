using AgentOrchestration.Domain;

namespace AgentOrchestration.Application;

/// <summary>
/// Orquestração sequencial "bastão passado adiante": cada agente recebe todo o histórico acumulado
/// como contexto, produz sua mensagem, e o próximo agente da lista parte dali. Deliberadamente simples
/// (sem branching, sem paralelismo, sem replanejamento) — é o padrão que cobre a maioria dos casos reais
/// de pipeline curto (pesquisar → redigir → revisar) sem a complexidade de um grafo de agentes completo.
/// </summary>
public sealed class SequentialPipelineOrchestrator(ILlmProvider llmProvider, IPromptTemplateRepository promptTemplates)
    : IAgentOrchestrator
{
    public async Task<Conversation> RunPipelineAsync(
        IReadOnlyList<AgentDefinition> pipeline,
        string initialInput,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfZero(pipeline.Count);

        var conversation = new Conversation();
        conversation.Append(AgentMessage.FromUser(initialInput));

        foreach (var agent in pipeline)
        {
            var systemPrompt = promptTemplates.Get(agent.SystemPromptTemplateName).Render(
                new Dictionary<string, string> { ["agentName"] = agent.Name });

            var response = await llmProvider.CompleteAsync(
                systemPrompt,
                userPrompt: conversation.RenderAsContext(),
                cancellationToken);

            conversation.Append(AgentMessage.FromAgent(agent.Name, agent.Role, response));
        }

        return conversation;
    }
}
