namespace AgentOrchestration.Domain;

/// <summary>
/// Histórico append-only de um pipeline de agentes. Cada agente lê o histórico acumulado e adiciona
/// sua própria mensagem — nunca remove ou reescreve o que veio antes (auditabilidade do raciocínio).
/// </summary>
public sealed class Conversation
{
    private readonly List<AgentMessage> _messages = [];

    public IReadOnlyList<AgentMessage> Messages => _messages.AsReadOnly();

    public void Append(AgentMessage message) => _messages.Add(message);

    /// <summary>Concatena o histórico em um único bloco de texto, no formato "Autor: conteúdo",
    /// usado como contexto de entrada para o próximo agente do pipeline.</summary>
    public string RenderAsContext() =>
        string.Join(Environment.NewLine, _messages.Select(m => $"{m.AuthorName}: {m.Content}"));
}
