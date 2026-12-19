using GMForce.NDDD.Concepts;

namespace GMForce.AI.Harness.Domain.Exceptions;

public class RunFinishedException() : DomainConflictException("The run is already finished.");
