using Autofac;
using GMForce.Bricks.Configuration;
using GMForce.Bricks.Initialization.Injection;

namespace GMForce.AI.Harness.Infrastructure.Errors;

public class ErrorsModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.DefaultInterfaceRegistration<SilentEmailSender>();
        _ = builder.RegisterInstance(new DeveloperContact { Email = "" });
    }
}
