using FluentValidation;
using Microsoft.Extensions.Configuration;

namespace GMForce.AI.Harness.Infrastructure.Configuration;

/// <summary>Binds settings sections and collects everything wrong with them, so that one start names every mistake.</summary>
public class SettingsReader(IConfiguration configuration)
{
    private readonly List<string> _problems = [];

    public TSettings Read<TSettings>(string section, IValidator<TSettings> validator) where TSettings : class, new() =>
        Bind(configuration.GetSection(section), $"{section}:", validator);

    /// <summary>Reads settings that are in no section, as in <c>agents.json</c>.</summary>
    public TSettings Read<TSettings>(IValidator<TSettings> validator) where TSettings : class, new() => Bind(configuration, "", validator);

    /// <summary>A setting under its old name would be ignored in silence, and the harness would look for the wrong tickets.</summary>
    /// <param name="setting">One value, or a section or list with everything in it.</param>
    public void RefuseMoved(string setting, string replacement)
    {
        if (configuration.GetSection(setting).Exists())
        {
            Refuse($"{setting} is now {replacement}. Move the value there and remove the old setting.");
        }
    }

    /// <summary>For what no validator of a single section can see.</summary>
    public void Refuse(string problem) => _problems.Add(problem);

    public void Complete()
    {
        if (_problems.Count > 0)
        {
            throw new InvalidSettingsException(_problems);
        }
    }

    private TSettings Bind<TSettings>(IConfiguration source, string prefix, IValidator<TSettings> validator) where TSettings : class, new()
    {
        var result = source.Get<TSettings>() ?? new TSettings();
        // Only names and reasons: a value could be a secret.
        _problems.AddRange(validator.Validate(result).Errors
            .Select(error => $"{prefix}{error.PropertyName.Replace('.', ':')} {error.ErrorMessage}"));
        return result;
    }
}
