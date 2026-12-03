# Validation ledger — 2026-12-02

## Verified prior to protocol extension

Commit d66ff75c7e34a4239d91a4d554e276069d50717c:
- [Azure Cloud Lab validation](https://github.com/davidop/azure-cloud-lab-2026/actions/runs/46936705750): API/AppHost compilation, offline smoke and Slidev build passed.
- [Quality gate](https://github.com/davidop/azure-cloud-lab-2026/actions/runs/46936705556): original TaskForge contract, two implementations and Playwright passed.
- [Accessibility baseline](https://github.com/davidop/azure-cloud-lab-2026/actions/runs/46936706789): workflow completed; automated findings are non-blocking and do not establish conformance.

## Protocol extension

Commit b78a1b559c901fbc8b2de96efe351ca02ed05ce5 adds independent local service and real SDK clients. Re-run all checks before merging. CI must demonstrate MCP criteria and A2A policy response over loopback HTTP; this is not live model inference.

## Still required

Actual Aspire dashboard rehearsal and trace inspection; inspect dependency audit output; manual accessibility testing; configure authorized model aliases on a trusted OmniRoute gateway and test live routing/fallback. No secrets or paid cloud calls in CI. Official event banner and Sessionize feedback QR are included and published.

## Security and protocol remediation

[CI 46937521792](https://github.com/davidop/azure-cloud-lab-2026/actions/runs/46937521792) detected two C# SDK signature errors and Aspire 13.6.4 security advisories. Corrected signatures and pinned 13.6.5 per [GHSA-4g86-54fm-h9h8](https://github.com/advisories/GHSA-4g86-54fm-h9h8) and [GHSA-f7vh-h5g3-7jrh](https://github.com/advisories/GHSA-f7vh-h5g3-7jrh). Treat NU1903/NU1904 as build errors. Revalidation required.

## PR #1 verified and merged

Commit 0a1727fb9fd3ea6e2b9581344cbea434219b7e4b: [runtime and Slidev](https://github.com/davidop/azure-cloud-lab-2026/actions/runs/46938941957), [legacy quality](https://github.com/davidop/azure-cloud-lab-2026/actions/runs/46938941926), [accessibility baseline](https://github.com/davidop/azure-cloud-lab-2026/actions/runs/46938941948) successful. Logs explicitly confirm MCP and A2A loopback calls and no vulnerable NuGet packages detected for API, Protocols and AppHost. No live model inference. Merge commit 7293e8f876d7a822c9e8cbfac10100aefd5a0e01.
