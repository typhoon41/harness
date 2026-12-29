# Decisions

Behavior that looks odd or incomplete but is intended. Change it only with a new decision, never as a drive-by fix.

## Tickets

- **Only the flag starts work.** The query filters on the tag and every fetched ticket is checked again, because board
  queries can lag. An empty flag setting stops the start, so it can never mean "take everything".
- **Tickets are taken one by one.** The next one is compared with what the last one will touch, and only the estimate knows that.
  Taking several at once would save minutes and cost conflicts.
- **The limit for tickets that wait for a person closes above the number and opens below it.** With one number for both, every
  answer would bring a new ticket and perhaps the next question. After a restart the limit counts as reached, because nobody
  knows how it was before.
- **An agent that fails to compare tickets has chosen none.** The harness asks again when something changes, instead of taking a
  ticket that nobody compared. It also asks again after a restart, because somebody may have removed the cause. An answer that
  names no ticket is stored and survives a restart, so it is paid for only once.
- **Not ready means one comment and no flag.** Flagging the ticket again is the only way back in. A verdict that is
  missing, invalid or lists a gap never counts as ready.
- **An edited ticket is estimated again,** so an agent implements only text that was checked.
- **One tracker at a time, chosen by a setting.** Azure Boards and Jira Cloud are implemented; `ITicketSource` is the seam
  for others. Both share one token setting, so switching never leaves an unused secret behind.
- **A run belongs to the tracker its ticket came from.** After a switch it waits instead of failing, because Jira also
  accepts bare numbers and an old id could reach an unrelated ticket.
- **Jira's token is confirmed before every search.** Jira answers a refused token with an empty search and `404`, which would
  look like "no tickets" and "ticket deleted".
- **Settings that moved stop the start.** Ignoring an old flag setting would silently pick up nothing.
- **Its own comments and the answers to them are no part of the ticket,** so an answer does not make the run start over. Any
  other new comment does, because it changes the ticket.

## Agents

- **The estimate chooses the agents, in the call that checks the ticket.** A separate router would pay for a second call that
  reads the same ticket and code.
- **A choice counts only when the settings allow that agent in that stage.** Otherwise the stage's first agent works, and the
  decision log says so. A ticket can therefore never talk its way to a model that nobody configured.
- **The example names an agent of OpenAI in no stage,** so the harness starts without its key.
- **The skills and the plugins' files are allowed in every stage,** whatever `Tools` says. An agent without them would work
  against rules the others follow.
- **A decision is one line in a log of its own.** An agent's reasoning stays in its session log.

## Review and people

- **Agents settle findings without comments.** Each comment sends mails, and nobody has to act on these. The exchange is in the
  pull request's description, whose changes send none, and in the review log. The description therefore belongs to the harness.
- **One agent that wants a person is enough,** however many reviewers accept the change. So are agents that do not agree within
  the allowed rounds, because they would spend the allowance without an end.
- **An answer needs a prefix.** The harness writes with its owner's account, and GitHub refuses a review of one's own pull
  request. A prefix also keeps a remark such as "looks good, but" from starting work.
- **Every comment of the harness ends with an invisible mark,** because its account cannot tell it from its owner. A
  person can quote a whole comment and is still heard, because the mark never counts below an answer. The mark of a question
  is special: what looks like an answer before the first question on a ticket is part of the ticket.
- **Names of people in an agent's text are broken up** with a character nobody sees. Otherwise an agent could mail strangers in
  the owner's name.
- **Published commits are never rewritten,** neither by an agent nor by a push with force. A person may have reviewed them.
- **An edited ticket keeps published work.** Starting over would throw away the branch of an open pull request, so the coding
  agent compares the branch with the new text instead.
- **Reviewers start a new session in every round** and get the open findings and the new commits. Reading a long session again
  would cost more than that.

## Merge, deployment and test

- **The harness merges only when `TestDeployment` is switched on.** This reverses the earlier rule that only a person merges: a
  change nobody merges cannot be tested by an agent. Whoever wants to look first sets `Route` to `AwaitHumanMerge`.
- **It merges the reviewed commit and no other.** GitHub gets the expected commit with the request and refuses any newer one. A
  commit from somebody else makes the harness ask.
- **A merge without a person needs at least one required check,** or the start stops. A review alone does not prove that the change
  builds.
- **The harness never deploys.** Your build server does that already, so the harness needs no access to it. It reads the named
  check on the merge commit or a later one, because a build server may skip commits. A look costs two requests per commit, so it
  covers the ten newest ones. All of them are looked at first, about every ten minutes, and before a person is asked.
