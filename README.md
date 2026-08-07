# AI Agent Orchestration (.NET)

[![CI](https://github.com/SEU-USUARIO/ai-agent-orchestration-dotnet/actions/workflows/ci.yml/badge.svg)](https://github.com/SEU-USUARIO/ai-agent-orchestration-dotnet/actions/workflows/ci.yml)
[![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4)](https://dotnet.microsoft.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

Exemplo de referência de **orquestração de agentes de IA em .NET**, construído com Clean/Onion
Architecture e um princípio central: **o provedor de LLM é um detalhe de infraestrutura, não uma
decisão de arquitetura** (*Vendor Agnostic AI*). Trocar de OpenAI para Anthropic, Gemini, ou um modelo
local não deveria exigir tocar em domínio, orquestração ou nos agentes — só trocar uma implementação.

> Projeto pessoal de portfólio, sem dependência de nenhum sistema proprietário. Roda 100% offline por
> padrão (provider mock determinístico) — não precisa de chave de API para clonar, buildar e testar.

## Por que este projeto existe

A maioria dos exemplos de "agentes de IA" no GitHub são um script chamando uma API de LLM direto,
sem nenhuma camada entre o prompt e a lógica de negócio. Isso funciona para uma demo, mas não sobrevive
a um segundo provedor, a um teste automatizado sem gastar tokens, ou a uma mudança de modelo.

Este repositório aplica os mesmos princípios de arquitetura de sistemas corporativos — separação de
camadas, inversão de dependência, testabilidade — a um pipeline de agentes:

- **Domain**: `Conversation`, `AgentMessage`, `AgentRole` — nenhuma referência a IA, HTTP ou provedor
  nenhum. É só o modelo do que é uma conversa entre agentes.
- **Application**: os contratos (`ILlmProvider`, `IPromptTemplateRepository`, `IAgentOrchestrator`) e a
  orquestração sequencial (`SequentialPipelineOrchestrator`). Depende só de abstrações.
- **Infrastructure**: implementações concretas — `MockLlmProvider` (determinístico, para demo/testes) e
  `OpenAiCompatibleLlmProvider` (chamada HTTP real, compatível com OpenAI/Azure OpenAI/Ollama e qualquer
  outro provedor que fale o mesmo protocolo de "chat completions").
- **ConsoleDemo**: composição — registra as implementações via DI e roda um pipeline de exemplo.
- **Tests**: cobre a orquestração e o motor de prompt templates com *test doubles*, sem tocar rede.

## Arquitetura

```mermaid
flowchart LR
    subgraph Domain
        Conversation
        AgentMessage
        AgentRole
    end

    subgraph Application
        IAgentOrchestrator --> SequentialPipelineOrchestrator
        SequentialPipelineOrchestrator --> ILlmProvider
        SequentialPipelineOrchestrator --> IPromptTemplateRepository
        SequentialPipelineOrchestrator --> Conversation
    end

    subgraph Infrastructure
        MockLlmProvider -.implementa.-> ILlmProvider
        OpenAiCompatibleLlmProvider -.implementa.-> ILlmProvider
        InMemoryPromptTemplateRepository -.implementa.-> IPromptTemplateRepository
    end

    subgraph ConsoleDemo
        Program --> SequentialPipelineOrchestrator
        Program -. registra via DI .-> MockLlmProvider
    end
```

A seta importante é a tracejada: `Infrastructure` conhece `Application`, nunca o contrário. Trocar de
provedor de LLM significa adicionar uma nova classe em `Infrastructure` e mudar uma linha de DI — zero
mudança em `Domain` ou `Application`.

## Pipeline de exemplo

O `ConsoleDemo` roda um pipeline de 3 agentes em sequência, cada um recebendo todo o histórico
acumulado como contexto:

```
Pesquisador (levanta pontos-chave) → Redator (produz rascunho) → Revisor (aponta correções)
```

## Como rodar

Pré-requisito: [.NET 8 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet test    # 5 testes, sem rede, sem chave de API
dotnet run --project src/AgentOrchestration.ConsoleDemo
```

## Usando um provedor real de LLM

Por padrão o demo usa `MockLlmProvider` (respostas simuladas, determinísticas). Para plugar um provedor
real compatível com o formato OpenAI (OpenAI, Azure OpenAI, Ollama local, etc.):

1. Registrar `OpenAiCompatibleLlmProvider` no lugar de `MockLlmProvider` em `Program.cs`.
2. Configurar `HttpClient.BaseAddress` para o endpoint do provedor e o header de autenticação.
3. Nenhuma outra camada muda.

## Decisões de design (mini-ADR)

| Decisão | Alternativa considerada | Por que essa escolha |
|---|---|---|
| Orquestração sequencial simples | Grafo de agentes com replanejamento dinâmico | Cobre o caso de uso real mais comum (pipeline curto e previsível) sem a complexidade de um motor de grafo — YAGNI até haver um caso real que precise de ramificação. |
| Prompt como artefato versionado (`PromptTemplate`) | Strings soltas no código dos agentes | Prompt é lógica de negócio, não deveria estar mais difícil de revisar em PR do que uma regra de domínio. |
| Provider mock determinístico como padrão | Exigir chave de API para rodar o repositório | Portfólio público precisa rodar (e passar CI) para qualquer pessoa, sem segredo nenhum. |
| Histórico append-only (`Conversation`) | Cada agente ver só a resposta do anterior | Auditabilidade — dá para reconstruir todo o raciocínio do pipeline, não só o resultado final. |

## Stack

.NET 8 · C# 12 · xUnit · GitHub Actions

---

Feito por [Adriano Ament](https://www.linkedin.com/in/adrianojament/) — Software Architect em transição
para AI Engineering, aplicando na prática o que estuda no MBA em Engenharia de Software com IA (Full
Cycle).
