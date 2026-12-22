<!-- shared: pull_request_template v1.0.1 (tamer196/tamer196.github.io/shared), trimmed to the .NET checklist -->
## Paca task
PORT-<n> — <task title>

## What & why
<summary>

## How to test
<exact commands, e.g. docker compose -f compose.test.yaml run --rm tests>

## Checklist
- [ ] Tests added/updated and passing (CI green)
- [ ] Input validated, endpoints authorized (deny by default), errors as ProblemDetails
- [ ] Schema changes only through migrations
- [ ] Docs / README / `.env.example` / OpenAPI updated where relevant
- [ ] No secrets (Trivy secret rules pass), no debug leftovers, no build output committed

Reviewer (Paca): code-reviewer-N
