using WriteOff.Core.Readouts;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Power;

/// <summary>
/// Powers up a wreck's dead computers. A ship computer shows nothing until a power cell, a battery bank pulled loose
/// from the wreck, is plugged into it within reach, and then it keeps its records on its screen.
/// </summary>
/// <param name="tunables">How far a cell may lie from the computer.</param>
/// <param name="key">The key that plugs a cell in, as a notice names it.</param>
public sealed class ShipComputers(PowerTunables tunables, string key)
{
    /// <summary>How long a notice about a computer stays on the screen, in seconds of play.</summary>
    public double NoticeSeconds => tunables.InstallNoticeSeconds;

    /// <summary>What pressing use on the part of <paramref name="attempt"/> does to <paramref name="graph"/>.</summary>
    public PlugResult Plug(StructureGraph graph, PlugAttempt attempt)
    {
        var computer = graph.Part(attempt.Computer);
        if (!Computers.IsTerminal(computer))
        {
            return new(null, string.Empty);
        }

        var refusal = Refusal(graph, computer, attempt);
        return refusal is null
            ? new(Computers.Plug(graph, computer.Id), $"Power cell plugged in. {computer.Id} lists its records")
            : new(null, refusal);
    }

    private string? Refusal(StructureGraph graph, Part computer, PlugAttempt attempt) =>
        computer.Powered ? $"{computer.Id} is powered already" : CellRefusal(graph, attempt);

    private string? CellRefusal(StructureGraph graph, PlugAttempt attempt)
    {
        if (attempt.Cell is not { } cell)
        {
            var reach = Wording.Invariant($"{tunables.PlugReach:0.#}");
            return $"{attempt.Computer} is dead. Pull a battery bank loose, set it within {reach} m, "
                + $"aim here and press {key}";
        }

        if (graph.JointsOf(cell).Count > 0)
        {
            return $"{cell} is still bolted in, so it cannot be plugged in. Pull it loose first";
        }

        return attempt.Distance > tunables.PlugReach
            ? Wording.Invariant(
                $"{cell} is {attempt.Distance:0.#} m off and the plug reaches {tunables.PlugReach:0.#} m")
            : null;
    }
}
