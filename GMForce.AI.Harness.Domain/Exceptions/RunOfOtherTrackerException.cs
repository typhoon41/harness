using GMForce.NDDD.Concepts;

namespace GMForce.AI.Harness.Domain.Exceptions;

public class RunOfOtherTrackerException(string tracker)
    : DomainConflictException($"The run belongs to {tracker}, which is not the configured ticket source.");
