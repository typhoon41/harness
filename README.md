# Harness

Harness takes tickets labelled `Agent-Ready` from Azure Boards or Jira Cloud, has a model check that they really are ready
and choose the cheapest agents that suit, implements them in parallel, opens pull requests, and has other agents review them.
If you switch it on, it also merges the change, waits for its deployment and has an agent test it there. You are asked only when
the agents should not decide alone. It runs in one Linux container, with a second one for its logs, in Docker Desktop and on a
server alike.

```
flagged ticket -> estimation: ready? how complex? which agents?
               -> coding -> checks and your verification commands -> pull request -> review -> you merge it
                    ^                                                                  |
                    +------------------- findings, or your answer ---------------------+

or, after the review -> merge -> test environment -> test -> "ready for production"
```

A ticket that is not ready loses its flag and gets one comment with every missing detail. Flag it again once it is
answered.

## What it never does

- It never touches a ticket without the flag. The flag is checked again before each step, so removing it stops the work. Only
  after the merge it no longer matters, because the change is then in the base branch.
- It never pushes a change that fails a check: commit convention, ticket reference, forbidden texts, protected paths,
  uncommitted files, or one of your verification commands. The agent gets a limited number of rounds to repair it.
- It never writes code for a text nobody checked: an edited ticket is estimated again. When you edit it after the merge, the
  change is tested against the new text, and the estimate follows only if something is missing.
