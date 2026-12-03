---
theme: default
title: "AI-native by design: SDD, multi-agente y routing multi-modelo en .NET"
colorSchema: dark
canvasWidth: 980
aspectRatio: "16/9"
transition: fade
fonts:
  sans: "Arial"
  provider: none
layout: default
---

<div class="acl-cover"><img src="/sessionize/banner.jpeg" alt="Cartel oficial de Azure Cloud Lab 2026" class="acl-cover-banner" /><div class="acl-v2-cover-panel"><h1>AI-native by design</h1><p class="acl-v2-subtitle">SDD, multi-agente y routing multi-modelo en .NET</p><div class="acl-v2-cover-speakers"><div><div class="acl-v2-portrait"><img src="/sessionize/jorge.webp" alt="Jorge Fernández Sánchez" class="acl-v2-photo" /><img src="/sessionize/mvp.webp" alt="Microsoft MVP" class="acl-v2-mvp" /></div><strong>Jorge Fernández Sánchez</strong></div><div><div class="acl-v2-portrait"><img src="/sessionize/david.webp" alt="David Oliva Paredes" class="acl-v2-photo" /><img src="/sessionize/mvp.webp" alt="Microsoft MVP" class="acl-v2-mvp" /></div><strong>David Oliva Paredes</strong></div></div><p>4 de diciembre de 2026 · 20:00–21:00 CET · Online</p></div></div>

<!--
00:00–00:45 | Ambos. Abrir con el título exacto aceptado y el objetivo: pasar de generar código a diseñar sistemas AI-native.
-->

---
layout: default
title: "¿Quiénes somos?"
---

<div class="acl-page"><header class="acl-header"><div class="acl-kicker">PONENTES</div><h1>¿Quiénes somos?</h1></header><div class="acl-body "><div class="acl-grid" style="--cols:2"><article class="acl-card acl-v2-speaker"><div class="acl-v2-bio"><div class="acl-v2-portrait"><img src="/sessionize/jorge.webp" alt="Jorge Fernández Sánchez" class="acl-v2-photo" /><img src="/sessionize/mvp.webp" alt="Microsoft MVP" class="acl-v2-mvp" /></div><div><h2>Jorge Fernández Sánchez</h2><p>Technical Lead</p><img src="/sessionize/devoteam.webp" alt="Devoteam" class="acl-v2-company" /></div></div><a class="acl-v2-social" href="https://www.linkedin.com/in/jorgefdezsanchez/" target="_blank" rel="noopener noreferrer" aria-label="LinkedIn de Jorge Fernández Sánchez"><img src="/sessionize/linkedin.webp" alt="" class="acl-v2-linkedin" /><img src="/sessionize/jorge-linkedin-qr.svg" alt="QR de LinkedIn de Jorge Fernández Sánchez" class="acl-v2-qr" /><span>LinkedIn ↗</span></a></article><article class="acl-card acl-v2-speaker"><div class="acl-v2-bio"><div class="acl-v2-portrait"><img src="/sessionize/david.webp" alt="David Oliva Paredes" class="acl-v2-photo" /><img src="/sessionize/mvp.webp" alt="Microsoft MVP" class="acl-v2-mvp" /></div><div><h2>David Oliva Paredes</h2><p>Cloud Solution Architect &amp; Technical Lead</p><img src="/sessionize/knowmad.webp" alt="knowmad mood" class="acl-v2-company" /></div></div><a class="acl-v2-social" href="https://www.linkedin.com/in/davidolivaparedes/" target="_blank" rel="noopener noreferrer" aria-label="LinkedIn de David Oliva Paredes"><img src="/sessionize/linkedin.webp" alt="" class="acl-v2-linkedin" /><img src="/sessionize/david-linkedin-qr.svg" alt="QR de LinkedIn de David Oliva Paredes" class="acl-v2-qr" /><span>LinkedIn ↗</span></a></article></div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>02</span></footer></div>

<!--
00:45–02:00 | Cada ponente se presenta. Cargos tomados de la presentación de origen; enlaces a sus perfiles públicos. Retratos, logos de empresa, insignias MVP y QR de LinkedIn de la revisión v2.
-->

---
layout: default
title: "De la intención a producción"
---

<div class="acl-page"><header class="acl-header"><div class="acl-kicker">AGENDA</div><h1>De la intención a producción</h1></header><div class="acl-body "><div class="acl-grid" style="--cols:5"><article class="acl-card"><span class="acl-number">01</span><h2>Intent</h2><p>El problema y el resultado esperado.</p></article><article class="acl-card"><span class="acl-number">02</span><h2>Spec</h2><p>Contrato versionado y verificable.</p></article><article class="acl-card"><span class="acl-number">03</span><h2>Agents</h2><p>Roles y herramientas delimitadas.</p></article><article class="acl-card"><span class="acl-number">04</span><h2>Models</h2><p>Routing y coste controlado.</p></article><article class="acl-card"><span class="acl-number">05</span><h2>Run</h2><p>Aspire, trazas y evidencias.</p></article></div><div class="acl-callout">Intent → Spec → Agents → Models → Distributed App → Observability → Production</div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>03</span></footer></div>

<!--
02:00–03:00 | Agenda de la sesión. Explicar que desarrollo y runtime son planos distintos.
-->

