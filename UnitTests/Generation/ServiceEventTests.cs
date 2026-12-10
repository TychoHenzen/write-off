using WriteOff.Core.Generation;
using Xunit;

namespace WriteOff.UnitTests.Generation;

public sealed class ServiceEventTests
{
    [Fact]
    public static void Documents_FireInTheReactorModule_EachSaysItWasInEngineering()
    {
        var texts = TextsOf(new ServiceEvent(ServiceEventKind.Fire, ModuleKind.Reactor));

        Assert.All(texts, text => Assert.StartsWith("Fire in engineering.", text, StringComparison.Ordinal));
    }

    [Fact]
    public static void Documents_FireInTheCargoModule_EachNamesTheCargoAndNotEngineering()
    {
        var texts = TextsOf(new ServiceEvent(ServiceEventKind.Fire, ModuleKind.Cargo));

        Assert.All(texts, text => Assert.StartsWith("Fire in the cargo.", text, StringComparison.Ordinal));
        Assert.All(texts, text => Assert.DoesNotContain("engineering", text, StringComparison.Ordinal));
    }

    private static List<string> TextsOf(ServiceEvent served) => [.. served.Documents.Select(document => document.Text)];
}