- It never merges unless you [switch that on](#after-the-review). Then it merges only the reviewed commit, and only when your
  required checks are green.
- It never brings anything to production.
- It never rewrites a commit that people could already see. Rework adds commits to the pull request.

When an allowance is spent, everything stops: no agent starts, no run goes on and no ticket is taken. That holds for Claude's
five hours and week, and for the credit of an OpenAI key. All of it continues by itself after the reset, in the same sessions,
also after a restart. Your answers are still read meanwhile.

## Which ticket is next

Only flagged tickets are ever taken, one at a time. If there is none, the harness waits for one. It takes the most urgent one,
by the ticket's priority and then by its age. While other work is unfinished, a cheap agent compares the ready tickets with it
and passes over those that would end in a serious conflict. It compares ten tickets at a time, the most urgent ones first, and is
asked again only when a ticket or the work has changed.

With `MaximumParallelRuns` at 3, no other ticket is taken while

- 3 tickets are in progress. One that waits for you is not in progress, but as soon as you answer, it comes before any new one;
- more than 3 tickets wait for you, and from then on until fewer than 3 do. So at most 6 tickets are ever unfinished;
- the last ticket is not estimated yet, because only then is it known what it touches.

The [status page](#the-status-page) says why no ticket is taken. The log also says why the agent passed one over: search for
`Log:=Decisions Stage:=Pickup`.

## When you are asked

Findings go back to the coding agent without a comment, so they send you no mail. You read them in the pull request's
description, with the name of each reviewer and the coding agent's reply, and in the log. Comments are written only when you
are asked something, when a run ends, and on the ticket when its change is merged.

You are asked when any coding, reviewing or testing agent wants a person to decide, when the work is given up, and when the agents
do not agree within `MaximumRounds`. The run then waits, and other tickets take its place. The question is a comment on the pull
request with every reviewer's findings. If there is no pull request yet, it is a comment on the ticket.

**Start your answer with one of these words.** Every question repeats them at its end.

| Answer | What happens |
|---|---|
| `/approve` | The run goes on as if the agents had agreed. If the work was given up, the coding agent continues it |
| `/request-changes` and what must change | The coding agent gets everything you wrote since the question, comments on lines included. Afterwards the agents review again and can finish without you |

- An answer without one of the words changes nothing, and the status page says that it was not understood.
- Only answers of the people in `Humans` count, and only those written after the question.
- GitHub does not let you use its *Approve* and *Request changes* buttons on pull requests of your own account, so write a
  comment. Other people in `Humans` can use the buttons.
- Removing the flag from the ticket ends the run, unless its change is already merged.

**GitHub sends no mail about what your own account does,** and the harness uses your account. In your
[notification settings](https://github.com/settings/notifications), turn on *Include your own updates*.

## The status page

<http://localhost:8080> shows every run with its ticket, pull request and cost, and at the top when work continues after a spent
allowance, or why no ticket is taken.

| Group | What you find there |
|---|---|
| Waiting for your answer | The question, where to answer it, and the words to start with |
| Failed or sent back | The reason or the missing details. *Retry* continues a failed run |
| In progress | The stage and its agents, what they are doing, or what the run waits for, such as a check. *Stop* ends the run and removes the flag |
| Finished | The latest runs that are over |

A higher round than 1 means that the work went back: to repair a failed check, after a review or a test, or after your answer.

## After the review

Without these stages, a run ends with a reviewed pull request that you merge. Switch them on in `Configuration/agents.json` with
`"Enabled": true`, each one after the one before:

1. **`TestDeployment`** merges the pull request and waits until your build server has deployed it to the test environment. The
   harness deploys nothing itself. It only reads the checks your build server reports to GitHub, by the names you see on a
   commit there.
2. **`Testing`** gives an agent the address of the test environment, the ticket and the description of the change. If something
   does not work, the ticket goes back to the coding agent, on a new branch with a pull request of its own.
3. **`ProductionNotice`** tells you on the pull request and the ticket that the change is ready for production. Without it, the
   comment about the merge is the last one you get.

`Route` decides who merges:

| `Route` | What happens |
|---|---|
| `MergeAfterReview` | The harness merges as soon as the agents accept the change and `RequiredChecks` are green. This is the default |
| `AwaitHumanMerge` | You are asked first. Merge the pull request yourself, or answer `/approve` and the harness merges it |

- **A failed check, or a branch that no longer fits the base branch,** goes back to the coding agent and is reviewed again.
- **Choose checks that really run on pull requests.** One that only runs on the base branch never becomes green there, and the
  harness asks you after `LongestWait`.
- **Whoever can flag a ticket can bring code to your test environment** with `MergeAfterReview`, without anybody looking at it.
- **The agent tests with `curl`.** The image has no browser. Where one is needed, the agent asks you to look, or you extend the
  image. An agent of OpenAI ignores the stage's `Tools`, but has the same network.

## Start on your machine

You need Docker Desktop (running), the .NET 11 SDK, the [Aspire CLI](https://aspire.dev) 17, and Claude Code to create
the token. The harness itself never uses your local Claude.

1. In `Configuration`, copy `harness.example.json` to `harness.json` and `agents.example.json` to `agents.json` (git ignores
   both). In `harness.json`, set `Tickets:Source` to `AzureBoards` or `Jira`, fill in that tracker's section and
   `Repository:Url`, and add the commands that prove a change in your repository to `SetupCommands` and
   `VerificationCommands`. In `agents.json`, fill in your two accounts under `Humans`.
2. Create the tokens below.
3. Run `aspire run`. The dashboard asks for the tokens and can keep them in .NET user secrets, outside the repository.
4. Open <http://localhost:8080> and label a ticket with `Agent-Ready`.

| Parameter | Token | Permissions |
|---|---|---|
| `claude-oauth-token` | `claude setup-token`, run in your own terminal | Your Claude subscription |
| `openai-api-key` | Only for [agents of OpenAI](#agents-of-openai), otherwise leave it empty | Responses: write |
| `tickets-token` | Azure DevOps personal access token, or a [Jira API token](docs/ticket-sources.md#the-jira-token) | Read and change tickets |
| `github-token` | Fine-grained GitHub token for the one repository | Contents and Pull requests: read and write. Commit statuses: read, for [`TestDeployment`](#after-the-review) |

For `TestDeployment` on a **private** repository you need a classic GitHub token with the scope `repo` instead, because GitHub
offers no permission for its checks in fine-grained ones.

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
| `MaximumParallelRuns` | Tickets worked on at the same time, and the limit for [those that wait for you](#which-ticket-is-next). Default 3. All of them build in one container with 6 GB, so lower it or raise `Memory` in `GMForce.AI.Harness.Host/ServiceContainer.cs` for large projects |
| `Claude:MaximumRepairRounds` | How often an agent may repair a change that failed a check |
| `Tickets:Source` | `AzureBoards` or `Jira`. [How to switch](docs/ticket-sources.md) |
| `Tickets:ReadyLabel` | The label or tag that flags a ticket |
| `Repository:ProtectedPaths` | Files no ticket may change |
| `Repository:CommitPattern` | What commit and pull request titles must match |
| `Claude:RunTimeout`, `Codex:RunTimeout` | How long an agent may work without an end. Default one hour |
| `UsagePause` | When to try again if nobody says when the allowance resets. OpenAI never does |
| `Templates:ReplacementFolder` | A folder with your own versions of the files in `GMForce.AI.Harness.Api/Prompts` |

Lists are only in `harness.json` and `agents.json`, because .NET would merge two lists entry by entry.

## Agents

`Configuration/agents.json` says which agents exist and which stage each may do. With a bigger or smaller plan, change only
this file and `MaximumParallelRuns`, then restart. The harness itself knows no model names and no allowance sizes.

| Setting | Meaning |
|---|---|
| `Marketplaces`, `Plugins` | The plugins every agent gets in every stage. A missing one stops the start. An agent loads their rules when it needs them |
| `Agents:<name>` | `Provider` (`Claude` or `Codex`), `Model`, `Effort`, and `GoodFor`: which tickets are worth its price. An agent is chosen by this text. One that no stage names costs nothing and needs no key |
| `Agents:<name>:Price` | US dollars for a million tokens, only for `Codex`, which does not tell what a session costs. Without it the costs are 0 |
| `Stages:Pickup` | Compares the ready tickets with the work in progress. Without this stage, the most urgent ticket is taken unseen |
| `Stages:Estimation` | Reads the ticket, rates it from 1 to 10 and chooses an agent for each later stage |
| `Stages:Coding` | Implements the ticket, and solves what a review or a person wants changed |
| `Stages:Review` | Reads the change and judges it by the same rules. A later round looks only at what is new |
| `Agents` of a stage | Who may do it. Nobody else is ever taken. The first one works when the choice is missing or invalid |
| `Tools` of a stage | What an agent may use besides commands that only read and the plugins' rules. Anything else is refused |
| `Humans:<name>` | Somebody who can be asked: `GitHub` is their user name there. `Tracker` is their sign-in address in Azure Boards, or their [account id in Jira](docs/ticket-sources.md#people-who-answer-questions) |
| `Humans` of a stage | Who is asked in it. The answer of any one of them is enough |
| `Reviewers` | How many agents review side by side at most. Each one more costs a whole review. Default 1 |
| `MaximumRounds` | After this many rounds without an agreement, or this many failed tests, you are asked. Default 3 |
| `Enabled` of a stage | `false` leaves the stage out and does not read its settings. `Estimation`, `Coding` and `Review` cannot be left out |
| `TestDeployment:Route` | [Who merges](#after-the-review) |
| `TestDeployment:RequiredChecks` | The checks that must be green on the pull request before the harness merges it |
| `TestDeployment:DeployedCheck` | The check that becomes green on a commit of the base branch once it is on the test environment |
| `TestDeployment:MergeMethod` | `squash`, `merge` or `rebase`. Your repository has to allow it. Default `squash` |
| `TestDeployment:LongestWait` | You are asked when a check or the deployment takes longer. Default two hours |
| `Testing:Url` | The address of the test environment, as the container reaches it |

An agent can correct the choice for the next step once it knows the change: the coding agent names a better reviewer, and a
reviewer a stronger coding agent.

### Agents of OpenAI

The example has one, `astra`, that no stage names yet. To use it, add it to `Agents` of a stage, for example `Review`, and set
`openai-api-key`. It works with OpenAI's Codex and gets the same plugins and prompts. This is different from Claude:

- **Budget:** a key has no limit of five hours or a week. Load credit in advance and leave the automatic top-up off. When the
  credit is spent, everything stops as it does for Claude, and the harness tries again as `UsagePause` says.
- **`Tools` has no effect,** because Codex knows no such list. In a stage that allows neither `Edit` nor `Write`, Codex runs as a
  user that can read your code but change nothing. It may still run any other command, also ones that use the network.
- **The toolkit's hooks do not guard it.** The prompts ask for the rules, and the log shows which ones it has read. The harness's
  own checks before the push are the same for all agents.

### Upgrade from a version without `agents.json`

The start stops and names the new place while an old setting is still in `harness.json`.

| Before | Now, in `agents.json` |
|---|---|
| `Models:Readiness`, `Models:Implementation` | An entry in `Agents`, named in `Stages:Estimation:Agents` or `Stages:Coding:Agents` |
| `Claude:Marketplaces`, `Claude:RequiredPlugins` | `Marketplaces`, `Plugins` |
| `Claude:ReadinessTools`, `Claude:ImplementationTools` | `Stages:Estimation:Tools`, `Stages:Coding:Tools` |

- Fill in `Humans`, and copy `Stages:Review` from the example. The start names whatever is missing.
- Let running tickets finish first. Finished runs stay on the status page.
- Your own versions of prompts in `Templates:ReplacementFolder`: `readiness.md` is now `estimation.md` and needs the placeholder
  `{{agents}}`, `implementation.md` needs `{{agents}}` as well, and `repair.md` needs `{{history}}`.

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
(Apache 2.0). It holds everything the harness logs and everything the agents do: prompts, text, thinking, each tool call with its
input and result, cost, and the output of your setup and verification commands. Nothing is cut off; long content is split into
numbered parts.

Open <http://localhost:9428/select/vmui> and sign in as `harness`. The password is the parameter `logs-password` in the Aspire
dashboard, or `LOGS_PASSWORD` in `.env`. Choose `Live` to follow the work as it happens. Useful searches:

| Search | Finds |
|---|---|
| `Log:=Decisions Reference:="AB#7"` | Why one ticket went the way it did: who decided what, instead of what, and the reason |
| `Log:=Review Reference:="AB#7"` | One stage of one ticket. For the review, that is every finding in full |
| `Reference:="AB#7"` | Everything about one ticket |
| `RunId:="<id>" Kind:*` | One run's sessions with the agents. Add `Agent:="opus"` for those of one agent |
| `Kind:=ToolCall` | What the agents started. Others: `Prompt`, `Text`, `Thinking`, `ToolResult`, `ToolError`, `result` |
| `Command:npm` | Commands the harness ran, with exit code and output |

- **Kept for** 30 days and up to 20 GB, whichever ends first; the oldest days go first. Both are in
  `GMForce.AI.Harness.Host/LogStore.cs`. Run `Deployment/Scripts/generate-compose.sh` after a change.
- **If the store is down,** the work goes on. The same lines are also in daily files in `/data/harness/logs`: the
  last 31, each up to 1 GB.
- **Short files for reading** are in the same folder: `decisions-<date>.log`, and one per stage, such as `coding-<date>.log`.
  Each entry starts with the ticket, the run, the stage, the round and the agent. Whole sessions are only in the store and
  in `harness-<date>.log`.
- **Sensitive:** the logs contain your source code and the tickets' text. The Claude token and the OpenAI key are replaced by
  `***` in what agents and their commands print, but only in their plain form.

## Security

- Three users share the container. The harness holds the tickets and GitHub tokens and the OpenAI key. The agents and your build
  commands run as `agent`, which cannot read the harness's files or environment and cannot become another user. Codex runs as
  `reader` where it may not change files.
- The harness pushes from its own copy of the repository. Nothing the agent configures in git runs next to a token.
- **The Claude token is different.** Claude Code needs it, and it runs as `agent`. Claude Code does not hand it to the
  commands it starts, but a program run by the same user could still read it from Claude Code's process.
- **The OpenAI key never leaves the harness.** Codex sends its requests to the harness with a password that is worthless after the
  session, and the harness adds the key.
- Generated code has network access, because builds download packages. Keep the container away from networks it does not
  need.
- Anybody who can flag a ticket can make an agent write code. Limit who can do that on your board.
- The status page has no login. It is published on `127.0.0.1` only. On a server, use an SSH tunnel
  (`ssh -L 8080:localhost:8080 server`) or a proxy that asks for a login. The log page is on port 9428 in the same way, and
  has a password, because generated code can reach it from inside.

## Move to a server

The server needs an x64 Linux, Docker with the compose plugin, and an Azure Pipelines agent that may use Docker. .NET,
Node.js, git, Claude Code and Codex are in the image. The pipeline in `Deployment/azure-pipelines.yml` always builds the image and
tests it. Two settings in `Deployment/Variables/variables.yaml` switch on the rest, for builds of `main`:

- `publishImage` stores the image in the registry. It needs steps 1 and 2.
- `deployToProduction` also deploys it, goes back to the previous version if the new one does not become healthy, and
  creates a GitHub release. It needs all steps.

1. Change the names in `Deployment/Variables/variables.yaml` to yours. The pipeline reads the toolkit through the GitHub
   service connection `github-connection`, also with both settings off.
2. Service connection `registry-connection` (Docker registry, allowed to push). For `ghcr.io`, the password is a classic
   GitHub token with `write:packages`. A new image there is private until you change its visibility.
3. Variable group `Production` with the secrets `ClaudeOAuthToken`, `TicketsToken`, `GitHubToken` and `LogsPassword` (any
   long random text), and `OpenAiApiKey` if a stage has an agent of OpenAI; variable group `release-secrets` as the [toolkit describes](https://github.com/typhoon41/toolkit/blob/main/release/docs/ADOPTING.md).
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
`HarnessHost`. For another code host, implement `IPullRequests` and use its module there instead of `GitHubModule`.

Projects with other build tools need them in the image: start your own Dockerfile with `FROM` this image.

## Good to know

- Trackers usually send no mail about changes made with your own account. Use a separate account for the token if you
  want to be notified about returned tickets. The status page shows them as well.
- A failed run keeps its worktree until you retry it on the status page.
- Do not push to a branch of the harness while its run is unfinished. The harness never overwrites your commits, so its next push
  would fail. Say what you want changed instead.
- The harness owns the description of its pull requests and replaces it after every round. Write your notes into a comment.

## License

[Apache 2.0](LICENSE)
