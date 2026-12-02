# Hybrid routing decision — option D (2026-12-02)

Architecture: local OmniRoute gateway, independent .NET MAF agents, possible Foundry/OpenAI/Anthropic/local provider targets, local protocols service and Aspire observability. **Approval covers architecture, not additional charges.**

## Run modes

| Mode | Cost policy | Behavior |
|---|---|---|
| Offline (default) | No model calls | Deterministic proposals, actual local MCP/A2A when launched through AppHost |
| Zero-cost live (locked by default) | Only independently verified zero incremental charge, local gateway and dedicated aliases | Real model inference; return errors rather than silently simulate |
| Hybrid with metered providers | Not authorized; disabled | Requires separate written cost limit and approval |

See [routing policy](../../infrastructure/omniroute/routing-policy.json). This file is a conceptual policy, not an OmniRoute native import.

## Prepare a dedicated demo gateway without executing inference

1. Use a separate local OmniRoute instance or verified isolation from existing connections. Bind to loopback, disable public tunnels, and use a dedicated API key with no general provider access.
2. Consult the installed gateway version and [STRICT_ZERO_COST](https://github.com/cheaper-inference/OmniRoute/blob/main/docs/routing/STRICT_ZERO_COST.md) documentation. Enable strict zero-cost enforcement and verify fail-closed behavior; if unavailable or uncertain, stay offline. A local endpoint alone does not guarantee no charges.
3. Create three dedicated combos named acl-zero-planner, acl-zero-executor, acl-zero-reviewer. Use installed local models first; optional fallback only if independently confirmed as zero incremental cost. Do not include billable Foundry/OpenAI/Anthropic endpoints. A subscription alone is not proof of API entitlement.
4. Disable auto-discovery into these combos and paid/global fallback. Confirm the effective routes and key restrictions in the gateway UI. Keep secrets in local environment or secret store, not Git.
5. Only after verifying these controls, enable the explicit local zero-cost profile. The application's verification flag is an operator attestation, not automatic enforcement of gateway policy.
6. If local/free models are unavailable, show the error and restart offline. Never enable billable fallback.

## Local rehearsal (PowerShell)

```powershell
Remove-Item Env:TASKFORGE_MODE -ErrorAction SilentlyContinue
Remove-Item Env:TASKFORGE_ROUTING_PROFILE -ErrorAction SilentlyContinue
Remove-Item Env:TASKFORGE_ZERO_COST_GATEWAY_VERIFIED -ErrorAction SilentlyContinue
dotnet run --project src/TaskForge.AppHost
```

For verified zero-cost inference only: set TASKFORGE_MODE=live, TASKFORGE_ROUTING_PROFILE=zero-cost, TASKFORGE_ZERO_COST_GATEWAY_VERIFIED=true, OMNIROUTE_ENDPOINT=http://127.0.0.1:20128/v1 and the three OMNIROUTE_*_MODEL aliases above. Set OMNIROUTE_API_KEY securely in the local environment. Do not paste it in chat or issue trackers. Until verification, leave the profile locked.

The repository CI uses a loopback mock to test the MAF wire contract; it does not connect to real providers or demonstrate actual gateway routing. Actual provider identity, quota usage and fallback are to be captured from the trusted gateway. No resources are provisioned.

## Portable local-only rehearsal profile

Import [the three explicit combos](../../infrastructure/omniroute/acl-local-combos.json) via Combos > Import > Merge, not Replace. This file follows OmniRoute v3.8.54 portable combo format. It contains no credentials, account IDs, or cloud routes. The documented strict zero-cost guard applies to automatic candidate pools, not proof of enforcement for explicit custom combos. Check effective routing and disable remote/global fallback, use an isolated gateway or key restricted to these combos, and verify Ollama is actually local before enabling the application. Do not reuse management keys. If any doubt, remain offline. The portable configuration has not been imported or exercised on a live instance. See https://github.com/cheaper-inference/OmniRoute/blob/release/v3.8.54/src/lib/combos/portable.ts and https://github.com/cheaper-inference/OmniRoute/blob/release/v3.8.54/docs/routing/STRICT_ZERO_COST.md.
