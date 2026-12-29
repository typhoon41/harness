The current folder is a git worktree with the change. An earlier version was already reviewed, so look only at what is new:
`git diff {{range}}` shows it, and `git log {{range}}` its commits. There may be no new commits when the author disagreed with
every finding. `git diff {{everything}}` shows the whole change, for when you need it to understand the new part.

This was said about the earlier version. Check whether every finding that had to change is solved, or was refused for a good
reason. Report those that are still open again, and new ones only in the new commits. What a person decided is settled: do not
argue against it.

<earlier-review>
{{exchange}}
</earlier-review>
