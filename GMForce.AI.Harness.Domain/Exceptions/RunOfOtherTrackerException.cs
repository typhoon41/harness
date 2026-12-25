using GMForce.AI.Harness.Domain.Enumerations;
using GMForce.NDDD.Concepts;

namespace GMForce.AI.Harness.Domain.Exceptions;

public class RunOfOtherTrackerException(Tracker tracker)
    : DomainConflictException($"The run belongs to {tracker?.DisplayName}, which is not the configured ticket source.");
