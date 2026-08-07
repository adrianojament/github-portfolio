namespace AgentOrchestration.Application;

/// <summary>Fonte dos prompts-base por nome — abstrai de onde eles vêm (memória, arquivo, banco, CMS).</summary>
public interface IPromptTemplateRepository
{
    PromptTemplate Get(string name);
}
