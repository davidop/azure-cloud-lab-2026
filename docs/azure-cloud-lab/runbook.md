# Runbook — 60 minutes (proposed speaker split)

| Time | Show | Speaker |
|---|---|---|
| 00–05 | Why intent/spec over vibe coding | Both |
| 05–15 | Original PRD, Spec Kit vs GSD, shared Playwright contract | Jorge + David |
| 15–25 | TaskForge AI spec, API, planner/executor/reviewer | David (proposed) |
| 25–35 | OmniRoute model aliases, policy, authorized providers | Jorge (proposed) |
| 35–45 | Aspire topology, traces, MCP vs A2A boundaries | Both |
| 45–55 | Live end-to-end proposal; controlled failure if validated | Both |
| 55–60 | Trade-offs, links, feedback QR, questions | Both |

## Rehearsal checklist
- Run npm run demo:install before the rehearsal, then start AppHost. Open Command Center at http://127.0.0.1:5090 and the authenticated Aspire Dashboard URL from the terminal.
- Open GSD and Spec Kit from Command Center (5174/5175), then run the same Playwright contract on both. Show the real results and open their specification artifacts. Slidev runs at 3030.
- Start Aspire and open API endpoint; submit a synthetic requirement such as "Organizar la entrega de un proyecto .NET con pruebas y documentación".
- Show three distinct role spans, status and elapsed time. Offline baseline is explicitly labeled.
- Only if validated, configure gateway live mode with ACL_ENABLE_LIVE=true for AppHost, run a synthetic request, inspect requested alias versus actual provider in OmniRoute. Failover test requires a controlled unavailable provider and safe quota; do not intentionally disrupt production.
- With AppHost, check MCP criteria and A2A policy review returned by the independent service; show both spans. The policy responder is deterministic. If the protocol service fails, explicitly run the standalone API offline.
- If live fails, explicitly switch to offline and show the error/trace; don't present simulated results as live.
- Verify the included official Sessionize feedback QR and event banner; do not publish personal contact details.
- Before going live: record CI run URL, build, smoke, accessibility checks and local rehearsal evidence. No unapproved paid resources.
