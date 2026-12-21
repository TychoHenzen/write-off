using System.Linq;
using Godot;
using WriteOff.Core.Field;
using WriteOff.Core.Generation;
using WriteOff.Core.Ring;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ring;

/// <summary>
/// Sends the dump tug when the day's cycle asks at each dawn, as <see cref="DumpTug"/> rules, so a ring whose
/// wrecks were all towed home holds a fresh one again. A ring not flown out to yet still holds the ring file's wrecks.
/// </summary>
public partial class TugRun : Node
{
    private DumpTug _tug = null!;

    [Export]
    public RingField Ring { get; set; } = null!;

    public override void _Ready()
    {
        _tug = new DumpTug(
            DataFiles.Load<GeneratorTunables>(Shipyard.GeneratorFile),
            DataFiles.Load<FieldTunables>("field.json"));
    }

    /// <summary>Brings a fresh hauler when the ring has nothing to tow, and says whether it did.</summary>
    public bool Visit()
    {
        if (!Ring.IsBuilt)
        {
            return false;
        }

        if (_tug.Visit(Ring.Bodies.Select(body => (double)body.Mass), Ring.NextSeed) is not { } seed)
        {
            return false;
        }

        Ring.AddFresh(seed);
        Ring.NextSeed = seed + 1;
        return true;
    }
}
