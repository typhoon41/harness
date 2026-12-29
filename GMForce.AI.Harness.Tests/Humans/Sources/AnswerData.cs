using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Humans.Sources;

/// <param name="Expected">What became of the ticket after these remarks on the pull request.</param>
internal sealed record AnswerData(HandledTicket Expected, params IReadOnlyList<Remark> Remarks);
