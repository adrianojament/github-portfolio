using AgentOrchestration.Domain;

namespace AgentOrchestration.Application;

/// <summary>Configuração declarativa de um agente do pipeline: nome, papel e qual prompt-base ele usa.</summary>
public sealed record AgentDefinition(string Name, AgentRole Role, string SystemPromptTemplateName);