---
layout: default
title: "De vibe coding a SDD"
---

<div class="acl-page"><div class="acl-body acl-section-body"><div class="acl-section"><span>01</span><h1>De vibe coding a SDD</h1><p>La especificación como fuente de verdad.</p></div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>04</span></footer></div>

<!--
03:00–05:00 | Abrir el problema con un ejemplo de prompts contradictorios.
-->

---
layout: default
title: "Vibe coding vs. Spec-Driven Development"
---

<div class="acl-page"><header class="acl-header"><div class="acl-kicker">SDD</div><h1>Vibe coding vs. Spec-Driven Development</h1></header><div class="acl-body "><div class="acl-grid" style="--cols:2"><article class="acl-card"><h2>Vibe coding</h2><ul><li>La intención vive en conversaciones efímeras.</li><li>Cada iteración puede reinterpretar el objetivo.</li><li>Difícil revisar, repetir y auditar.</li></ul></article><article class="acl-card"><h2>Spec-Driven Development</h2><ul><li>La intención se materializa en artefactos versionados.</li><li>El agente ejecuta un plan explícito.</li><li>Criterios comprobables, revisiones y trazabilidad.</li></ul></article></div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>05</span></footer></div>

<!--
05:00–06:30 | Contrastar velocidad de generación con calidad del sistema. Evitar afirmar que SDD elimina todos los errores.
-->

---
layout: default
title: "GitHub Spec Kit: intención explícita"
---

<div class="acl-page"><header class="acl-header"><div class="acl-kicker">SDD</div><h1>GitHub Spec Kit: intención explícita</h1></header><div class="acl-body "><div class="acl-grid" style="--cols:3"><article class="acl-card"><span class="acl-number">01</span><h2>Specify</h2><p>Historias de usuario, alcance y criterios de aceptación.</p></article><article class="acl-card"><span class="acl-number">02</span><h2>Plan + Tasks</h2><p>Decisiones de arquitectura, dependencias y trabajo ejecutable.</p></article><article class="acl-card"><span class="acl-number">03</span><h2>Implement</h2><p>Ejecutar tareas, revisar código y comprobar la spec.</p></article></div><div class="acl-callout">Agnóstico del agente: GitHub Copilot, Claude Code y otros runtimes compatibles.</div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>06</span></footer></div>

<!--
06:30–08:00 | Presentar Specify CLI y los artefactos .specify/ y specs/. La herramienta estructura el trabajo, no sustituye al equipo.
-->

---
layout: default
title: "Spec Kit: el ciclo de ejecución"
---

<div class="acl-page"><header class="acl-header"><div class="acl-kicker">SDD</div><h1>Spec Kit: el ciclo de ejecución</h1></header><div class="acl-body "><div class="acl-grid" style="--cols:5"><article class="acl-card"><span class="acl-number">01</span><h2>Specify</h2><p>Qué y por qué.</p></article><article class="acl-card"><span class="acl-number">02</span><h2>Clarify</h2><p>Resolver ambigüedades.</p></article><article class="acl-card"><span class="acl-number">03</span><h2>Plan</h2><p>Cómo y con qué.</p></article><article class="acl-card"><span class="acl-number">04</span><h2>Tasks</h2><p>Orden y dependencias.</p></article><article class="acl-card"><span class="acl-number">05</span><h2>Implement</h2><p>Construir y validar.</p></article></div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>07</span></footer></div>

<!--
08:00–09:00 | Constitution antes de empezar. Checklist/analyze revisan consistencia; converge o revisión equivalente compara la implementación con la spec según versión.
-->

---
layout: default
title: "GSD: ingeniería de contexto"
---

<div class="acl-page"><header class="acl-header"><div class="acl-kicker">SDD</div><h1>GSD: ingeniería de contexto</h1></header><div class="acl-body "><div class="acl-grid" style="--cols:3"><article class="acl-card"><span class="acl-number">01</span><h2>Context rot</h2><p>La calidad puede degradarse cuando crece el contexto de la sesión.</p></article><article class="acl-card"><span class="acl-number">02</span><h2>Subagentes</h2><p>Investigación, planificación y ejecución con contexto acotado.</p></article><article class="acl-card"><span class="acl-number">03</span><h2>Memoria</h2><p>STATE.md, CONTEXT.md y planes conservan decisiones entre sesiones.</p></article></div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>08</span></footer></div>

<!--
09:00–10:00 | GSD Core organiza el trabajo en fases y subagentes. No prometer resultados automáticos sin validar.
-->

---
layout: default
title: "GSD: el ciclo de entrega"
---

<div class="acl-page"><header class="acl-header"><div class="acl-kicker">SDD</div><h1>GSD: el ciclo de entrega</h1></header><div class="acl-body "><div class="acl-grid" style="--cols:5"><article class="acl-card"><span class="acl-number">01</span><h2>Discuss</h2><p>Capturar decisiones.</p></article><article class="acl-card"><span class="acl-number">02</span><h2>Plan</h2><p>Investigar y dividir.</p></article><article class="acl-card"><span class="acl-number">03</span><h2>Execute</h2><p>Oleadas con contexto limpio.</p></article><article class="acl-card"><span class="acl-number">04</span><h2>Verify</h2><p>Comprobar el resultado.</p></article><article class="acl-card"><span class="acl-number">05</span><h2>Ship</h2><p>Revisar, PR y avanzar.</p></article></div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>09</span></footer></div>

