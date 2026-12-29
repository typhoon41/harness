using System.Reflection;
using GMForce.AI.Harness.Tests.Host;
using GMForce.NDDD.Concepts;

namespace GMForce.AI.Harness.Tests.Architecture;

internal sealed class KindFixture
{
    private const string Solution = "GMForce.AI.Harness.";

    [Test]
    public void KeepOutEnumerations()
    {
        var types = Directory.EnumerateFiles(AppContext.BaseDirectory, $"{Solution}*.dll").Select(Assembly.LoadFrom).SelectMany(assembly => assembly.GetTypes());

        var enumerations = types.Where(IsEnumeration).Select(type => type.FullName).ToArray();

        enumerations.ShouldEqual([]);
    }

    private static bool IsEnumeration(Type type) => type.IsEnum
        || type.BaseType is { IsGenericType: true } parent && parent.GetGenericTypeDefinition() == typeof(Enumeration<>);
}
