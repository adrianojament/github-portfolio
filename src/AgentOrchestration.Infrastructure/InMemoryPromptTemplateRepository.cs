using AgentOrchestration.Application;

namespace AgentOrchestration.Infrastructure;

/// <summary>Catálogo de prompts-base do demo. Em um sistema real isso normalmente viraria arquivos
/// versionados (um por agente) ou uma tabela — aqui fica em memória só para manter o exemplo pequeno.</summary>
public sealed class InMemoryPromptTemplateRepository : IPromptTemplateRepository
{
    private static readonly Dictionary<string, PromptTemplate> Templates = new()
    {
        ["researcher-system-prompt"] = new PromptTemplate(
            "researcher-system-prompt",
            "Você é {{agentName}}, um agente pesquisador. Leia o pedido do usuário e liste os pontos-chave " +
            "que precisam ser investigados antes de qualquer redação, de forma objetiva."),

        ["writer-system-prompt"] = new PromptTemplate(
            "writer-system-prompt",
            "Você é {{agentName}}, um agente redator. Com base na pesquisa anterior no histórico, produza " +
            "um rascunho claro e direto, sem repetir informação já dita."),

        ["reviewer-system-prompt"] = new PromptTemplate(
            "reviewer-system-prompt",
            "Você é {{agentName}}, um agente revisor. Avalie o rascunho anterior e aponte, de forma " +
            "objetiva, o que deve ser corrigido antes da entrega final."),
    };

    public PromptTemplate Get(string name) =>
        Templates.TryGetValue(name, out var template)
            ? template
            : throw new KeyNotFoundException($"Prompt template '{name}' não encontrado.");
}
