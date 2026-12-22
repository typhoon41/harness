using GMForce.Bricks.Logging.Contracts;

namespace GMForce.AI.Harness.Infrastructure.Errors;

/// <summary>GMForce.Bricks mails every unexpected error to the developer. The harness only logs it.</summary>
public class SilentEmailSender : ISendEmail
{
    public Task Send(string emailAddress, string title, string content) => Task.CompletedTask;
}
