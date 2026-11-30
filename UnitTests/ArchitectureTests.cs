using System.Reflection;
using Xunit;

namespace WriteOff.UnitTests;

/// <summary>Guards the layer split in docs/ARCHITECTURE.md.</summary>
public sealed class ArchitectureTests
{
    [Fact]
    public static void Core_ReferencesNoEngineAssembly()
    {
        var core = Assembly.Load(new AssemblyName("WriteOff.Core"));

        var engine = core.GetReferencedAssemblies()
            .Select(reference => reference.Name ?? string.Empty)
            .Where(name => name.StartsWith("Godot", StringComparison.OrdinalIgnoreCase))
            .ToList();

        Assert.Empty(engine);
    }
}
