using AgentOrchestration.Application;
using AgentOrchestration.Domain;
using AgentOrchestration.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection()
    .AddSingleton<ILlmProvider, MockLlmProvider>() // trocar por OpenAiCompatibleLlmProvider para uso real
    .AddSingleton<IPromptTemplateRepository, InMemoryPromptTemplateRepository>()
    .AddSingleton<IAgentOrchestrator, SequentialPipelineOrchestrator>()
    .BuildServiceProvider();

var pipeline = new List<AgentDefinition>
{
    new("Pesquisador", AgentRole.Researcher, "researcher-system-prompt"),
    new("Redator", AgentRole.Writer, "writer-system-prompt"),
    new("Revisor", AgentRole.Reviewer, "reviewer-system-prompt"),
};

var orchestrator = services.GetRequiredService<IAgentOrchestrator>();
var conversation = await orchestrator.RunPipelineAsync(
    pipeline,
    initialInput: "Escreva um resumo de 3 frases sobre os benefícios de observabilidade em sistemas distribuídos.");

foreach (var message in conversation.Messages)
{
    Console.WriteLine($"[{message.AuthorRole?.ToString() ?? "Usuário"}] {message.AuthorName}: {message.Content}");
}
