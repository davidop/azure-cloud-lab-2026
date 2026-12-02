# Architecture and evidence

Two different planes:
1. Build time: intent → SDD (Spec Kit/GSD Core) → implementation → tests.
2. Runtime: ASP.NET Core → planner → executor → reviewer (Microsoft Agent Framework in live mode) → OmniRoute /v1/chat/completions → configured providers.

Aspire AppHost coordinates the API and independent TaskForge.Protocols service locally; OpenTelemetry exports via OTLP when configured. The local UI renders proposals, not side effects. No public live endpoint or credentials. Offline is a deliberately deterministic adapter.

## Implementation and gaps
- Source baseline imported from 35179fcddb7a26581dc0e959f679a846972f5356; original tests and historical reports are not new test results.
- MAF package 1.28.0; Aspire 13.6.4; OpenTelemetry 1.21.0. Build and dependency audit required.
- Current sequence is explicit C# orchestration of three MAF agents, not a claim that it uses the native MAF workflow graph.
- Model alias reflects the requested routing policy, not proof of the actual provider. Use the OmniRoute dashboard/logs for actual provider and fallback evidence.
- MCP (tool boundary) and A2A (agent interoperability) are distinct. The independent service uses ModelContextProtocol 2.4.0 and A2A 1.0.0-preview4 (prerelease); CI must verify real local protocol calls. The A2A reviewer is a deterministic policy agent, not an LLM. No public endpoints or write tools.
- Production extension: Entra ID, managed identity where supported, network isolation, Azure Container Apps, cost budgets, approval, data residency and telemetry redaction. No deployment authorized.

References:
- https://learn.microsoft.com/en-us/agent-framework/agents/providers/openai/
- https://learn.microsoft.com/en-us/agent-framework/overview
- https://learn.microsoft.com/en-us/dotnet/aspire/fundamentals/service-defaults
- https://github.com/cheaper-inference/OmniRoute
- https://github.com/modelcontextprotocol/csharp-sdk
- https://github.com/a2aproject/a2a-dotnet
