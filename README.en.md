# AI-native by design — Azure Cloud Lab 2026

December 4, 2026 · 20:00 CET · Jorge Fernández Sánchez and David Oliva Paredes.

This repository extends the original [Tajamar Game of Prompts](https://github.com/davidop/tajamar-game-of-prompts) TaskForge comparison to an agentic .NET application. See the [Spanish README](README.md), [incremental specification](specs/taskforge-ai/spec.md), [architecture](docs/azure-cloud-lab/architecture.md) and [Slidev deck](presentation/azure-cloud-lab/slides.md).

Offline mode is deterministic and is not model inference. Live mode needs a trusted, configured OmniRoute gateway. No cloud resources have been provisioned; MCP and A2A are implemented with SDKs in a local service and await CI evidence; live failover remains pending. Initial implementation requires validation.

## Historical Tajamar evidence (not from the new demo)

![GSD Core TaskForge screenshot](assets/screenshots/gsd-core.png)

![Spec Kit TaskForge screenshot](assets/screenshots/spec-kit.png)
