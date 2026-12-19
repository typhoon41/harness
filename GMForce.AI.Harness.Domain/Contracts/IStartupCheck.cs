namespace GMForce.AI.Harness.Domain.Contracts;

/// <summary>Something that must hold before any ticket is read. A failed check stops the harness.</summary>
public interface IStartupCheck
{
    Task Verify(CancellationToken cancellationToken);
}