<!--
10:00–11:00 | Mostrar el flujo del workspace. Revisión humana y pruebas antes de aprobar.
-->

---
layout: default
title: "GSD vs. Spec Kit: dos enfoques"
---

<div class="acl-page"><header class="acl-header"><div class="acl-kicker">SDD</div><h1>GSD vs. Spec Kit: dos enfoques</h1></header><div class="acl-body "><table class="acl-table"><thead><tr><th scope="col">Dimensión</th><th scope="col">GSD Core</th><th scope="col">GitHub Spec Kit</th></tr></thead><tbody><tr><th scope="row">Enfoque</th><td>Context engineering</td><td>Spec como contrato</td></tr><tr><th scope="row">Flujo</th><td>Discuss → Plan → Execute → Verify → Ship</td><td>Specify → Plan → Tasks → Implement</td></tr><tr><th scope="row">Memoria</th><td>STATE.md y CONTEXT.md</td><td>constitution.md y specs/</td></tr><tr><th scope="row">Ejecución</th><td>Oleadas y subagentes</td><td>Tareas con dependencias</td></tr><tr><th scope="row">Elección</th><td>Autonomía y contexto acotado</td><td>Trazabilidad y control de cada fase</td></tr></tbody></table></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>10</span></footer></div>

<!--
11:00–12:30 | Comparar herramientas sin ranking universal. Seleccionar según equipo, ciclo de vida y riesgos.
-->

---
layout: default
title: "TaskForge: mismo contrato, dos implementaciones"
---

<div class="acl-page"><header class="acl-header"><div class="acl-kicker">SDD</div><h1>TaskForge: mismo contrato, dos implementaciones</h1></header><div class="acl-body "><div class="acl-grid" style="--cols:2"><article class="acl-card"><h2>Spec Kit · Jorge</h2><ul><li>PRD común y criterios de aceptación.</li><li>Constitución, spec, plan y tareas.</li><li>Implementación y pruebas de contrato.</li></ul></article><article class="acl-card"><h2>GSD Core · David</h2><ul><li>Mismo PRD y alcance funcional.</li><li>Fases, estado, oleadas y verificación.</li><li>Mismo contrato de aceptación Playwright.</li></ul></article></div><div class="acl-callout">Comparación reproducible: requisitos RF-01–RF-07 y suite de aceptación compartida.</div><div class="acl-evidence">CI: 9 pruebas superadas por implementación · 0 fallos · 1 opcional omitida por versión · <a href="https://github.com/davidop/azure-cloud-lab-2026/actions/runs/47198596218" target="_blank" rel="noopener noreferrer">Evidencia real</a></div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>11</span></footer></div>

<!--
12:30–15:00 | Abrir el repositorio y las dos implementaciones. Comparar el contrato antes que la apariencia. Evidencias SDD no demuestran inferencia real.
-->

---
layout: default
title: "De SDD a una aplicación AI-native"
---

<div class="acl-page"><div class="acl-body acl-section-body"><div class="acl-section"><span>02</span><h1>De SDD a una aplicación AI-native</h1><p>TaskForge AI: desarrollo asistido ≠ agentes en producción.</p></div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>12</span></footer></div>

<!--
15:00–15:45 | Cambiar de plano: los agentes que construyen software no son los agentes de la aplicación.
-->

---
layout: default
title: "Dos planos, una misma intención"
---

<div class="acl-page"><header class="acl-header"><div class="acl-kicker">ARQUITECTURA</div><h1>Dos planos, una misma intención</h1></header><div class="acl-body "><div class="acl-grid" style="--cols:2"><article class="acl-card"><h2>Build time · construcción</h2><ul><li>Spec Kit / GSD: artefactos del ciclo de desarrollo.</li><li>GitHub Copilot y otros agentes implementan cambios.</li><li>PR, pruebas y revisión humana.</li></ul></article><article class="acl-card"><h2>Runtime · aplicación</h2><ul><li>ASP.NET Core recibe requisitos sintéticos.</li><li>MAF orquesta roles mediante código C#.</li><li>OmniRoute, MCP, A2A y OpenTelemetry.</li></ul></article></div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>13</span></footer></div>

<!--
15:45–17:00 | No confundir tool calling del agente de desarrollo con los protocolos usados en runtime.
-->

---
layout: default
title: "Arquitectura distribuida de TaskForge AI"
---

