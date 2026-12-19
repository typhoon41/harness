using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Domain.Claude;

/// <param name="Answer">The type Claude's final answer must fit.</param>
public record ClaudeRequest(Worktree Worktree, ClaudeSession Session, ClaudeProfile Profile, string Prompt, Type Answer);
