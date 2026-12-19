using GMForce.NDDD.Concepts;

namespace GMForce.AI.Harness.Domain.Exceptions;

public class RunNotFailedException() : DomainConflictException("Only a failed run can be retried.");