<div class="acl-page"><header class="acl-header"><div class="acl-kicker">ARQUITECTURA</div><h1>Arquitectura distribuida de TaskForge AI</h1></header><div class="acl-body "><div class="acl-diagram"><div class="acl-node"><strong>Command Center</strong><small>Punto de entrada · enlaces locales y ejecución de la comparación</small></div><div class="acl-grid" style="--cols:2"><section class="acl-lane"><h2>Build time · comparación SDD</h2><div class="acl-grid" style="--cols:2"><div class="acl-node"><strong>GSD Core</strong><small>Vite</small></div><div class="acl-node"><strong>Spec Kit</strong><small>Vite</small></div></div><div class="acl-arrow">↓ contrato compartido</div><div class="acl-node"><strong>Playwright</strong><small>Comparación bajo demanda</small></div><div class="acl-node"><strong>Slidev</strong><small>Presentación local</small></div></section><section class="acl-lane"><h2>Runtime · TaskForge AI</h2><div class="acl-node"><strong>ASP.NET Core</strong><small>Requisito sintético</small></div><div class="acl-grid" style="--cols:3"><div class="acl-node"><strong>Planner</strong><small>Plan</small></div><div class="acl-node"><strong>Executor</strong><small>Tareas</small></div><div class="acl-node"><strong>Reviewer</strong><small>Revisión</small></div></div><div class="acl-arrow">↓ llamadas desde la API</div><div class="acl-grid" style="--cols:2"><div class="acl-node"><strong>Protocols</strong><small>MCP + A2A</small></div><div class="acl-node"><strong>OmniRoute · externo</strong><small>Alias por rol; live opt-in</small></div></div><div class="acl-arrow acl-right">↓</div><div class="acl-right"><div class="acl-node"><strong>Ollama · externo</strong><small>Modelos locales</small></div></div></section></div><div class="acl-callout">Aspire AppHost · OpenTelemetry · trazas, métricas y logs · Cloud providers solo si autorizados</div></div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>14</span></footer></div>

<!--
17:00–19:00 | La secuencia de roles está implementada mediante C#; MAF se usa en modo live. Aspire arranca API y Protocols. Mostrar los límites de cada servicio.
Actualización: nueve recursos definidos en AppHost; Playwright se inicia bajo demanda. Planner, Executor y Reviewer son roles dentro de API, no recursos independientes. OmniRoute/Ollama son referencias externas; live real pendiente.
-->

---
layout: default
title: "Microsoft Agent Framework: roles especializados"
---

<div class="acl-page"><header class="acl-header"><div class="acl-kicker">AGENTES</div><h1>Microsoft Agent Framework: roles especializados</h1></header><div class="acl-body "><div class="acl-grid" style="--cols:3"><article class="acl-card"><span class="acl-number">01</span><h2>Planner</h2><p>Interpreta la intención y propone plan y criterios.</p></article><article class="acl-card"><span class="acl-number">02</span><h2>Executor</h2><p>Transforma el plan en tareas concretas. No ejecuta escrituras externas.</p></article><article class="acl-card"><span class="acl-number">03</span><h2>Reviewer</h2><p>Identifica lagunas, riesgos y validaciones pendientes.</p></article></div><div class="acl-callout">Modo offline: secuencia determinista, sin inferencia. Modo live: opt-in y verificación del gateway.</div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>15</span></footer></div>

<!--
19:00–21:00 | Los agentes MAF se crean con el cliente OpenAI-compatible en live. La secuencia es C# explícito, no un grafo nativo MAF. No afirmar que las tareas se han ejecutado.
-->

---
layout: default
title: "MCP y A2A: fronteras distintas"
---

<div class="acl-page"><header class="acl-header"><div class="acl-kicker">PROTOCOLOS</div><h1>MCP y A2A: fronteras distintas</h1></header><div class="acl-body "><div class="acl-grid" style="--cols:2"><article class="acl-card"><h2>MCP · tools/context</h2><ul><li>Contrato para acceder a herramientas y contexto.</li><li>Servicio TaskForge.Protocols recupera criterios de aceptación.</li><li>Herramienta de solo lectura y sin efectos externos.</li></ul></article><article class="acl-card"><h2>A2A · agentes</h2><ul><li>Interoperabilidad agente a agente.</li><li>Revisor de política independiente por HTTP.</li><li>Respuesta determinista: no es una revisión LLM.</li></ul></article></div><div class="acl-callout">MCP/A2A reales por loopback verificados en CI; no son evidencia de inferencia real.</div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>16</span></footer></div>

<!--
21:00–23:00 | Explicar que los SDKs y llamadas loopback MCP/A2A están verificados en CI; dashboard real pendiente de ensayo. No equiparar A2A y MCP.
-->

---
layout: default
title: "Routing multi-modelo"
---

<div class="acl-page"><div class="acl-body acl-section-body"><div class="acl-section"><span>03</span><h1>Routing multi-modelo</h1><p>Separar el código de los proveedores de inferencia.</p></div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>17</span></footer></div>

<!--
23:00–23:45 | Presentar la capa de gateway como decisión arquitectónica.
-->

---
layout: default
title: "OmniRoute: una interfaz, múltiples modelos"
---

<div class="acl-page"><header class="acl-header"><div class="acl-kicker">ROUTING</div><h1>OmniRoute: una interfaz, múltiples modelos</h1></header><div class="acl-body "><div class="acl-grid" style="--cols:3"><article class="acl-card"><span class="acl-number">01</span><h2>Contrato</h2><p>Un endpoint OpenAI-compatible: /v1. El código no conoce la cuenta del proveedor.</p></article><article class="acl-card"><span class="acl-number">02</span><h2>Política</h2><p>Alias explícitos por rol, prioridad y fallback solo permitido.</p></article><article class="acl-card"><span class="acl-number">03</span><h2>Evidencia</h2><p>El alias pedido no prueba el proveedor usado; verificar ruta, latencia y errores.</p></article></div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>18</span></footer></div>

