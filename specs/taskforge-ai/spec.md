# TaskForge AI — incremental specification 0.1

The original RF-01–RF-07 contract and Node/Vite snapshots remain unchanged. This extension deliberately supersedes the original no-backend/no-AI constraint only for the new demo.

| ID | Requirement | Acceptance |
|---|---|---|
| AI-01 | Receive a synthetic requirement | Reject blank and over 500 characters |
| AI-02 | Produce a plan, proposed tasks, and review | Three ordered steps, named roles; no external writes |
| AI-03 | Use an OpenAI-compatible gateway via MAF | Explicit live mode and per-role model aliases; no keys in Git |
| AI-04 | Rehearse without inference | Explicit offline label; deterministic response; no remote requests |
| AI-05 | Observe execution | One trace per run, span per role, bounded metric labels, no prompts in telemetry |
| AI-06 | Orchestrate locally | Aspire AppHost starts API and dashboard; validate real traces |
| AI-07 | Integrate MCP and A2A | Real MCP SDK tool and A2A SDK synchronous policy responder over loopback; verify via CI. No write tools. |
| AI-08 | Route and fail over | Pending live test; configure authorized model combos and capture actual provider/failover evidence |
| AI-09 | Ship responsibly | Build, smoke tests, dependency audit, manual accessibility rehearsal; no cloud deployment without authorization |

Offline output is a mock of the workflow only; never report it as MAF execution or a real provider response. Live errors must be visible. Model responses are untrusted proposals, not verified task completion.
