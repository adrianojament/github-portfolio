namespace AgentOrchestration.Domain;

/// <summary>Uma mensagem produzida por um agente (ou pelo usuário) dentro de uma conversa/pipeline.</summary>
public sealed record AgentMessage(string AuthorName, AgentRole? AuthorRole, string Content, DateTimeOffset CreatedAtUtc)
{
    public static AgentMessage FromUser(string content) =>
        new("user", AuthorRole: null, content, DateTimeOffset.UtcNow);

    public static AgentMessage FromAgent(string agentName, AgentRole role, string content) =>
        new(agentName, role, content, DateTimeOffset.UtcNow);
}
