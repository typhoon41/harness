using FluentValidation;
using Microsoft.Extensions.Configuration;

namespace GMForce.AI.Harness.Infrastructure.Configuration;

/// <summary>Binds settings sections and collects everything wrong with them, so that one start names every mistake.</summary>
public class SettingsReader(IConfiguration configuration)
{
    private readonly List<string> _problems = [];

    public TSettings Read<TSettings>(string section, IValidator<TSettings> validator) where TSettings : class, new()
    {
        var result = configuration.GetSection(section).Get<TSettings>() ?? new TSettings();
        // Only names and reasons: a value could be a secret.
        _problems.AddRange(validator.Validate(result).Errors
            .Select(error => $"{section}:{error.PropertyName.Replace('.', ':')} {error.ErrorMessage}"));
        return result;
    }

    public void Complete()
    {
        if (_problems.Count > 0)
        {
            throw new InvalidSettingsException(_problems);
        }
    }
}
