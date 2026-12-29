# Azure Boards or Jira

Harness takes its tickets from one tracker at a time. Which one is a setting, so switching needs no code change and no new
image. Jira means Jira Cloud (`https://<company>.atlassian.net`); Jira Data Center has a different API and is not supported.

## The switch

`Configuration/harness.json` can hold both trackers. Only the one named in `Tickets:Source` is read and checked.

```json
"Tickets": {
  "Source": "Jira",
  "ReadyLabel": "Agent-Ready"
},
"Jira": {
  "Url": "https://company.atlassian.net",
  "Project": "PROJ",
  "Email": "you@company.com",
  "IgnoredStates": [ "Done", "Closed", "Resolved" ],
  "TextFields": [ "description" ]
},
"AzureBoards": {
  "Url": "https://dev.azure.com/organisation",
  "Project": "Some project",
  "IgnoredStates": [ "Resolved", "Closed", "Done", "Removed" ],
  "TextFields": [ "System.Description", "Microsoft.VSTS.Common.AcceptanceCriteria" ]
}
```

To switch, in either direction:

1. Fill in the section of the new tracker.
2. Set `Tickets:Source` to `Jira` or `AzureBoards`.
3. Replace the tickets token with one of the new tracker. There is one token setting for both:

   | You start the harness with | Name of the token |
   |---|---|
   | `aspire run` | parameter `tickets-token` |
   | Docker compose | `TICKETS_TOKEN` in `.env` |
   | The pipeline | secret `TicketsToken` in the variable group `Production` |

4. Restart the harness. With the pipeline, deploy again, because that is what writes the new token to the server.
5. Label one small test ticket and watch it on the status page.

If a value is missing or wrong, the harness does not start and the log names the setting.

### Runs that are not finished

Let running tickets finish before you switch. If you do not, nothing is lost: a run belongs to the tracker its ticket came
from. After the switch it waits, the status page says so, and it cannot be retried or stopped. It continues when you switch
back. The harness never sends anything about an old ticket to the new tracker.

## Settings

| Setting | Meaning |
|---|---|
| `Tickets:Source` | `AzureBoards` (default) or `Jira` |
| `Tickets:ReadyLabel` | The Jira label or Azure Boards tag that starts work. Default `Agent-Ready`. No spaces with Jira |
| `Jira:Url` | The address you open Jira at |
| `Jira:Project` | The project's key: `PROJ` for tickets such as `PROJ-12` |
| `Jira:Email` | The address of the Atlassian account that owns the token |
| `Jira:ApiUrl` | Only for a token with scopes, see below |
| `Jira:ReferencePattern` | How commits and pull requests mention the ticket. Default `{id}`, which gives `PROJ-12` |
| `IgnoredStates` | Tickets in these states are left alone. Use the names your workflow shows |
| `TextFields` | Fields Claude gets as the ticket's text, besides title and comments |

The most urgent ticket comes first, by the priority field that both trackers have: 1 before 4 in Azure Boards, the order your
administrator gave the priorities in Jira. Between equal ones, the older ticket comes first.

In Jira, acceptance criteria are often in a custom field. Add its id, such as `customfield_10035`. An administrator finds it
in the field's settings; it is also in `<Jira:Url>/rest/api/3/field`, opened in a browser where you are signed in.

## The Jira token

A company account that signs in through single sign-on works. The harness never uses your password; it uses the account's
email address together with an API token.

1. Sign in with that account and open <https://id.atlassian.com/manage-profile/security/api-tokens>.
2. Create an API token **without scopes** and copy it.
3. Put it into the tickets token, and the account's address into `Jira:Email`.

The account needs the project permissions *Browse projects*, *Edit issues* (to remove the label) and *Add comments*.

- **Your company may not allow it.** An administrator can block or restrict API tokens. Then ask them, or ask for a service
  account.
- **Tokens expire,** after one year at the latest. Note the date. The log then says that Jira refused the token.
- **Comments appear under the token's account.** With your own account, Jira may not notify you about them.

### A token with scopes

Such a token works only at another address. Set `Jira:ApiUrl` to `https://api.atlassian.com/ex/jira/<cloudId>` and keep
`Jira:Url`. The id is in `https://<company>.atlassian.net/_edge/tenant_info`. The token needs `read:jira-work`,
`write:jira-work` and `read:jira-user`. The last one lets the harness check that the token is still valid.

## The Azure DevOps token

A personal access token with *Work Items: read and write*.

## People who answer questions

Before there is a pull request, the harness asks its questions on the ticket. It recognises the people in `Humans` of
`agents.json` by the account in `Tracker`:

- **Azure Boards:** the address they sign in with, such as `you@company.com`.
- **Jira:** their account id. Open the person's profile in Jira; the id is the last part of the address, after `/people/`.

## Upgrade from a version without Jira

The start stops and names the new setting while an old one is still there.

| Before | Now |
|---|---|
| `AzureBoards:ReadyTag` | `Tickets:ReadyLabel` |
| `Harness__AzureBoards__Token` | `Harness__Tickets__Token` |
| `AZURE_DEVOPS_TOKEN` in `.env` | `TICKETS_TOKEN` |
| Parameter `azure-devops-token` | `tickets-token` |
| Pipeline secret `AzureDevOpsToken` | `TicketsToken` |

- The default flag was `agent ready` and is `Agent-Ready` now. Either set `Tickets:ReadyLabel` to `agent ready`, which only
  Azure Boards accepts, or tag the waiting tickets again.
- Create the secret `TicketsToken` before the first deployment.
- Stored runs count as Azure Boards runs.

## If no ticket is picked up

| Look at | Because |
|---|---|
| The log | A refused token or a wrong project is named there, and so is [every reason to take no other ticket for now](../README.md#which-ticket-is-next) |
| The label | It must be the whole label. `Agent-Ready-Later` does not count |
| The ticket's state | It may be in `IgnoredStates` |
| `Jira:Project` | It is the key, not the name |
| The account | Jira hides tickets the account may not see, without an error |
| The time | Tickets are looked up every `PollInterval`, and Jira's search can lag a little |
