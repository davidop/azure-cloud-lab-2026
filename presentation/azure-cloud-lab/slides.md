---
theme: default
title: "AI-native by design: SDD, multi-agente y routing multi-modelo en .NET"
colorSchema: dark
layout: cover
---

# AI-native by design

## SDD, multi-agente y routing multi-modelo en .NET

Jorge Fernández Sánchez · David Oliva Paredes

Azure Cloud Lab 2026 · 4 diciembre · 20:00 CET

<!-- 00–05. Abrir con la diferencia entre generar código y construir un sistema. -->

---
layout: center
---

<img src="/sessionize/banner.jpeg" alt="Cartel oficial de Azure Cloud Lab 2026: AI-native by design, Jorge Fernández Sánchez y David Oliva, 4 diciembre a las 20:00 CET" style="width: 100%; max-height: 430px; object-fit: contain;" />

---

# Ponentes

<div class="grid grid-cols-2 gap-10 mt-8">

<div>

## Jorge Fernández Sánchez

Technical Lead

Microsoft MVP

.NET, Azure, Power Platform y comunidad técnica.

[LinkedIn](https://www.linkedin.com/in/jorgefdezsanchez/) · [Sessionize](https://sessionize.com/jorgefdezsa/)

</div>

<div>

## David Oliva Paredes

Cloud Solution Architect & Technical Lead

Microsoft MVP · Developer Technologies

Azure, cloud-native, DevOps y arquitectura de IA.

[LinkedIn](https://www.linkedin.com/in/davidolivaparedes/) · [Sessionize](https://sessionize.com/david-oliva/)

</div>

</div>

<!-- Speaker content sourced from public speaker profiles and LinkedIn company listings. Speaker references included; official event banner and feedback assets included. -->

---

# Generar código no es diseñar un sistema

- Intención explícita y criterios verificables
- Agentes especializados con límites
- Modelos intercambiables
- Aplicación distribuida observable

**Intent → Spec → Agents → Models → Distributed App → Observability → Production**

---

# Un PRD, dos caminos SDD

| Spec Kit | GSD Core |
|---|---|
| Constitución, especificación, plan, tareas | Contexto, roadmap, fases, planes |
| Jorge | David |
| Mismo contrato TaskForge | Mismo contrato TaskForge |

Evidencias de la comparación SDD: código y pruebas Playwright compartidos. No acreditan inferencia real.

---

# Del MVP estático al sistema agentic

El PRD original prohibía backend e IA.

La nueva especificación introduce:
- Tres roles y resultados propuestos
- Gateway configurable, modo offline explícito
- Trazas, métricas y orquestación
- Herramientas autorizadas y aprobación antes de efectos

---

# Dos planos, una arquitectura

```mermaid
flowchart LR
  I[Intent] --> S[SDD] --> C[Code and tests]
  C --> A[ASP.NET Core]
  A --> P[Planner] --> E[Executor] --> R[Reviewer]
  P --> G[OmniRoute]
  E --> G
  R --> G
  G --> M[Authorized models]
  A --> T[MCP: criteria]
  R --> Q[A2A: policy review]
  A --> O[OpenTelemetry]
  T --> O
  Q --> O
```

Build time no es runtime. Aspire orquesta servicios; el código orquesta roles.

---

# Microsoft Agent Framework

- Planner: descompone requisitos
- Executor: propone tareas; no escribe sistemas externos
- Reviewer: señala lagunas y riesgos
- Live: agentes MAF mediante cliente OpenAI-compatible
- Offline: secuencia determinista; sin inferencia

---

# Routing multi-modelo con OmniRoute

Una interfaz estable; políticas y proveedores desacoplados.

| Decisión | Evidencia |
|---|---|
| Alias por rol | Configuración |
| Selección efectiva | Logs del gateway |
| Fallback | Error controlado y ruta alternativa |
| Coste | Uso medido, cuotas autorizadas |

No confundir modelo solicitado con proveedor efectivo.

---

# Arquitectura híbrida, costes bajo control

- OmniRoute local: alias aislados por rol
- Foundry, OpenAI, Anthropic y modelos locales: arquitectura extensible
- **Offline por defecto.** Live solo con política de coste cero verificada
- Sin fallback facturable ni creación de recursos sin autorización

Si no hay ruta gratuita verificable, se muestra el error y se pasa explícitamente a offline.

---

# MCP y A2A: fronteras distintas

**MCP**: herramientas y contexto accesibles mediante contrato.

**A2A**: interoperabilidad entre agentes.

Son complementarios, no equivalentes al routing de modelos. TaskForge.Protocols: herramienta de criterios de aceptación (MCP) y revisor de política determinista (A2A). Llamadas reales verificadas en CI por loopback; ensayo Aspire pendiente.

---

# Aspire + OpenTelemetry

- AppHost: API y servicio de protocolos, dependencias y ejecución local
- Dashboard: recursos, logs y trazas
- Una traza, tres roles y spans HTTP/MCP/A2A
- Latencia y errores; no registrar prompts ni secretos

Abrir dashboard y correlacionar el identificador de ejecución.

---

# Demo · TaskForge AI

Requisito sintético: organizar la entrega de un proyecto .NET con pruebas.

1. Ejecutar la propuesta offline y observar las tres etapas.
2. Si el gateway está validado, ejecutar en live.
3. Inspeccionar traza y alias; verificar ruta real en gateway.
4. Si falla, mostrar error y cambiar explícitamente a offline.

---

# De demo a producción

- Identidad, autorización y aprobación humana
- Cuotas, timeout, políticas de routing y privacidad
- Tests de contrato, evaluación y observabilidad
- IaC y despliegue solo después de validar

---

# Conclusiones y preguntas

**SDD reduce ambigüedad. Los agentes amplían capacidades. La arquitectura pone límites.**

[Repositorio y materiales](https://github.com/davidop/azure-cloud-lab-2026)

---
layout: center
---

# ¡Gracias! ¿Qué te ha parecido la sesión?

<img src="/sessionize/feedback-code.png" alt="Código QR oficial de feedback de Sessionize para esta charla" style="height: 310px; width: auto; object-fit: contain; background: white;" />

[Valorar la sesión en Sessionize](https://sfeedback.com/FD5G4H) · [Repositorio](https://github.com/davidop/azure-cloud-lab-2026)