<!--
23:45–26:00 | Mostrar el endpoint local y el concepto de combos. No hacer llamadas a proveedores facturables.
-->

---
layout: default
title: "Configuración conservadora de la demo"
---

<div class="acl-page"><header class="acl-header"><div class="acl-kicker">ROUTING</div><h1>Configuración conservadora de la demo</h1></header><div class="acl-body "><table class="acl-table"><thead><tr><th scope="col">Alias</th><th scope="col">Principal</th><th scope="col">Fallback permitido</th></tr></thead><tbody><tr><th scope="row">acl-zero-planner</th><td>Llama 3.1 · Ollama</td><td>Qwen 2.5 Coder 3B</td></tr><tr><th scope="row">acl-zero-executor</th><td>Qwen 2.5 Coder 3B</td><td>Llama 3.1</td></tr><tr><th scope="row">acl-zero-reviewer</th><td>Llama 3.1 · Ollama</td><td>Qwen 2.5 Coder 3B</td></tr></tbody></table><div class="acl-callout">Configuración propuesta; verificar servicio local, importación, proxy y ausencia de fallback global.</div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>19</span></footer></div>

<!--
26:00–28:30 | Selección local propuesta. No asumir que está importada o que los modelos están instalados. Verificar servicio Ollama y ruta real antes de usar live.
-->

---
layout: default
title: "Arquitectura híbrida, costes controlados"
---

<div class="acl-page"><header class="acl-header"><div class="acl-kicker">ROUTING</div><h1>Arquitectura híbrida, costes controlados</h1></header><div class="acl-body "><div class="acl-grid" style="--cols:2"><article class="acl-card"><h2>Permitido para la demo</h2><ul><li>Offline por defecto.</li><li>Ollama local, si conexión y modelos verificados.</li><li>Clave restringida a combos y sin rutas remotas.</li></ul></article><article class="acl-card"><h2>Arquitectura extensible</h2><ul><li>Microsoft Foundry, OpenAI, Anthropic.</li><li>Solo habilitar con autorización y coste verificado.</li><li>No degradar silenciosamente a una ruta facturable.</li></ul></article></div><div class="acl-callout">Fail-closed: ante incertidumbre, error visible y cambio explícito al modo offline.</div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>20</span></footer></div>

<!--
28:30–31:00 | La restricción es cero gasto adicional de inferencia. Los modelos locales requieren recursos del equipo. No activar rutas cloud; la política strict está documentada para routing automático, no garantía para combos personalizados.
-->

---
layout: default
title: "Observabilidad y gobernanza"
---

<div class="acl-page"><div class="acl-body acl-section-body"><div class="acl-section"><span>04</span><h1>Observabilidad y gobernanza</h1><p>Aspire + OpenTelemetry: de una respuesta a una ejecución explicable.</p></div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>21</span></footer></div>

<!--
31:00–32:00 | Preparar dashboard y salida de API.
-->

---
layout: default
title: "Aspire y OpenTelemetry"
---

<div class="acl-page"><header class="acl-header"><div class="acl-kicker">OBSERVABILIDAD</div><h1>Aspire y OpenTelemetry</h1></header><div class="acl-body "><div class="acl-grid" style="--cols:4"><article class="acl-card"><span class="acl-number">01</span><h2>AppHost</h2><p>Arranca los servicios y sus dependencias.</p></article><article class="acl-card"><span class="acl-number">02</span><h2>Trace</h2><p>Correlaciona la petición de extremo a extremo.</p></article><article class="acl-card"><span class="acl-number">03</span><h2>Spans</h2><p>Roles, HTTP, MCP y A2A.</p></article><article class="acl-card"><span class="acl-number">04</span><h2>Metrics</h2><p>Duraciones y errores por rol.</p></article></div><div class="acl-callout">El código emite instrumentación; la inspección real del dashboard forma parte del ensayo.</div><div class="acl-evidence">9 recursos definidos · 7 locales/de prueba + 2 referencias externas · <a href="http://127.0.0.1:5090" target="_blank" rel="noopener noreferrer">Command Center</a> · <a href="http://localhost:15888" target="_blank" rel="noopener noreferrer">Aspire Dashboard</a></div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>22</span></footer></div>

<!--
32:00–35:00 | Mostrar topología y correlación de traceId durante ensayo. No registrar prompts, datos sensibles o secretos.
AppHost completo, Slidev y comparador ya verificados en CI; inspección GenAI live en el equipo del ponente pendiente.
-->

---
layout: default
title: "De demo a producción"
---

<div class="acl-page"><header class="acl-header"><div class="acl-kicker">GOBERNANZA</div><h1>De demo a producción</h1></header><div class="acl-body "><div class="acl-grid" style="--cols:3"><article class="acl-card"><span class="acl-number">01</span><h2>Identidad</h2><p>Entra ID, identidades administradas y secretos fuera del repositorio.</p></article><article class="acl-card"><span class="acl-number">02</span><h2>Guardrails</h2><p>Allowlist de herramientas, aprobación humana, cuotas y timeout.</p></article><article class="acl-card"><span class="acl-number">03</span><h2>Evidencia</h2><p>Contratos, evaluación, trazas, calidad y seguridad de dependencias.</p></article></div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>23</span></footer></div>

