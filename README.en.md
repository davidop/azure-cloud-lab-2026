# AI-native by design — Azure Cloud Lab 2026

December 4, 2026 · 20:00 CET · Jorge Fernández Sánchez and David Oliva Paredes.

TaskForge AI combines a comparative SDD exercise and a distributed agentic .NET application for this session. See the [Spanish README](README.md), [incremental specification](specs/taskforge-ai/spec.md), [architecture](docs/azure-cloud-lab/architecture.md) and [Slidev deck](presentation/azure-cloud-lab/slides.md).

Offline mode is deterministic and is not model inference. Live mode needs a trusted, configured OmniRoute gateway. No cloud resources have been provisioned; MCP and A2A are implemented with SDKs in a local service and have passed loopback CI; live inference and failover remain pending.

## SDD comparison evidence (not live inference evidence)

![GSD Core TaskForge screenshot](assets/screenshots/gsd-core.png)

![Spec Kit TaskForge screenshot](assets/screenshots/spec-kit.png)
