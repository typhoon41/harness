using FluentValidation;
using GMForce.AI.Harness.Infrastructure.Configuration;

namespace GMForce.AI.Harness.Infrastructure.Claude;

public class ClaudeCredentialValidator : AbstractValidator<ClaudeCredential>
{
    public ClaudeCredentialValidator() => _ = RuleFor(credential => credential.OAuthToken).Required();
}
