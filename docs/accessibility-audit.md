# Accessibility audit and evidence register

Baseline inventory: 2026-11-29; source ref f48a40646af0222eae9c35089c32510d6c6655de.

- Scope: Public AI-native by design dashboard, presentation and educational starter.
- Verified inventory: `dashboard/index.html`, `presentation/index.html`
- Initial conformance: **unknown**. No manual assistive-technology tests or browser results recorded as of proposal.
- Priority assessment: Keyboard interaction, timer and game-state announcements, contrast, scoreboard alternatives, and reduced motion. The initial local scan does not exercise gameplay or individual workspaces.

## Acceptance matrix

| Check | Method | Initial status |
| --- | --- | --- |
| Policy, reporting and ownership | CI structure check | Pending CI |
| Semantic labels, contrast and HTML rules | axe in Chromium, initial local routes only | Pending |
| Keyboard / focus and no trap | Manual keyboard test, where applicable | Pending |
| Screen reader and text scaling | NVDA/VoiceOver or platform equivalent | Pending |
| Motion, non-color cues, alternatives | Manual evaluation including reduced motion | Pending |
| Critical user journeys or content | Manual task-based review using synthetic data | Pending |

## CI and release gate
The separate accessibility baseline workflow enforces existence of the policy sections. It also runs axe on the listed local HTML entry points with external requests blocked; incomplete rendering and blocked assets limit coverage. Findings are reported in JSON and are initially non-blocking to establish a baseline. Existing workflows are unchanged. Review actual artifacts and classify findings before introducing a regression threshold; do not mark a release accessible solely from a green workflow. Keep reports free of secrets and private data.

For every subsequent evaluation record date, commit, test environment, exact scope, findings, manual result, issue links and remediation verification. Escalate critical issues and document exceptions with owner and review date.

## Azure Cloud Lab increment (2026-12-02)

New scope: `presentation/azure-cloud-lab/slides.md` and `src/TaskForge.Api/wwwroot/index.html`. Build/smoke tests are not accessibility evidence. Manual keyboard, zoom, focus, contrast and screen-reader testing pending. Static axe scope can inspect the initial API page but not live results or Slidev navigation; record actual evidence before claiming any coverage.

## Command Center increment (2026-12-03)

New scope: dashboard/command-center.html and its dynamic results. Native buttons, links, table headers, visible focus, live status and no animation are included. CI verifies actual workflows; manual keyboard, zoom, screen reader and dynamic axe review are pending. No conformance claim.
