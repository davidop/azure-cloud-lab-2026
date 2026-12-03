# AI-native by design — Azure Cloud Lab 2026

**SDD, multi-agente y routing multi-modelo en .NET** · 4 diciembre 2026, 20:00–21:00 CET · Online

Jorge Fernández Sánchez y David Oliva Paredes.

> Intent → Spec → Agents → Models → Distributed App → Observability → Production

TaskForge AI reúne dos implementaciones SDD de un gestor de tareas y una aplicación agentic distribuida en .NET. Las evidencias de la comparación SDD no demuestran inferencia real.

## Empezar

- [Presentación online](https://davidop.github.io/azure-cloud-lab-2026/) · [Presentación Slidev](presentation/azure-cloud-lab/slides.md) · [Guion de 60 minutos](docs/azure-cloud-lab/runbook.md)
- [Especificación incremental](specs/taskforge-ai/spec.md) · [Arquitectura y estado](docs/azure-cloud-lab/architecture.md)
- [TaskForge AI API](src/TaskForge.Api/) · [Aspire AppHost](src/TaskForge.AppHost/)
- [PRD original](docs/02-documento-funcional.md) · [Spec Kit](workspaces/jorge-speckit/) · [GSD Core](workspaces/david-gsd/) · [Pruebas originales](evaluation/)

## Aspire Command Center (demo completa)

Desde la raíz, con .NET 10 SDK y Node.js 22+:

```powershell
npm run demo:install
dotnet run --project src/TaskForge.AppHost
```

Abre [Command Center](http://127.0.0.1:5090) y el enlace del dashboard de Aspire que muestra la consola. Incluye GSD (5174), Spec Kit (5175), Slidev (3030), API y Protocols, acceso externo a OmniRoute/Ollama y comparación Playwright bajo demanda. No inicia servidores de modelos ni llama a proveedores. Consulta [operación y evidencias](docs/azure-cloud-lab/command-center.md).

## Ejecutar la demo local

Requisitos: .NET 10 SDK, Node.js 22+ para Slidev y las aplicaciones originales. No se requieren credenciales para el modo offline.

```bash
dotnet run --project src/TaskForge.Api -- --urls http://127.0.0.1:5080
```

Abrir http://127.0.0.1:5080. La interfaz local ejecuta una secuencia determinista, identificada como **offline**, sin llamar a ningún modelo. No confundirla con inferencia real.

Para Aspire: `dotnet run --project src/TaskForge.AppHost`. Abrir la URL del dashboard que indique la consola. El AppHost orquesta la API y el servicio local [TaskForge.Protocols](src/TaskForge.Protocols/); ambos emiten trazas y métricas OpenTelemetry. MCP recupera criterios de aceptación de solo lectura; A2A delega una revisión determinista. Sin AppHost, la API funciona sin protocolos como contingencia.

Arquitectura híbrida aprobada con bloqueo de costes. Consulta [política de routing y preparación del gateway](docs/azure-cloud-lab/hybrid-routing.md). La inferencia está deshabilitada por defecto. Solo tras verificar el gateway aislado y su política de coste cero, configurar en la terminal (nunca en Git):
`TASKFORGE_MODE=live`, `TASKFORGE_ROUTING_PROFILE=zero-cost`, `TASKFORGE_ZERO_COST_GATEWAY_VERIFIED=true`, `OMNIROUTE_ENDPOINT=http://localhost:20128/v1`, `OMNIROUTE_API_KEY`, `OMNIROUTE_PLANNER_MODEL`, `OMNIROUTE_EXECUTOR_MODEL`, `OMNIROUTE_REVIEWER_MODEL`. Los alias obligatorios son acl-zero-planner, acl-zero-executor y acl-zero-reviewer. Los modelos facturables están fuera de la configuración aprobada. La política de fallback se configura y se verifica en OmniRoute. El modo live no cambia silenciosamente a offline ante un error. Utilizar solo datos sintéticos, endpoint de confianza, cuotas y proveedores autorizados.

```bash
cd presentation/azure-cloud-lab
npm install
npm run dev
```

## Estado y límites

PR #1 integrada y validada: compilación, API offline, MCP/A2A real por loopback, Slidev y pruebas heredadas. [Evidencias](docs/azure-cloud-lab/validation.md). Pendientes: ensayo real de AppHost, configuración real de proveedores, failover real, despliegue cloud: pendientes. GitHub Pages ya está publicado. Sin consumo cloud autorizado.

MIT; conserva la licencia y atribuciones del proyecto original.

## Evidencias de la comparación SDD (no de la inferencia)

![GSD Core TaskForge screenshot](assets/screenshots/gsd-core.png)

![Spec Kit TaskForge screenshot](assets/screenshots/spec-kit.png)
