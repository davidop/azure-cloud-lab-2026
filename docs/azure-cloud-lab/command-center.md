# Aspire Command Center — local rehearsal

## Start

Prerequisites: .NET 10, Node.js 22+, npm, local Chromium dependencies. From the repository root:

```powershell
npm run demo:install
dotnet run --project src/TaskForge.AppHost
```

Open http://127.0.0.1:5090. Aspire Dashboard URL and authentication token are in the terminal; do not share the token. All demo services are local; no cloud resources are provisioned.

| Resource | Purpose |
|---|---|
| taskforge-gsd | Independent Vite implementation, loopback 5174 |
| taskforge-speckit | Independent Vite implementation, loopback 5175 |
| presentation-slidev | Local slides, loopback 3030 |
| taskforge-api | Agent proposals and OTel spans |
| taskforge-protocols | Real read-only MCP and deterministic A2A reviewer |
| omniroute | External reference only (20128); not managed by Aspire |
| ollama | External reference and model-list health probe (11434); not managed by Aspire |
| acceptance-tests | Explicit-start Playwright comparison; separate run from the panel |
| demo-control-center | Local dashboard (5090) and same suite on demand |

The install command prebuilds the local Slidev SPA separately from the GitHub Pages build. After editing slides, rebuild with `npm run build:local --prefix presentation/azure-cloud-lab` before restarting. Aspire serves the prebuilt SPA through local Vite preview, not the development server. Offline CI checks the actual local deck and comparison UI; external references are observed only.

Ports 5174, 5175, 3030 and 5090 must be free. Do not expose these services to the LAN/public web. If a port is occupied, stop the conflicting demo process rather than silently switching endpoints. The comparison uses fresh browser contexts and reports actual passed/failed/flaky/skipped counts and duration; no universal method ranking. Results are in memory for the current panel process. The optional screenshot test is skipped by default.

## Live vs offline

The AppHost forces offline mode unless ACL_ENABLE_LIVE=true is explicitly set. This flag does not replace the existing verification and alias restrictions. Never enable it until isolated local routes and gateway credentials are verified. No automatic fallback to paid services. The health probes are GET requests only and do not prove model availability or cost policy. Use the existing offline API as contingency if the gateway is unavailable. The two SDD apps do not call the runtime API or use MAF.

## Telemetry

The API emits role, MCP, A2A and HTTP spans; live agents use the MAF OpenTelemetry wrapper and source/meter TaskForge.GenAI. Sensitive data capture is disabled. Observe the native Aspire dashboard; offline mode never emits fabricated LLM calls/tokens. Requested aliases do not identify the effective model; confirm provider/fallback in OmniRoute separately. GenAI visualization depends on installed dashboard support. CI uses a loopback mock for live contract checks, not a real provider.

## Validation

CI starts the actual AppHost, checks endpoints, verifies offline API + protocols, denies cross-origin test launch, runs the same Playwright suite on both served apps and checks results. Real provider inference, manual accessibility, live dashboard inspection and fallback rehearsal remain separate. No keys or private data in reports. External services are optional; CI does not require either installed.
