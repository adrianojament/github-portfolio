using AgentOrchestration.Application;
using AgentOrchestration.Domain;
using AgentOrchestration.Infrastructure;
using Xunit;

namespace AgentOrchestration.Tests;

public class SequentialPipelineOrchestratorTests
{
    [Fact]
    public async Task RunPipelineAsync_AppendsOneMessagePerAgent_PlusTheInitialUserMessage()
    {
        var orchestrator = new SequentialPipelineOrchestrator(new SpyLlmProvider(), new InMemoryPromptTemplateRepository());
        var pipeline = new List<AgentDefinition>
        {
            new("Pesquisador", AgentRole.Researcher, "researcher-system-prompt"),
            new("Redator", AgentRole.Writer, "writer-system-prompt"),
        };

        var conversation = await orchestrator.RunPipelineAsync(pipeline, "pergunta inicial");

        Assert.Equal(3, conversation.Messages.Count); // usuário + 2 agentes
        Assert.Equal("user", conversation.Messages[0].AuthorName);
        Assert.Equal("Pesquisador", conversation.Messages[1].AuthorName);
        Assert.Equal("Redator", conversation.Messages[2].AuthorName);
    }

    [Fact]
    public async Task RunPipelineAsync_PassesAccumulatedContext_ToEachSubsequentAgent()
    {
        var spy = new SpyLlmProvider();
        var orchestrator = new SequentialPipelineOrchestrator(spy, new InMemoryPromptTemplateRepository());
        var pipeline = new List<AgentDefinition>
        {
            new("Pesquisador", AgentRole.Researcher, "researcher-system-prompt"),
            new("Redator", AgentRole.Writer, "writer-system-prompt"),
        };

        await orchestrator.RunPipelineAsync(pipeline, "pergunta inicial");

        Assert.Equal(2, spy.ReceivedUserPrompts.Count);
        Assert.Contains("pergunta inicial", spy.ReceivedUserPrompts[0]);
        // o segundo agente deve ver, no contexto, a resposta que o primeiro produziu
        Assert.Contains("Pesquisador", spy.ReceivedUserPrompts[1]);
    }

    [Fact]
    public async Task RunPipelineAsync_ThrowsWhenPipelineIsEmpty()
    {
        var orchestrator = new SequentialPipelineOrchestrator(new SpyLlmProvider(), new InMemoryPromptTemplateRepository());

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            orchestrator.RunPipelineAsync(new List<AgentDefinition>(), "pergunta inicial"));
    }

    /// <summary>Test double que registra os prompts recebidos e devolve uma resposta previsível,
    /// sem depender do comportamento específico da MockLlmProvider de produção.</summary>
    private sealed class SpyLlmProvider : ILlmProvider
    {
        public List<string> ReceivedUserPrompts { get; } = [];

        public Task<string> CompleteAsync(string systemPrompt, string userPrompt, CancellationToken cancellationToken = default)
        {
            ReceivedUserPrompts.Add(userPrompt);
            return Task.FromResult($"resposta-{ReceivedUserPrompts.Count}");
        }
    }
}
