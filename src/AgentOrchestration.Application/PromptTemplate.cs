using System.Text.RegularExpressions;

namespace AgentOrchestration.Application;

/// <summary>
/// Prompt tratado como artefato versionável, não como string solta no meio do código
/// (prompt engineering como código: revisável, testável, com histórico no controle de versão).
/// Placeholders no formato <c>{{nome}}</c> são substituídos em <see cref="Render"/>.
/// </summary>
public sealed partial class PromptTemplate(string name, string template)
{
    public string Name { get; } = name;

    public string Render(IReadOnlyDictionary<string, string> variables) =>
        PlaceholderPattern().Replace(template, match =>
        {
            var key = match.Groups[1].Value;
            return variables.TryGetValue(key, out var value)
                ? value
                : throw new KeyNotFoundException($"Variável '{key}' não informada para o template '{Name}'.");
        });

    [GeneratedRegex(@"\{\{(\w+)\}\}")]
    private static partial Regex PlaceholderPattern();
}
