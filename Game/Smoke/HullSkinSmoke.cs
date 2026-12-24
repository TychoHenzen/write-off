using System.Linq;
using Godot;
using WriteOff.Core.Generation;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the bay as the game starts it: one skin wraps the hauler, so the driver cannot reach the bolt of
/// a hull plate from outside until the skin over it is cut away, and then the plate's bolt is the one the crosshair
/// finds.
/// </summary>
public partial class HullSkinSmoke : Node
{
    // In metres: how far in front of a bolt the player's eye stands, on the port side of the hull.
    private const float Standoff = 1.5f;

    // In metres: how close the crosshair's joint must be to count as the plate's bolt.
    private const float OnTheBolt = 0.001f;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var skin = Bay.Ship.Graph.Parts.Where(part => SkinParts.Is(part.Id.Value)).ToList();
        SmokeChecks.ExpectAbove(skin.Count, 0, "the parts of the skin");
        var plate = Bay.Ship.Graph.Parts.First(part => part.Id.Value.Contains("-hull-port-")).Id;
        var bolt = Bay.Ship.Graph.JointsOf(plate)[0].Position.ToGodot();

        await BaySmoke.LookFrom(Bay, bolt + (Vector3.Left * Standoff), bolt);
        SmokeChecks.ExpectAbove(MissOf(bolt), OnTheBolt, "the distance from the crosshair's joint to the plate's bolt");

        BaySmoke.StripSkin(Bay);
        await BaySmoke.LookFrom(Bay, bolt + (Vector3.Left * Standoff), bolt);
        BaySmoke.ExpectTarget(Bay, bolt);
        SmokeChecks.Pass(this);
    }

    private float MissOf(Vector3 joint) =>
        Bay.Player.Tools.Hand.Target?.Position.ToGodot().DistanceTo(joint) ?? float.PositiveInfinity;
}
