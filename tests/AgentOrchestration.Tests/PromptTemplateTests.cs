using AgentOrchestration.Application;
using Xunit;

namespace AgentOrchestration.Tests;

public class PromptTemplateTests
{
    [Fact]
    public void Render_SubstitutesKnownPlaceholders()
    {
        var template = new PromptTemplate("greeting", "Olá, {{name}}! Seu papel é {{role}}.");

        var result = template.Render(new Dictionary<string, string> { ["name"] = "Ana", ["role"] = "revisor" });

        Assert.Equal("Olá, Ana! Seu papel é revisor.", result);
    }

    [Fact]
    public void Render_ThrowsWhenVariableIsMissing()
    {
        var template = new PromptTemplate("greeting", "Olá, {{name}}!");

        Assert.Throws<KeyNotFoundException>(() => template.Render(new Dictionary<string, string>()));
    }
}