<!--
35:00–38:00 | Diferenciar arquitectura objetivo de infraestructura desplegada. Azure Container Apps/IaC son opciones posteriores, no recursos creados.
-->

---
layout: default
title: "Demo en directo"
---

<div class="acl-page"><div class="acl-body acl-section-body"><div class="acl-section"><span>05</span><h1>Demo en directo</h1><p>Intent → Spec → Agents → Models → Distributed App → Observability</p></div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>24</span></footer></div>

<!--
38:00–39:00 | Lanzar TaskForge AI con el modo offline. Si live está verificado, alternar de forma explícita.
-->

---
layout: default
title: "Recorrido de la demo"
---

<div class="acl-page"><header class="acl-header"><div class="acl-kicker">DEMO</div><h1>Recorrido de la demo</h1></header><div class="acl-body "><div class="acl-grid" style="--cols:5"><article class="acl-card"><span class="acl-number">01</span><h2>Requisito</h2><p>Organizar una entrega .NET con pruebas.</p></article><article class="acl-card"><span class="acl-number">02</span><h2>Agentes</h2><p>Plan, tareas y revisión.</p></article><article class="acl-card"><span class="acl-number">03</span><h2>Protocolos</h2><p>Criterios MCP y revisión A2A.</p></article><article class="acl-card"><span class="acl-number">04</span><h2>Dashboard</h2><p>Trazas y resultados.</p></article><article class="acl-card"><span class="acl-number">05</span><h2>Routing</h2><p>Solo live si está autorizado y verificado.</p></article></div><div class="acl-callout">Fallback de presentación: ejecución determinista offline; nunca presentarla como inferencia real.</div><div class="acl-evidence"><a href="http://127.0.0.1:5090" target="_blank" rel="noopener noreferrer">Abrir Demo Control Center</a> · <a href="https://github.com/davidop/azure-cloud-lab-2026/actions/runs/47198596218" target="_blank" rel="noopener noreferrer">Validación integral de CI</a></div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>25</span></footer></div>

<!--
39:00–48:00 | Ejecutar requisito sintético, comprobar respuesta, abrir spans y explicar el modo. Mostrar ruta real solo si el gateway está validado.
-->

---
layout: default
title: "Qué está validado y qué falta"
---

<div class="acl-page"><header class="acl-header"><div class="acl-kicker">DEMO</div><h1>Qué está validado y qué falta</h1></header><div class="acl-body "><table class="acl-table"><thead><tr><th scope="col">Componente</th><th scope="col">Evidencia</th><th scope="col">Estado</th></tr></thead><tbody><tr><th scope="row">SDD</th><td>Pruebas de contrato y Playwright</td><td>CI superado</td></tr><tr><th scope="row">Runtime .NET</th><td>Compilación, API offline</td><td>CI superado</td></tr><tr><th scope="row">MCP / A2A</th><td>Llamadas por loopback</td><td>CI superado</td></tr><tr><th scope="row">MAF / gateway</th><td>Contrato con servidor mock local</td><td>CI superado</td></tr><tr><th scope="row">Live real</th><td>Ruta efectiva, cuota y fallback</td><td>Pendiente de ensayo</td></tr></tbody></table><div class="acl-callout">No se han autorizado costes adicionales ni despliegue cloud.</div><div class="acl-evidence">AppHost integral, Slidev, banner/QR y comparador SDD: CI superado · <a href="https://github.com/davidop/azure-cloud-lab-2026/actions/runs/47198596218" target="_blank" rel="noopener noreferrer">Run 47198596218</a></div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>26</span></footer></div>

<!--
48:00–52:00 | No confundir CI con ensayo real. Mostrar logs del repositorio y diferenciar resultados de la demostración real.
-->

---
layout: default
title: "Tres ideas para llevarte"
---

<div class="acl-page"><header class="acl-header"><div class="acl-kicker">CONCLUSIONES</div><h1>Tres ideas para llevarte</h1></header><div class="acl-body "><div class="acl-grid" style="--cols:3"><article class="acl-card"><span class="acl-number">01</span><h2>Spec antes del prompt</h2><p>Una intención explícita es revisable y reutilizable.</p></article><article class="acl-card"><span class="acl-number">02</span><h2>Arquitectura antes del modelo</h2><p>Roles, contratos y routing desacoplados del proveedor.</p></article><article class="acl-card"><span class="acl-number">03</span><h2>Evidencia antes de producción</h2><p>Pruebas, trazas, costes y control humano.</p></article></div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>27</span></footer></div>

<!--
52:00–55:00 | Concluir con la transición de prompt → código a un ciclo industrializable. Reservar preguntas.
-->

---
layout: default
title: "Materiales y feedback"
---

<div class="acl-page"><header class="acl-header"><div class="acl-kicker">PREGUNTAS</div><h1>Materiales y feedback</h1></header><div class="acl-body "><div class="acl-grid" style="--cols:2"><article class="acl-card acl-qr"><h2>Repositorio y código</h2><img src="/sessionize/repository-qr.png" alt="QR del repositorio GitHub" /><a href="https://github.com/davidop/azure-cloud-lab-2026" target="_blank" rel="noopener noreferrer">Abrir enlace ↗</a></article><article class="acl-card acl-qr"><h2>Feedback oficial</h2><img src="/sessionize/feedback-code.png" alt="QR oficial de feedback de Sessionize" /><a href="https://sfeedback.com/FD5G4H" target="_blank" rel="noopener noreferrer">Abrir enlace ↗</a></article></div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>28</span></footer></div>

