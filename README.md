# Harness

Harness takes tickets labelled `Agent-Ready` from Azure Boards or Jira Cloud, has a model check that they really are ready
and choose the cheapest agent that suits, implements them in parallel, and opens pull requests. It runs in one Linux
container, with a second one for its logs, in Docker Desktop and on a server alike.

```
flagged ticket -> estimation: ready? how complex? which agent? -> the chosen agent implements and commits
               -> checks and your verification commands -> push -> pull request -> comment on the ticket
```

A ticket that is not ready loses its flag and gets one comment with every missing detail. Flag it again once it is
answered.

## What it never does

- It never touches a ticket without the flag. The flag is checked again before each step, so removing it stops the work.
- It never pushes a change that fails a check: commit convention, ticket reference, forbidden texts, protected paths,
  uncommitted files, or one of your verification commands. The agent gets a limited number of rounds to repair it.
- It never works on text nobody checked: an edited ticket is estimated again.
- It never merges. A person reviews every pull request.

When the Claude allowance is spent, all runs wait for the reset and then continue their sessions, also after a restart.

## Start on your machine

You need Docker Desktop (running), the .NET 11 SDK, the [Aspire CLI](https://aspire.dev) 17, and Claude Code to create
the token. The harness itself never uses your local Claude.

1. In `Configuration`, copy `harness.example.json` to `harness.json` and `agents.example.json` to `agents.json` (git ignores
   both). In `harness.json`, set `Tickets:Source` to `AzureBoards` or `Jira`, fill in that tracker's section and
   `Repository:Url`, and add the commands that prove a change in your repository to `SetupCommands` and
   `VerificationCommands`.
2. Create the three tokens below.
3. Run `aspire run`. The dashboard asks for the tokens and can keep them in .NET user secrets, outside the repository.
4. Open <http://localhost:8080> and label a ticket with `Agent-Ready`.

| Parameter | Token | Permissions |
|---|---|---|
| `claude-oauth-token` | `claude setup-token`, run in your own terminal | Your Claude subscription |
| `tickets-token` | Azure DevOps personal access token, or a [Jira API token](docs/ticket-sources.md#the-jira-token) | Read and change tickets |
| `github-token` | Fine-grained GitHub token for the one repository | Contents and Pull requests: read and write |

Without Aspire, Docker alone is enough:

```bash
docker build --file Deployment/Dockerfile --tag harness .
docker volume create harness_harness-data    # the database; an existing volume is kept
cp Deployment/.env.example Deployment/.env   # fill it in; git ignores it
HARNESS_CONFIG="$PWD/Configuration" docker compose --project-directory Deployment up --detach
```

## Settings

`Configuration/harness.json` holds everything that belongs to your project. `GMForce.AI.Harness.Api/appsettings.json` has the defaults, and
an environment variable such as `Harness__MaximumParallelRuns` wins over both. A missing or wrong value stops the start
and is named in the log. Values are never printed.

| Setting | Meaning |
|---|---|
| `MaximumParallelRuns` | Tickets worked on at the same time |
| `Claude:MaximumRepairRounds` | How often an agent may repair a change that failed a check |
| `Tickets:Source` | `AzureBoards` or `Jira`. [How to switch](docs/ticket-sources.md) |
| `Tickets:ReadyLabel` | The label or tag that flags a ticket |
| `Repository:ProtectedPaths` | Files no ticket may change |
| `Repository:CommitPattern` | What commit and pull request titles must match |
| `UsagePause` | When to try again if Claude does not say when the allowance resets |
| `Templates:ReplacementFolder` | A folder with your own versions of the files in `GMForce.AI.Harness.Api/Prompts` |

Lists are only in `harness.json` and `agents.json`, because .NET would merge two lists entry by entry.

## Agents

`Configuration/agents.json` says which agents exist and which stage each may do. With a bigger or smaller plan, change only
this file and `MaximumParallelRuns`, then restart. The harness itself knows no model names and no allowance sizes.

| Setting | Meaning |
|---|---|
| `Marketplaces`, `Plugins` | The plugins every agent gets in every stage. A missing one stops the start. An agent loads their rules when it needs them |
| `Agents:<name>` | `Provider` (`Claude`), `Model`, `Effort`, and `GoodFor`: which tickets are worth its price. An agent is chosen by this text |
| `Stages:Estimation` | Reads the ticket, rates it from 1 to 10 and chooses an agent for each later stage |
| `Stages:Coding` | Implements the ticket |
| `Agents` of a stage | Who may do it. Nobody else is ever taken. The first one works when the choice is missing or invalid |
| `Tools` of a stage | What an agent may use besides commands that only read and the plugins' rules. Anything else is refused |

### Upgrade from a version without `agents.json`

The start stops and names the new place while an old setting is still in `harness.json`.

| Before | Now, in `agents.json` |
|---|---|
| `Models:Readiness`, `Models:Implementation` | An entry in `Agents`, named in `Stages:Estimation:Agents` or `Stages:Coding:Agents` |
| `Claude:Marketplaces`, `Claude:RequiredPlugins` | `Marketplaces`, `Plugins` |
| `Claude:ReadinessTools`, `Claude:ImplementationTools` | `Stages:Estimation:Tools`, `Stages:Coding:Tools` |

Your own version of `readiness.md` in `Templates:ReplacementFolder` is now `estimation.md` and needs the placeholder
`{{agents}}`.

## Database

Every run is stored in one SQLite file, `/data/harness/harness.db`, on a Docker volume of the machine that runs the container.
There is no database server. The volume is `harness_harness-data` with Docker Compose and `harness-data` with `aspire run`.

Harness never deletes a run. Restarts, new versions and `docker compose down --volumes` leave the Compose volume alone. It is
lost only when somebody deletes it (`docker volume rm`, or `docker volume prune --all` while no harness container exists), or
with the server's disk. Copy it to another machine regularly:

```bash
docker compose --project-name harness stop harness
docker run --rm --volume harness_harness-data:/data:ro --volume "$PWD:/backup" alpine tar -czf /backup/harness-data.tgz -C /data .
docker compose --project-name harness start harness
```

Before a new version changes the database, it saves a copy beside it, `harness.before-upgrade-<time>.db`. When a deployment
goes back to the previous version, the changed database stays. If the previous version cannot use it, stop the harness and
put the copy back:

```bash
docker run --rm --volume harness_harness-data:/data alpine \
    sh -c 'rm -f /data/harness.db-wal /data/harness.db-shm && cp /data/harness.before-upgrade-<time>.db /data/harness.db'
```

## Logs

A second container, `logs`, keeps the logs in [VictoriaLogs](https://docs.victoriametrics.com/victorialogs/), which is free
(Apache 2.0). It holds everything the harness logs and everything Claude does: prompts, text, thinking, each tool call with its
input and result, cost, and the output of your setup and verification commands. Nothing is cut off; long content is split into
numbered parts.

Open <http://localhost:9428/select/vmui> and sign in as `harness`. The password is the parameter `logs-password` in the Aspire
dashboard, or `LOGS_PASSWORD` in `.env`. Choose `Live` to follow the work as it happens. Useful searches:

| Search | Finds |
|---|---|
| `Log:=Decisions Reference:="AB#7"` | Why one ticket went the way it did: who decided what, instead of what, and the reason |
| `Log:=Coding Reference:="AB#7"` | One stage of one ticket |
| `Reference:="AB#7"` | Everything about one ticket |
| `RunId:="<id>" Kind:*` | One run's Claude sessions |
| `Kind:=ToolCall` | What Claude started. Others: `Prompt`, `Text`, `Thinking`, `ToolResult`, `ToolError`, `result` |
| `Command:npm` | Commands the harness ran, with exit code and output |

- **Kept for** 30 days and up to 20 GB, whichever ends first; the oldest days go first. Both are in
  `GMForce.AI.Harness.Host/LogStore.cs`. Run `Deployment/Scripts/generate-compose.sh` after a change.
- **If the store is down,** the work goes on. The same lines are also in daily files in `/data/harness/logs`: the
  last 31, each up to 1 GB.
- **Short files for reading** are in the same folder: `decisions-<date>.log`, and one per stage, such as `coding-<date>.log`.
  Each entry starts with the ticket, the run, the stage, the round and the agent. Whole sessions are only in the store and
  in `harness-<date>.log`.
- **Sensitive:** the logs contain your source code and the tickets' text. The Claude token is replaced by `***` in what Claude
  and its commands print, but only in its plain form.

## Security

- Two users share the container. The harness holds the tickets and GitHub tokens. Claude and your build commands run
  as `agent`, which cannot read the harness's files or environment and cannot become another user.
- The harness pushes from its own copy of the repository. Nothing the agent configures in git runs next to a token.
- **The Claude token is different.** Claude Code needs it, and it runs as `agent`. Claude Code does not hand it to the
  commands it starts, but a program run by the same user could still read it from Claude Code's process.
- Generated code has network access, because builds download packages. Keep the container away from networks it does not
  need.
- Anybody who can flag a ticket can make Claude write code. Limit who can do that on your board.
- The status page has no login. It is published on `127.0.0.1` only. On a server, use an SSH tunnel
  (`ssh -L 8080:localhost:8080 server`) or a proxy that asks for a login. The log page is on port 9428 in the same way, and
  has a password, because generated code can reach it from inside.

## Move to a server

The server needs an x64 Linux, Docker with the compose plugin, and an Azure Pipelines agent that may use Docker. .NET,
Node.js, git and Claude Code are in the image. The pipeline in `Deployment/azure-pipelines.yml` always builds the image and
tests it. Two settings in `Deployment/Variables/variables.yaml` switch on the rest, for builds of `main`:

- `publishImage` stores the image in the registry. It needs steps 1 and 2.
- `deployToProduction` also deploys it, goes back to the previous version if the new one does not become healthy, and
  creates a GitHub release. It needs all steps.

1. Change the names in `Deployment/Variables/variables.yaml` to yours. The pipeline reads the toolkit through the GitHub
   service connection `github-connection`, also with both settings off.
2. Service connection `registry-connection` (Docker registry, allowed to push). For `ghcr.io`, the password is a classic
   GitHub token with `write:packages`. A new image there is private until you change its visibility.
3. Variable group `Production` with the secrets `ClaudeOAuthToken`, `TicketsToken`, `GitHubToken` and `LogsPassword` (any
   long random text); variable group `release-secrets` as the [toolkit describes](https://github.com/typhoon41/toolkit/blob/main/release/docs/ADOPTING.md).
4. Environment `Production` with the server as a virtual machine resource and an approval. Environment
   `application-release` with an exclusive lock. Create both before you set `deployToProduction`, because Azure DevOps
   creates missing ones without any approval.
5. On the server, create the deployment folder, owned by the agent's user, with your `Configuration/harness.json` and
   `Configuration/agents.json` in it. The container reads them as another user, so they must be readable for everybody; they
   contain no secrets. A private image also needs `docker login` there.

Do not run two harnesses on the same flag. Give your machine and the server different labels.

## Code analysis

`Deployment/code-analysis.yml` analyses `main` every night and more thoroughly on Sundays, but only after changes. It only
reports. Set it up once, as the
[toolkit describes](https://github.com/typhoon41/toolkit/blob/main/analysis/docs/ADOPTING.md) in detail:

1. On GitHub, turn on CodeQL's default setup, secret scanning and push protection for the repository.
2. Create a fine-grained GitHub token for the repository with "Code scanning alerts: read and write", and store it as the
   secret `GitHubSarifToken` in a variable group `code-analysis`.
3. In SonarQube Cloud, turn off Automatic Analysis for the project, because it rejects an analysis from a pipeline. Create
   the service connection `SonarCloud` in Azure DevOps. In your own copy, change the two names under `sonarCloud` in the
   file, or remove that part.
4. Create a pipeline from the file, run it once by hand, and permit it to use the variable group and the connection.

The findings are on GitHub under Security, in SonarQube Cloud, and in the summary of each run.

## Other ticket systems and repositories

Azure Boards and Jira Cloud are [a setting](docs/ticket-sources.md). For another ticket system, implement `ITicketSource`
in an Autofac module of its own, name the system in an `ITrackerConnection`, and hand that to `TicketsModule` in
`HarnessHost`. For another code host, implement `IPullRequestPublisher` and use its module there instead of `GitHubModule`.

Projects with other build tools need them in the image: start your own Dockerfile with `FROM` this image.

## Good to know

- Trackers usually send no mail about changes made with your own account. Use a separate account for the token if you
  want to be notified about returned tickets. The status page shows them as well.
- A failed run keeps its worktree until you retry it on the status page.

## License

[Apache 2.0](LICENSE)
