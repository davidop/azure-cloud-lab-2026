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
- Run npm run demo:install before rehearsal (includes the local Slidev SPA build). Start AppHost and open Command Center at http://127.0.0.1:5090 and the authenticated Aspire Dashboard URL from the terminal.
- Open GSD and Spec Kit from Command Center (5174/5175), run the same Playwright contract on both, and show measured results. Slidev runs at 3030 from the prebuilt local SPA. Verify keyboard navigation and font legibility.
- Start Aspire and open API endpoint; submit a synthetic requirement such as "Organizar la entrega de un proyecto .NET con pruebas y documentación".
- Show three distinct role spans, status and elapsed time. Offline baseline is explicitly labeled.
- The planned execution host is the presenter-controlled workstation: Aspire AppHost and an isolated OmniRoute instance bound to loopback. Do not use CI or a shared host for live credentials.
- The only configured live aliases are `acl-zero-planner`, `acl-zero-executor` and `acl-zero-reviewer`, restricted to `ollama-local` in the portable combo file. Confirm the Ollama endpoint is genuinely local and inspect each effective route before use; these settings are candidates, not proof of authorization or routing.
- Live mode stays disabled unless the operator verifies isolation, no remote/global or paid fallback, and a hard request/quota limit at the gateway. The portable combos set `maxGlobalAttempts` to 2; verify the installed gateway's counter semantics and enforce at most two model attempts per alias (six maximum across the three-role proposal) before testing. If those limits cannot be confirmed, skip live mode. If a billable route is ever separately approved, record the written spend cap and request/token limits before testing. Never infer a limit from a subscription or the app's timeout.
- Only after those gates pass, set ACL_ENABLE_LIVE=true for AppHost plus the documented zero-cost configuration and submit one synthetic request and record the requested alias separately from the actual provider/model shown in trusted OmniRoute logs. Test a controlled unavailable-provider fallback only against the isolated gateway, under its verified quota; record the fallback route and usage. Never intentionally disrupt production. If the gateway cannot demonstrate the limits or fallback, skip live testing.
- With AppHost, check MCP criteria and A2A policy review returned by the independent service; show both spans. The policy responder is deterministic. If the protocol service fails, explicitly run the standalone API offline.
- If live fails, confirm the API returns its explicit error (no silent offline substitution), then stop live mode and restart in offline mode. Show the error/trace and deterministic offline result as separate runs; don't present simulated results as live.
- Verify the included official Sessionize feedback QR and event banner; do not publish personal contact details.
- For accessibility, rehearse slide navigation and visible focus using only the keyboard; check reading order, text zoom, contrast, reduced motion, and that both image alternatives and the direct feedback link are usable. Record browser/OS, assistive technology (if tested), exact scope, findings, and unresolved barriers; do not claim conformance from a build or source inspection.
- Keep evidence synthetic and redacted: date/commit, host label (not a public hostname), gateway version, effective provider/model route, fallback result, quota/usage counters, trace IDs and visible MCP/A2A spans. Exclude API keys, prompts, account identifiers, private logs, and personal data. No cloud resource creation or billable tests without explicit authorization.
- Before going live: record CI run URL, build, smoke, accessibility checks and local rehearsal evidence. No unapproved paid resources.