- **A failed deployment is a question and no rework.** More often the environment is to blame than the change.
- **Every look waits for the next `PollInterval`.** The container is reachable only from its own machine, so GitHub cannot call it.
  A run that waits keeps its slot, because it goes on without anybody.
- **After the merge the ticket's flag no longer matters.** Stopping quietly would leave a change on the base branch that perhaps
  does not work. A run that then cannot go on fails with a comment.
- **A ticket edited after the merge does not start the run over.** Every comment changes the text, and without a new demand the
  coding agent would have nothing to commit, so the run would fail. The testing agent gets the current text instead. What it
  misses goes back to coding, and there the new text is estimated first.
- **A failed test starts a new branch,** because the old one is merged. Its pull request describes only what is new.
- **A merge gets a comment on the ticket only.** GitHub already tells everybody who watches the pull request.
- **Nothing goes to production.** The harness only says when a change is ready.

## Claude Code

- **The local Claude is never used,** also not in development. The image has a pinned version and a `setup-token` token.
- **Output is `stream-json`, not `json`.** Only the stream says when the usage limit resets, and it shows progress.
- **A spent allowance pauses every run** until the reset and then resumes the same sessions. It uses no repair round.
- **`CLAUDE_CODE_SUBPROCESS_ENV_SCRUB` is off.** It breaks `dontAsk` and the toolkit's skill gate, and Claude Code does
  not pass its token to the commands it starts anyway.
- **The skill gate fails open.** A hook that times out on a loaded machine lets the edit through. The guardrails before
  the push do not depend on it. PowerShell's official Linux build is no remedy: it is 178 MB larger than the SDK's own and
  started no faster under load (median 8.5 s against 8.4 s).

## Codex

- **The key stays with the harness.** Codex hands its environment to every command, so a key given to it could be printed by
  one. It gets a password for one session instead, and `OpenAiGateway` replaces it by the key.
- **Codex's own sandbox is off.** It needs user namespaces, which a container without privileges does not have. The user
  Codex runs as sets the limits instead.
- **The gateway decides whether the budget is spent,** because it sees OpenAI's answer. Codex reports only a text that can change
  with any version.
- **OpenAI's rate limits pause everything as well,** once Codex has given up on them. Going on with other agents would need a
  second kind of pause for a rare case.
- **WebSockets are refused with `426`.** Codex then uses ordinary requests at once. Any other answer makes it try five times.
- **`multi_agent`, `remote_plugin` and the web search are off.** The first spends the budget unseen, the second downloads
  OpenAI's plugins at every start, and the third would carry parts of the code to a search.
- **The settings of a provider without an agent in any stage are not read.** Its key may be missing.

## Isolation

- **Three Linux users.** Only `harness` has the tickets and GitHub tokens and the OpenAI key; Claude and all project commands run
  as `agent`. Codex cannot be told which tools it may use, so where it may not change files it runs as `reader`, who owns none.
  The container starts as root and uses `setpriv`, so it needs `SETUID` and `SETGID` and no other capability.
- **Two clones.** The harness pushes from its own mirror and takes finished commits as a bundle, so git settings or hooks
  written by generated code never run next to a token.
- **Generated code could read the Claude token** from Claude Code's process, because both run as `agent`. Accepted: Claude
  Code needs the token.
- **The status page has no login,** so its port is published on `127.0.0.1` only.

## Operations

- **The database is SQLite, not a server.** One process writes a few small tables. A database server would add a container, a
  password and backups without a gain. Change this when several harnesses have to share their runs.
- **Runs are never deleted.** Nothing in the harness removes one, every migration keeps them, and Compose does not own their
  volume. Copies made before an upgrade stay as well. A cleanup needs a new decision.
- **The agents' sessions are logged uncut,** tool results included, because the reason for a failure is usually in one. Content
  over the log store's limit is split, never shortened. They have level Debug, so the container's console stays readable.
- **The log store has a password although its port is local.** Generated code runs in the same network and could otherwise
  read, forge or flood the logs.
- **The harness does not wait for the log store.** The daily files hold the same lines when the store is down.
- **The harness itself has no test environment.** A second running harness would compete for the same tickets.
- **Settings lists live only in `Configuration/harness.json`.** .NET merges two lists entry by entry.
- **`docker-compose.yaml` is generated** from the Aspire host, the single definition of the container. CI compares them.
- **Unexpected errors are only logged.** GMForce.Bricks mails them to a developer and logs a second error when no mail
  sender is registered, so `ErrorsModule` registers one that sends nothing.
- **Code analysis has no mutation testing.** The tests start git and wait for clocks, so it would take hours.
- **HTTP retries are limited to safe methods,** so a comment or pull request is never created twice.