<!--
55:00–60:00 | Mostrar ambos QR y dar tiempo a escanearlos. QR oficial de feedback y QR del repositorio.
-->

---
layout: default
title: "Apéndice técnico"
---

<div class="acl-page"><div class="acl-body acl-section-body"><div class="acl-section"><span>06</span><h1>Apéndice técnico</h1><p>Comandos, artefactos y rutas de reproducción.</p></div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>29</span></footer></div>

<!--
Material adicional para asistentes; no consume tiempo de la agenda principal.
-->

---
layout: default
title: "Instalar e iniciar GitHub Spec Kit"
---

<div class="acl-page"><header class="acl-header"><div class="acl-kicker">APÉNDICE · REPRODUCCIÓN</div><h1>Instalar e iniciar GitHub Spec Kit</h1></header><div class="acl-body "><p class="acl-intro">Instalación del CLI y preparación del repositorio.</p><pre class="acl-code"><code>uv tool install specify-cli --from git+https://github.com/github/spec-kit.git
specify init . --integration copilot
specify check
copilot</code></pre><div class="acl-callout">La sintaxis exacta puede variar por versión; comprobar specify init --help y documentación del proyecto.</div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>30</span></footer></div>

<!--
Verificar la sintaxis de specify init --help para la versión instalada; la presentación de origen incluía variantes de flags.
-->

---
layout: default
title: "Artefactos de Spec Kit"
---

<div class="acl-page"><header class="acl-header"><div class="acl-kicker">APÉNDICE · REPRODUCCIÓN</div><h1>Artefactos de Spec Kit</h1></header><div class="acl-body "><p class="acl-intro">La especificación, el plan y las tareas se versionan junto al código.</p><pre class="acl-code"><code>.specify/
  memory/constitution.md
  scripts/
  templates/
specs/001-taskforge-ai/
  spec.md
  plan.md
  tasks.md</code></pre></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>31</span></footer></div>

<!--
Mostrar estructura conceptual. Las rutas pueden variar según versión y feature.
-->

---
layout: default
title: "Comandos de Spec Kit"
---

<div class="acl-page"><header class="acl-header"><div class="acl-kicker">APÉNDICE · REPRODUCCIÓN</div><h1>Comandos de Spec Kit</h1></header><div class="acl-body "><p class="acl-intro">Ejemplo de flujo en Copilot CLI; revisar cada salida antes de continuar.</p><pre class="acl-code"><code>/speckit-constitution
/speckit-specify
/speckit-clarify
/speckit-plan
/speckit-tasks
/speckit-implement</code></pre><div class="acl-callout">Añadir checklist / analyze y converge o revisión equivalente según versión instalada.</div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>32</span></footer></div>

<!--
Las skills exactas dependen de la versión e integración. Checklist, analyze y converge pueden formar parte de los gates.
-->

---
layout: default
title: "Una especificación verificable"
---

<div class="acl-page"><header class="acl-header"><div class="acl-kicker">APÉNDICE · REPRODUCCIÓN</div><h1>Una especificación verificable</h1></header><div class="acl-body "><p class="acl-intro">Ejemplo sintético para TaskForge AI, no un resultado ejecutado.</p><pre class="acl-code"><code># Feature: propuesta de tareas
## Objetivo
Proponer plan, tareas y revisión de un requisito.
## Criterios de aceptación
- [ ] Rechazar entrada vacía o &gt; 500 caracteres
- [ ] Tres roles en orden y modo explícito
- [ ] No realizar escrituras externas</code></pre></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>33</span></footer></div>

<!--
Mostrar el vínculo con AI-01/AI-02 y los smoke tests; ejemplo simplificado.
-->

---
layout: default
title: "Empezar con GSD Core"
---

<div class="acl-page"><header class="acl-header"><div class="acl-kicker">APÉNDICE · REPRODUCCIÓN</div><h1>Empezar con GSD Core</h1></header><div class="acl-body "><p class="acl-intro">Distinguir proyectos nuevos de repositorios existentes.</p><pre class="acl-code"><code>npx @opengsd/gsd-core@latest
/gsd-new-project
/gsd-onboard
/gsd-discuss-phase
/gsd-plan-phase
/gsd-execute-phase</code></pre><div class="acl-callout">Consultar las skills de la versión instalada para verify, ship y code review.</div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>34</span></footer></div>

<!--
Instalación interactiva, verificar runtime y versión. No ejecutar instalaciones o descargas durante la charla sin ensayar.
-->

---
layout: default
title: "Integraciones de desarrollo mediante MCP"
---

<div class="acl-page"><header class="acl-header"><div class="acl-kicker">APÉNDICE · MCP</div><h1>Integraciones de desarrollo mediante MCP</h1></header><div class="acl-body "><div class="acl-grid" style="--cols:2"><article class="acl-card"><h2>GitHub MCP</h2><ul><li>Consultar issues y PR con permisos acotados.</li><li>Tasks → issues cuando la integración lo soporte.</li><li>Revisar y aprobar PR antes de merge.</li></ul></article><article class="acl-card"><h2>Azure DevOps MCP</h2><ul><li>Consultar work items y backlog.</li><li>Autenticación de cuenta Microsoft.</li><li>Separar lectura y escritura; mínima autorización.</li></ul></article></div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>35</span></footer></div>

