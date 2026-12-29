The reviewers accepted this change, but `{{base}}` has moved on since, and the change cannot be merged as it is. The merge of
`{{base}}` into this branch is already begun in the current folder. `git status` shows what is left to do.

Solve every conflict so that both sides keep what they wanted, and look at what the merge combined by itself as well: code that
fits together line by line can still be wrong together. Then commit the merge, with a Conventional Commits title such as
`chore: merge the base branch` and this line alone in its body: `{{reference}}`

Do not abort the merge, and do not rebase.
