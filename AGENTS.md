# AGENTS.md

Harness turns flagged tickets into pull requests with coding agents. `README.md` explains what it does, its settings and its
security model. `DECISIONS.md` lists behavior that looks like a bug but is intended.

## Commands

```bash
dotnet build GMForce.AI.Harness.Ci.slnf                    # everything but the Aspire host
dotnet test GMForce.AI.Harness.Tests                       # needs git
npm run lint && npm test && npm run build       # in GMForce.AI.Harness.App
aspire run                                      # the container with the Aspire dashboard
bash Deployment/Scripts/generate-compose.sh     # after every change in GMForce.AI.Harness.Host; CI compares the result
dotnet ef migrations add <Name> --project GMForce.AI.Harness.Infrastructure --startup-project GMForce.AI.Harness.Api --output-dir Persistence/Migrations
```

The container test runs the real image, the real Claude Code and the real Codex against stand-ins for their APIs, the ticket
source and GitHub. It takes up to ten minutes for each source and needs no token:

```bash
docker build -f Deployment/Dockerfile -t harness:dev .
docker build -f GMForce.AI.Harness.StandIn/Dockerfile -t harness-stand-in:dev .
bash Deployment/Scripts/test-container.sh harness:dev harness-stand-in:dev AzureBoards
bash Deployment/Scripts/test-container.sh harness:dev harness-stand-in:dev Jira
```

With `KEEP_CONTAINERS=1` it stays up, with the status page on <http://localhost:18080> and the log page on
<http://localhost:19428/select/vmui> (user `harness`, password `stand-in-secret-logs`).

## Projects

| Project | Holds |
|---|---|
| `GMForce.AI.Harness.Domain` | Models with the rules (`TicketRun`, `ChangeSet`, `UsagePause`) and the contracts |
| `GMForce.AI.Harness.Agents` | The catalogue from `agents.json`, and what every agent has in common: requests, answers, sessions. Knows no provider and no other project |
| `GMForce.AI.Harness.Services` | Polling, which ticket is taken and when (`Pickup`), the run's stages (`Runs/Stages`), their outcomes, reviews (`Runs/Reviews`), everything from the merge to production (`Runs/Delivery`), questions to people (`Humans`), messages (`Notices`), the choice of agents, the decision log, guardrails, the usage pause |
| `GMForce.AI.Harness.Claude` | Claude Code as an agent |
| `GMForce.AI.Harness.Codex` | OpenAI's Codex as an agent, and the gateway that adds the key to its requests (`Gateway`) |
| `GMForce.AI.Harness.GitHub` | Pull requests on GitHub, what people write on them, and the checks of a commit |
| `GMForce.AI.Harness.Infrastructure` | git, Azure Boards, Jira, SQLite, settings; one Autofac module each |
| `GMForce.AI.Harness.Api` | Host, controller, prompts and comment texts (`Prompts/`) |
| `GMForce.AI.Harness.App` | Status page in TypeScript and SCSS; only the image contains its build |
| `GMForce.AI.Harness.Host` | Aspire host, the single definition of the harness's container and its log store |
| `GMForce.AI.Harness.StandIn` | Stands in for the outside world in the container test |

## Rules

- Conventions come from the `conventions` plugin of [typhoon41/toolkit](https://github.com/typhoon41/toolkit).
- `/dotnet-build` of that plugin owns `Directory.Build.props`, `Directory.Build.targets`, `BannedSymbols*.txt` and
  `.editorconfig`. Run it to update them; edit only the project values at the top of `Directory.Build.props`.
- Whatever runs as the agent starts through `AgentStartInfo`, which builds its environment from nothing. Starting it any
  other way gives every agent process the harness's tokens.
- Whatever the agent printed goes to the log through `LogContent`, which hides every registered
  `AgentSecret` and splits long content.
- The harness runs git only through `MirrorGit`, never in a folder the agent can write to.
- No enumerations, neither `enum` nor `Enumeration<T>`: a kind that behaves differently is a class of its own, found by its
  name. A stage, an outcome, a run condition, a provider of agents (`IAgentProvider`), a ticket tracker, a reason to take no
  ticket (`IPickupGate`), a reason to ask a person (`IEscalationRule`), a kind of answer (`IAnswerKind`), a page for messages
  (`INoticeChannel`), a way to the test environment (`IRouteToTest`) and a reason not to merge (`IMergeObstacle`) are each added
  as a new class.
- The harness tells people something only by owing a `Notice`, which is delivered after the run is saved and once at most.
- Text of an agent goes through `PageText` before it reaches a page people read.
- Every decision goes to `DecisionLog`. A stage's outcome carries its own; one that is made elsewhere is added there.
- A guardrail comes with a test that fails without it.
- Settings lists have no defaults in `appsettings.json`: .NET merges lists entry by entry.