<!--
No recomendar comodines de herramientas en producción. La integración depende de la versión y permisos del servidor MCP.
-->

---
layout: default
title: "Modelos locales: capacidad y límites"
---

<div class="acl-page"><header class="acl-header"><div class="acl-kicker">APÉNDICE · IA LOCAL</div><h1>Modelos locales: capacidad y límites</h1></header><div class="acl-body "><div class="acl-grid" style="--cols:2"><article class="acl-card"><h2>Ollama</h2><ul><li>Servidor de inferencia y API compatible.</li><li>Modelos pequeños: menos recursos, menor capacidad.</li><li>Contexto y tool calling se validan por modelo.</li></ul></article><article class="acl-card"><h2>oMLX / Cline (opcional)</h2><ul><li>oMLX: alternativa para Apple Silicon.</li><li>Cline admite servidores OpenAI-compatible.</li><li>No asumir equivalencia de rendimiento; medir en tu equipo.</li></ul></article></div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>36</span></footer></div>

<!--
Material de referencia del deck de origen. Se han omitido cifras de benchmarks y hardware no verificados.
-->

---
layout: default
title: "Reproducir la aplicación offline"
---

<div class="acl-page"><header class="acl-header"><div class="acl-kicker">APÉNDICE · REPRODUCCIÓN</div><h1>Reproducir la aplicación offline</h1></header><div class="acl-body "><p class="acl-intro">Modo determinista, sin llamadas a modelos. Antes de iniciar, configurar ACL_ENABLE_LIVE=false y TASKFORGE_MODE=offline en el entorno.</p><pre class="acl-code"><code>git clone https://github.com/davidop/azure-cloud-lab-2026.git
cd azure-cloud-lab-2026
npm run demo:install
dotnet run --project src/TaskForge.AppHost
# Contingencia: API sin AppHost
dotnet run --project src/TaskForge.Api</code></pre><div class="acl-callout">El modo offline no es inferencia MAF real; MCP y A2A pueden ejecutarse con AppHost.</div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>37</span></footer></div>

<!--
Requisitos .NET 10 SDK. Abrir la URL que muestra Aspire. ACL_ENABLE_LIVE=false desactiva el modo live en AppHost; TASKFORGE_MODE=offline mantiene offline la API sin AppHost.
Requisitos: .NET 10 SDK y Node.js 22+. Instala dependencias y compila Slidev local antes de arrancar AppHost. Abrir http://127.0.0.1:5090.
-->

---
layout: default
title: "Configuración live: precondiciones"
---

<div class="acl-page"><header class="acl-header"><div class="acl-kicker">APÉNDICE · REPRODUCCIÓN</div><h1>Configuración live: precondiciones</h1></header><div class="acl-body "><p class="acl-intro">Solo tras verificar gateway local, clave restringida y rutas efectivas.</p><pre class="acl-code"><code>ACL_ENABLE_LIVE=true
TASKFORGE_MODE=live
TASKFORGE_ROUTING_PROFILE=zero-cost
TASKFORGE_ZERO_COST_GATEWAY_VERIFIED=true
OMNIROUTE_ENDPOINT=http://127.0.0.1:20128/v1
OMNIROUTE_PLANNER_MODEL=acl-zero-planner
OMNIROUTE_EXECUTOR_MODEL=acl-zero-executor
OMNIROUTE_REVIEWER_MODEL=acl-zero-reviewer</code></pre><div class="acl-callout">No guardar claves, ni activar el perfil antes de verificar la política real.</div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>38</span></footer></div>

<!--
Variables de entorno, no comandos literales de PowerShell. Configurar OMNIROUTE_API_KEY de forma segura fuera del repositorio. El flag es una atestación del operador, no un mecanismo de enforcement del gateway.
ACL_ENABLE_LIVE=true es el opt-in explícito del AppHost; la clave OMNIROUTE_API_KEY se configura fuera de Git.
-->

---
layout: default
title: "¡Gracias!"
---

<div class="acl-page"><div class="acl-body acl-section-body"><div class="acl-v2-closing"><h1>¡Gracias!</h1><img src="/sessionize/banner.jpeg" alt="Cartel oficial de la sesión" class="acl-v2-closing-banner" /><div class="acl-v2-closing-speakers"><span><img src="/sessionize/mvp.webp" alt="Microsoft MVP" class="acl-v2-small-mvp" />Jorge Fernández Sánchez</span><span><img src="/sessionize/mvp.webp" alt="Microsoft MVP" class="acl-v2-small-mvp" />David Oliva Paredes</span></div><a href="https://github.com/davidop/azure-cloud-lab-2026" target="_blank" rel="noopener noreferrer">Repositorio y materiales</a></div></div><footer class="acl-footer"><span>Azure Cloud Lab 2026</span><a href="https://www.azurecloudlab.net" target="_blank" rel="noopener noreferrer">www.azurecloudlab.net</a><span>39</span></footer></div>

<!--
Cierre opcional del apéndice.
-->
